using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.UI;
using VanillaSearchBar = Terraria.GameContent.UI.Elements.UISearchBar;

namespace TerrariaQoLCapture;

/// <summary>
/// Test-only client screenshot helper for scripts/capture.sh. Stages fixed scenes on natural
/// wooded grassland in a fresh world, drives the real game UI and mod hooks, and saves the real
/// game backbuffer as PNGs. It only runs when TERRARIA_QOL_CAPTURE=1 is set and is never part of
/// the release mod.
/// </summary>
public class CaptureSystem : ModSystem
{
    private const string Prefix = "TERRARIA_QOL_CAPTURE";
    private const string CapturePlayerName = "Capture";

    private const int CursorShot = 0;
    private const int CursorOpaqueShot = 1;
    private const int GridShot = 2;
    private const int GridFullShot = 3;
    private const int DustShot = 4;
    private const int DustSuppressedShot = 5;
    private const int FogVanillaShot = 6;
    private const int FogShot = 7;
    private const int PvpShot = 8;
    private const int BuildShot = 9;
    private const int FlagLeadShot = 10;
    private const int FlagColoursShot = 11;
    private const int FlagMapShot = 12;
    private const int CompassShot = 13;
    // Last: the shot leaves the world for the Resource Packs menu.
    private const int ResourcePackShot = 14;

    private static readonly string[] ShotFiles =
    {
        "cursor.png",
        "cursor-opaque.png",
        "tile-grid.png",
        "tile-grid-full.png",
        "particles-visible.png",
        "particles-suppressed.png",
        "fog-vanilla.png",
        "fog.png",
        "pvp-lock.png",
        "lead-build.png",
        "lead-flags.png",
        "flag-colours.png",
        "flag-map.png",
        "compass.png",
        "resource-packs.png",
    };

    // Share of the frame height above the ground line, which leaves only a few daylit tiles below it.
    private const float GroundLine = 0.86f;
    private const int BuildWall = WallID.PalmWood;
    private bool buildStaged;
    private const int ShotTimeout = 1200;
    private const float MapScale = 16f;

    // Scene sites: 0 holds the cursor, particle and PvP shots, 1 the graveyard, 2 the house.
    private readonly Point[] sites = new Point[3];

    private bool active;
    private string captureDir = "";
    private bool done;
    private int savedCount;
    private int shotIndex = -1;
    private int phase;
    private int timer;
    private bool waitingForSave;
    private string pendingFile = "";
    private int baseX;
    private int groundY;
    private bool houseBuilt;
    private bool graveyardBuilt;
    private Vector2 cameraFocus;
    private float zoom = 2f;
    private Vector2 mouseTarget;
    private bool timedOut;

    public override void Load()
    {
        active = Environment.GetEnvironmentVariable("TERRARIA_QOL_CAPTURE") == "1" && !Main.dedServ;
        if (!active)
        {
            return;
        }

        captureDir = Environment.GetEnvironmentVariable("TERRARIA_QOL_CAPTURE_DIR") ?? "";
        if (string.IsNullOrEmpty(captureDir))
        {
            captureDir = Path.Combine(Directory.GetCurrentDirectory(), "docs", "screenshots");
        }

        Directory.CreateDirectory(captureDir);
        Main.OnPostDraw += OnPostDraw;
        Mod.Logger.Info($"{Prefix} START dir={captureDir}");
    }

    public override void Unload()
    {
        if (active)
        {
            Main.OnPostDraw -= OnPostDraw;
        }
    }

    public override void PostSetupContent()
    {
        if (!active)
        {
            return;
        }

        EnsureCapturePlayer();
    }

    public override void OnWorldLoad()
    {
        if (!active || Main.dedServ)
        {
            return;
        }

        done = false;
        savedCount = 0;
        shotIndex = -1;
        phase = 0;
        timer = 0;
        waitingForSave = false;
        houseBuilt = false;
        graveyardBuilt = false;
        if (!FindSites())
        {
            Fail("no wooded grassland near spawn");
            return;
        }

        Mod.Logger.Info($"{Prefix} sites {string.Join(" ", sites.Select(site => $"({site.X},{site.Y})"))}");
    }

    private bool Staging => active && !done && !Main.dedServ && !Main.gameMenu && shotIndex >= 0 && shotIndex is not (ResourcePackShot or FlagMapShot);

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (!Staging || shotIndex is not (CursorShot or CursorOpaqueShot or GridShot or GridFullShot or BuildShot or PvpShot or FlagLeadShot or FlagColoursShot or CompassShot))
        {
            return;
        }

        // These shots show only the cursor, the tile grid or the chat notice: no hotbar, item name, life bar or tooltips.
        layers.RemoveAll(layer => layer.Name.StartsWith("Vanilla:", StringComparison.Ordinal)
            && !layer.Name.Contains("Cursor") && !layer.Name.Contains("Tile Grid") && !layer.Name.Contains("Player Chat")
            && !layer.Name.Contains("Interface Logic") && !layer.Name.Contains("Hide UI") && !layer.Name.Contains("Mouse Text"));
    }

    public override void ModifyScreenPosition()
    {
        // The game zooms about the screen centre, so the unzoomed view is centred on the focus.
        if (Staging)
        {
            Main.screenPosition = (cameraFocus - new Vector2(Main.screenWidth, Main.screenHeight) / 2f).Floor();
        }
    }

    public override void ModifyTransformMatrix(ref SpriteViewMatrix transform)
    {
        // Main.GameZoomTarget is clamped to 2x; the transform zoom is not.
        if (Staging)
        {
            transform.Zoom = new Vector2(zoom);
        }
    }

    public override void PostUpdateEverything()
    {
        if (!active || Main.dedServ || done || Main.gameMenu || waitingForSave)
        {
            return;
        }

        Player player = Main.LocalPlayer;
        if (player == null || !player.active)
        {
            return;
        }

        if (shotIndex < 0)
        {
            if (savedCount < ShotFiles.Length)
            {
                StartShot(savedCount);
            }

            return;
        }

        if (shotIndex == ResourcePackShot)
        {
            return;
        }

        Ambient(player);
        KeepScene(player);
        timer++;
        bool ready = shotIndex switch
        {
            CursorShot or CursorOpaqueShot => timer >= 75,
            GridShot or GridFullShot or BuildShot => timer >= 130,
            FlagLeadShot or FlagColoursShot or CompassShot => timer >= 120,
            FlagMapShot => timer >= 150,
            DustShot or DustSuppressedShot => UpdateDust(player),
            FogVanillaShot or FogShot => timer >= 110,
            _ => UpdatePvp(player),
        };
        if (ready)
        {
            waitingForSave = true;
            pendingFile = ShotFiles[shotIndex];
        }
        else if (timer > ShotTimeout)
        {
            // Save the frame anyway so every image can be judged, and fail the run once all shots are taken.
            Mod.Logger.Error($"{Prefix} UNCLEAR {ShotFiles[shotIndex]} never finished");
            timedOut = true;
            waitingForSave = true;
            pendingFile = ShotFiles[shotIndex];
        }
    }

    private void EnsureCapturePlayer()
    {
        string players = Main.PlayerPath;
        if (string.IsNullOrEmpty(players))
        {
            players = Path.Combine(Main.SavePath, "Players");
        }

        string path = Path.Combine(players, CapturePlayerName + ".plr");
        if (File.Exists(path))
        {
            return;
        }

        Directory.CreateDirectory(players);
        Player player = new();
        player.name = CapturePlayerName;
        player.difficulty = 0;
        player.statLifeMax = 400;
        player.statLife = 400;
        player.statManaMax = 200;
        player.statMana = 200;
        PlayerFileData.CreateAndSave(player);
        Mod.Logger.Info($"{Prefix} created capture player");
    }

    private void StartShot(int index)
    {
        shotIndex = index;
        phase = 0;
        timer = 0;
        waitingForSave = false;
        if (index == ResourcePackShot)
        {
            BeginResourcePackShot();
            return;
        }

        int site = index switch
        {
            GridShot or GridFullShot or BuildShot => 2,
            FogVanillaShot or FogShot => 1,
            _ => 0,
        };
        baseX = sites[site].X;
        groundY = sites[site].Y;
        bool showUi = index is CursorShot or CursorOpaqueShot or GridShot or GridFullShot or BuildShot or PvpShot or FlagLeadShot or FlagMapShot or CompassShot;
        Main.hideUI = !showUi;
        Main.mapFullscreen = false;
        Main.playerInventory = false;
        Main.HoverItem = new Item();
        Main.hoverItemName = "";
        Main.mouseText = false;
        Main.chatMonitor.Clear();
        Main.MouseShowBuildingGrid = index is GridShot or GridFullShot or BuildShot;
        Main.SmartCursorWanted_Mouse = false;
        Main.GameZoomTarget = 1f;
        SetUiScale(index switch
        {
            CursorShot or CursorOpaqueShot => 4f,
            PvpShot => 2.5f,
            BuildShot => 3f,
            _ => 1f,
        });
        SetMouse(4000, 4000);

        Player player = Main.LocalPlayer;
        ClearEntities();
        Outfit(player, index);
        SetConfigsForShot(index);

        if (index is GridShot or BuildShot && !houseBuilt)
        {
            BuildHouse();
            houseBuilt = true;
        }
        else if (index is FogVanillaShot && !graveyardBuilt)
        {
            BuildGraveyard();
            graveyardBuilt = true;
        }

        switch (index)
        {
            case CursorShot:
            case CursorOpaqueShot:
                // The arrow lies over the player, so the pair shows what the fade reveals.
                Frame(player, 6f, 0f, 0);
                mouseTarget = new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f) + (player.Center + new Vector2(-4f, -18f) - cameraFocus) * zoom;
                break;
            case GridShot:
            case GridFullShot:
                player.direction = -1;
                Frame(player, 3.4f, 0f, 11, absoluteFocusX: baseX * 16f + 24f);
                Vector2 target = new((baseX + 6) * 16f + 8f, (groundY - 10) * 16f + 8f);
                mouseTarget = new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f) + (target - cameraFocus) * zoom;
                break;
            case BuildShot:
                StageBuild(player);
                break;
            case DustShot:
            case DustSuppressedShot:
                Frame(player, 3f, 6f * 16f, 0);
                break;
            case FogVanillaShot:
            case FogShot:
                Frame(player, 3f, 0f, 2, absoluteFocusX: (baseX + 14) * 16f);
                break;
            case FlagLeadShot:
            case FlagColoursShot:
            case FlagMapShot:
            case CompassShot:
                StageFlags(player, index);
                break;
            case PvpShot:
                // A deeper ground line puts dark dirt behind the chat notice.
                Frame(player, 3f, 0f, 0, groundLine: 0.66f);
                break;
            default:
                Frame(player, 2f, 0f, 0);
                break;
        }

        Lighting.Clear();
        Mod.Logger.Info($"{Prefix} STAGED {ShotFiles[index]}");
    }

    private void SetConfigsForShot(int index)
    {
        const string config = "TerrariaQoL.Common.QoLConfig";
        SetConfig(config, "CursorEnabled", true);
        SetConfig(config, "CursorOpacityMode", EnumValue("TerrariaQoL.Common.CursorOpacity", index == CursorOpaqueShot ? "Opaque" : "NearTransparent"));
        SetConfig(config, "CursorCustomOpacityPercent", 40);
        SetConfig(config, "CursorShowHeldItem", index is not BuildShot);
        SetConfig(config, "CursorKeepOpaqueInUi", true);
        SetConfig(config, "CursorHeldItemScale", 1f);
        SetConfig(config, "CursorHeldItemOpacityPercent", 100);
        SetConfig(config, "TileGridEnabled", true);
        SetConfig(config, "TileGridOpacityPercent", index is GridFullShot ? 100 : index is BuildShot ? 300 : 50);
        SetConfig(config, "TileGridMovementFadePercent", 100);
        SetConfig(config, "TileGridHideDuringBosses", false);
        SetConfig(config, "ParticleEffectsEnabled", index == DustSuppressedShot);
        SetConfig(config, "ParticleEffectsDisableDust", true);
        SetConfig(config, "ParticleEffectsDisableParticles", true);
        SetConfig(config, "ParticleEffectsDisableGore", true);
        SetConfig(config, "ParticleEffectsOnlyDuringBossFights", false);
        SetConfig(config, "ParticleEffectsIncludeEvents", false);
        SetConfig(config, "RemoveFogEnabled", index != FogVanillaShot);
        SetConfig(config, "RemoveFogRainMistOpacity", 0);
        SetConfig(config, "RemoveFogGraveyardFogOpacity", 0);
        SetConfig(config, "PackSearchEnabled", true);
        SetConfig(config, "SurveyorEnabled", true);
    }

    /// <summary>Gives the player full gold armour, accessories, a filled hotbar and a believable inventory.</summary>
    private static void Outfit(Player player, int index)
    {
        for (int i = 0; i < player.inventory.Length; i++)
        {
            player.inventory[i].SetDefaults(ItemID.None);
        }

        for (int i = 0; i < player.armor.Length; i++)
        {
            player.armor[i].SetDefaults(ItemID.None);
        }

        for (int i = 0; i < player.dye.Length; i++)
        {
            player.dye[i].SetDefaults(ItemID.None);
        }

        for (int i = 0; i < player.miscEquips.Length; i++)
        {
            player.miscEquips[i].SetDefaults(ItemID.None);
            player.miscDyes[i].SetDefaults(ItemID.None);
        }

        for (int i = 0; i < Player.MaxBuffs; i++)
        {
            player.buffType[i] = 0;
            player.buffTime[i] = 0;
        }

        player.statLifeMax = 400;
        player.statLife = 400;
        player.statManaMax = 200;
        player.statMana = 200;
        player.armor[0].SetDefaults(ItemID.GoldHelmet);
        player.armor[1].SetDefaults(ItemID.GoldChainmail);
        player.armor[2].SetDefaults(ItemID.GoldGreaves);
        player.armor[3].SetDefaults(ItemID.HermesBoots);
        player.armor[4].SetDefaults(ItemID.CloudinaBottle);
        player.armor[5].SetDefaults(ItemID.BandofRegeneration);
        player.armor[6].SetDefaults(ItemID.LuckyHorseshoe);

        int[] items =
        {
            ItemID.GoldBroadsword, ItemID.GoldBow, ItemID.GoldPickaxe, ItemID.GoldAxe, ItemID.GoldHammer,
            ItemID.Wood, ItemID.Torch, ItemID.StoneBlock, ItemID.GreaterHealingPotion, ItemID.MagicMirror,
            ItemID.Rope, ItemID.IronBar, ItemID.GoldBar, ItemID.Acorn, ItemID.Gel, ItemID.Daybloom,
            ItemID.Lens, ItemID.Cobweb, ItemID.Chest, ItemID.WorkBench, ItemID.Furnace, ItemID.IronAnvil,
            ItemID.Bottle, ItemID.Mushroom, ItemID.DirtBlock, ItemID.Wood,
        };
        int[] stacks = { 1, 1, 1, 1, 1, 999, 99, 999, 15, 1, 100, 20, 12, 30, 40, 5, 3, 20, 2, 1, 1, 1, 10, 12, 999, 400 };
        for (int i = 0; i < items.Length; i++)
        {
            player.inventory[i].SetDefaults(items[i]);
            player.inventory[i].stack = stacks[i];
        }

        player.inventory[26].SetDefaults(ModContent.Find<ModItem>("TerrariaQoL/SurveyorCompass").Type);
        player.inventory[27].SetDefaults(ModContent.Find<ModItem>("TerrariaQoL/SurveyorFlag").Type);
        player.inventory[27].stack = 12;
        player.inventory[54].SetDefaults(ItemID.WoodenArrow);
        player.inventory[54].stack = 999;
        player.selectedItem = index is GridShot or GridFullShot or BuildShot ? 5 : 0;
        player.direction = 1;
        player.itemAnimation = 0;
        player.itemTime = 0;
    }

    /// <summary>Stands the player on the site and frames the shot so the ground sits low in the picture.</summary>
    private void Frame(Player player, float shotZoom, float focusOffsetX, int playerTileOffset, float absoluteFocusX = float.NaN, float groundLine = GroundLine)
    {
        zoom = shotZoom;
        player.position = new Vector2((baseX + playerTileOffset) * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        player.velocity = Vector2.Zero;
        player.fallStart = player.fallStart2 = (int)(player.position.Y / 16f);
        float focusX = float.IsNaN(absoluteFocusX) ? player.Center.X + focusOffsetX : absoluteFocusX;
        cameraFocus = new Vector2(focusX, groundY * 16f - (groundLine - 0.5f) * Main.screenHeight / zoom);
    }

    /// <summary>Sets the interface scale past the cap that Main.UIScale derives from the window size.</summary>
    private static void SetUiScale(float scale)
    {
        Main.UIScale = scale;
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
        typeof(Main).GetField("_uiScaleUsed", flags).SetValue(null, scale);
        typeof(Main).GetField("_uiScaleMatrix", flags).SetValue(null, Matrix.CreateScale(scale, scale, 1f));
    }

    private void SetMouse(float x, float y)
    {
        Main.mouseX = (int)x;
        Main.mouseY = (int)y;
        PlayerInput.MouseX = (int)x;
        PlayerInput.MouseY = (int)y;
    }

    /// <summary>Per-frame upkeep: daylight, a still player, no wandering monsters or drops, and the cursor where the shot wants it.</summary>
    private void KeepScene(Player player)
    {
        // Still wind keeps the clouds put, so the paired shots differ only by their subject.
        Main.windSpeedCurrent = 0f;
        Main.windSpeedTarget = 0f;
        // One steady cursor colour, so the two cursor shots differ only in opacity.
        Main.cursorColorDirection = 0;
        Main.cursorAlpha = 1f;
        player.velocity = Vector2.Zero;
        player.statLife = player.statLifeMax2;
        player.statMana = player.statManaMax2;
        player.immune = true;
        player.immuneNoBlink = true;
        player.immuneTime = 2;
        for (int i = 0; i < Player.MaxBuffs; i++)
        {
            player.buffType[i] = 0;
            player.buffTime[i] = 0;
        }

        InGameNotificationsTracker.Clear();
        foreach (NPC npc in Main.npc)
        {
            if (npc.active)
            {
                npc.active = false;
            }
        }

        foreach (Item item in Main.item)
        {
            item.active = false;
        }

        foreach (Projectile projectile in Main.projectile)
        {
            projectile.active = false;
        }

        foreach (PopupText text in Main.popupText)
        {
            text.active = false;
        }

        switch (shotIndex)
        {
            case CursorShot:
            case CursorOpaqueShot:
            case GridShot:
            case GridFullShot:
            case BuildShot:
                SetMouse(mouseTarget.X, mouseTarget.Y);
                Main.MouseShowBuildingGrid = shotIndex is GridShot or GridFullShot or BuildShot;
                break;
            case FlagMapShot:
                SetMouse(mouseTarget.X, mouseTarget.Y);
                break;
            default:
                SetMouse(4000, 4000);
                break;
        }

        Main.SmartCursorWanted_Mouse = false;
    }

    private void Ambient(Player player)
    {
        Main.dayTime = true;
        Main.time = shotIndex switch
        {
            FlagMapShot => 38500.0,
            // Late in the day, so the sun sits on the horizon and the sky turns to sunset.
            FlagLeadShot => 45800.0,
            FlagColoursShot => 41500.0,
            CompassShot => 10000.0,
            _ => 16200.0,
        };
        Main.dayRate = 0.0;
        Main.bloodMoon = false;
        Main.eclipse = false;
        Main.pumpkinMoon = false;
        Main.snowMoon = false;
        Main.slimeRain = false;
        Main.invasionType = 0;
        Main.raining = false;
        Main.maxRaining = 0f;
        Main.cloudAlpha = 0f;
        Main.GraveyardVisualIntensity = shotIndex is FogVanillaShot or FogShot ? 0.9f : 0f;
        Main.GameZoomTarget = 1f;
        Main.SmartCursorWanted_Mouse = false;
    }

    /// <summary>Kills three zombies beside the player so the hit dust and gore are real game effects.</summary>
    private bool UpdateDust(Player player)
    {
        if (timer == 170)
        {
            for (int i = 0; i < 3; i++)
            {
                float x = player.Center.X + (7 + i * 2.2f) * 16f;
                int index = NPC.NewNPC(new Terraria.DataStructures.EntitySource_Misc("capture"), (int)x, groundY * 16, NPCID.Zombie);
                NPC zombie = Main.npc[index];
                zombie.position = new Vector2(x - zombie.width / 2f, groundY * 16f - zombie.height);
                zombie.timeLeft = 10000;
                zombie.velocity = Vector2.Zero;
                zombie.StrikeInstantKill();
            }
        }

        return timer >= 187;
    }

    /// <summary>Applies the lock and waits for its notice to show in chat.</summary>
    private bool UpdatePvp(Player player)
    {
        if (phase == 0 && timer >= 25)
        {
            ApplyPvpLock("AlwaysOn");
            Main.chatMonitor.Clear();
            player.hostile = false;
            phase = 1;
            timer = 0;
            return false;
        }

        return phase == 1 && timer >= 40;
    }

    private int FlagTileType => ModContent.Find<ModTile>("TerrariaQoL/SurveyorFlagTile").Type;

    /// <summary>Removes every flag in a range, so each shot arranges its own.</summary>
    private void ClearFlags(int left, int right)
    {
        int type = FlagTileType;
        for (int x = left; x <= right; x++)
        {
            for (int y = groundY - 30; y < groundY + 4; y++)
            {
                Tile tile = Main.tile[x, y];
                if (tile.HasTile && tile.TileType == type)
                {
                    WorldGen.KillTile(x, y, noItem: true);
                }
            }
        }
    }

    /// <summary>Plants a flag of the given colour on the surface at an offset, lifting the ground by raise tiles.</summary>
    private void PlantFlag(int offsetX, int colour, int raise = 0)
    {
        int x = baseX + offsetX;
        int surface = SurfaceY(x);
        for (int dx = -1; dx <= 1 && raise > 0; dx++)
        {
            for (int up = 1; up <= raise; up++)
            {
                SetTile(x + dx, surface - up, up == raise ? TileID.Grass : TileID.Dirt);
            }
        }

        int ground = surface - raise;
        if (!WorldGen.PlaceObject(x, ground - 1, FlagTileType, true, 0))
        {
            Mod.Logger.Warn($"{Prefix} could not plant a flag at offset {offsetX}");
            return;
        }

        int top = ground - 3;
        for (int row = 0; row < 3; row++)
        {
            Main.tile[x, top + row].TileFrameX = (short)(colour * 18);
        }

        ModContent.Find<ModTileEntity>("TerrariaQoL/SurveyorFlagEntity").Place(x, top);
        WorldGen.RangeFrame(x - 2, ground - 5, x + 2, ground + 1);
    }

    private void PlaceTorchAt(int offsetX, int raise = 0)
    {
        WorldGen.PlaceTile(baseX + offsetX, SurfaceY(baseX + offsetX) - raise - 1, TileID.Torches, true, true, -1, 0);
    }

    private void SetCompassTrack(Player player, int track)
    {
        Type type = FindModType("TerrariaQoL.Common.SurveyorPlayer");
        foreach (ModPlayer modPlayer in player.ModPlayers)
        {
            if (modPlayer.GetType() == type)
            {
                type.GetProperty("Track")?.SetValue(modPlayer, track);
            }
        }
    }

    /// <summary>Stages a flag scene: a camp at dusk, a stepped ridge, the map, or a compass walk at dawn.</summary>
    private void StageFlags(Player player, int shot)
    {
        player.direction = 1;
        player.selectedItem = 0;
        SetCompassTrack(player, -1);
        ClearFlags(baseX - 40, baseX + 46);
        LevelPlot(baseX - 8, baseX + 44);

        if (shot == CompassShot)
        {
            // The blue flag ahead is the one the compass follows; red and gold are ignored while it tracks blue.
            PlantFlag(13, 1);
            PlantFlag(19, 0);
            PlantFlag(22, 3);
            PlaceTorchAt(11);
            SetCompassTrack(player, 1);
            Frame(player, 4.5f, 0f, 3, absoluteFocusX: (baseX + 10) * 16f, groundLine: 0.84f);
            return;
        }

        if (shot == FlagColoursShot)
        {
            PlantFlag(8, 0, 0);
            PlantFlag(12, 1, 2);
            PlantFlag(16, 2, 4);
            PlantFlag(20, 3, 6);
            PlaceTorchAt(10, 0);
            PlaceTorchAt(14, 2);
            PlaceTorchAt(18, 4);
            Frame(player, 4f, 0f, 4, absoluteFocusX: (baseX + 14) * 16f, groundLine: 0.85f);
            return;
        }

        if (shot == FlagMapShot)
        {
            // Flags a long walk apart, so the map shows them as markers across the land.
            RaiseHill(baseX - 24, baseX + 30, 9);
            PlantFlag(-17, 2);
            PlantFlag(-6, 1);
            PlantFlag(8, 0);
            PlantFlag(20, 3);
            Main.hideUI = false;
            Main.mapEnabled = true;
            Main.mapReady = true;
            Main.mapFullscreen = true;
            Main.mapFullscreenScale = MapScale;
            Main.mapFullscreenPos = new Vector2(baseX + 1, groundY - 7);
            for (int x = baseX - 120; x <= baseX + 150; x++)
            {
                for (int y = groundY - 90; y <= groundY + 60; y++)
                {
                    Main.Map.Update(x, y, 255);
                }
            }

            Main.refreshMap = true;
            Main.updateMap = true;
            Vector2 centre = new(Main.screenWidth / 2f, Main.screenHeight / 2f);
            mouseTarget = centre + new Vector2((8.5f - 1f) * MapScale, (SurfaceY(baseX + 8) - 0.5f - (groundY - 7f)) * MapScale);
            return;
        }

        // A grassy rise with a flag of each colour on its flank, crest and far side, lit by the setting sun.
        RaiseHill(baseX + 9, baseX + 37, 5);
        PlantFlag(8, 0);
        PlantFlag(15, 1);
        PlantFlag(23, 2);
        PlantFlag(31, 3);
        PlaceTorchAt(4);
        Frame(player, 3f, 0f, 2, absoluteFocusX: (baseX + 17) * 16f, groundLine: 0.88f);
    }

    /// <summary>Lifts the ground between two columns into a smooth hill of the given height, stepped a tile at a time.</summary>
    private void RaiseHill(int left, int right, int height)
    {
        for (int x = left; x <= right; x++)
        {
            double t = (x - left) / (double)(right - left);
            int lift = (int)Math.Round(height * (1 - Math.Cos(2 * Math.PI * t)) / 2);
            int surface = SurfaceY(x);
            if (lift == 0)
            {
                continue;
            }

            // The old surface tiles may be sloped or half blocks, which would leave a notch in the hill.
            for (int y = surface; y <= groundY + 2; y++)
            {
                SetTile(x, y, TileID.Dirt);
            }

            for (int up = 1; up <= lift; up++)
            {
                SetTile(x, surface - up, up == lift ? TileID.Grass : TileID.Dirt);
            }
        }

        WorldGen.RangeFrame(left - 2, groundY - height - 4, right + 2, groundY + 2);
    }

    private void BeginResourcePackShot()
    {
        Main.hideUI = false;
        Main.UIScale = 1f;
        Main.playerInventory = false;
        Main.HoverItem = new Item();
        Main.hoverItemName = "";
        Main.mouseText = false;
        Main.chatMonitor.Clear();
        Main.gameMenu = true;
        Main.menuMode = 888;
        Main.OpenResourcePacksMenu(null);
        Mod.Logger.Info($"{Prefix} opened Resource Packs menu");
    }

    private void UpdateResourcePackShot()
    {
        timer++;
        if (phase == 0 && timer >= 25)
        {
            VanillaSearchBar bar = FindSearchBar(Main.MenuUI.CurrentState);
            if (bar == null)
            {
                Fail("search bar was not found on the Resource Packs screen");
                return;
            }

            bar.SetContents("forest", forced: true);
            phase = 1;
            timer = 0;
            Mod.Logger.Info($"{Prefix} set search query");
            return;
        }

        if (phase == 1 && timer >= 45)
        {
            phase = 2;
            RequestSave("resource-packs.png");
        }
    }

    private static VanillaSearchBar FindSearchBar(UIElement element)
    {
        if (element == null)
        {
            return null;
        }

        if (element is VanillaSearchBar bar)
        {
            return bar;
        }

        if (element.Children == null)
        {
            return null;
        }

        foreach (UIElement child in element.Children)
        {
            VanillaSearchBar found = FindSearchBar(child);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }

    private static void ClearEntities()
    {
        foreach (NPC npc in Main.npc)
        {
            npc.active = false;
        }

        foreach (Item item in Main.item)
        {
            item.active = false;
        }

        foreach (Projectile projectile in Main.projectile)
        {
            projectile.active = false;
        }

        foreach (Gore gore in Main.gore)
        {
            gore.active = false;
        }

        foreach (Dust dust in Main.dust)
        {
            dust.active = false;
        }
    }

    /// <summary>
    /// A two-storey house in a Hallow meadow, finished on the left and half built on the right, with the
    /// player standing on the upper floor and the tile grid over the open roof gap.
    /// </summary>
    private void StageBuild(Player player)
    {
        if (!buildStaged)
        {
            buildStaged = true;
            for (int x = baseX - 50; x <= baseX + 50; x += 6)
            {
                for (int y = groundY - 24; y <= groundY + 12; y += 6)
                {
                    WorldGen.Convert(x, y, BiomeConversionID.Hallow, 4);
                }
            }

            BuildUpperStorey();
            SolidifyGround();
        }

        int floor = groundY - 8;
        Frame(player, 2.7f, 0f, 6, absoluteFocusX: (baseX + 4) * 16f, groundLine: 0.83f);
        player.position.Y = floor * 16f - player.height;
        player.direction = 1;
        player.fallStart = player.fallStart2 = floor;
        Vector2 target = new((baseX + 5) * 16f + 8f, (floor - 6) * 16f + 8f);
        mouseTarget = new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f) + (target - cameraFocus) * zoom;
    }

    /// <summary>Squares off every ground tile under the build, so no sloped tile leaves a dark pocket in the dirt.</summary>
    private void SolidifyGround()
    {
        for (int x = baseX - 16; x <= baseX + 16; x++)
        {
            for (int y = groundY; y <= groundY + 8; y++)
            {
                Tile tile = Main.tile[x, y];
                tile.Slope = SlopeType.Solid;
                tile.IsHalfBlock = false;
            }
        }

        WorldGen.RangeFrame(baseX - 18, groundY, baseX + 18, groundY + 10);
    }

    private void BuildUpperStorey()
    {
        int left = baseX - 9;
        int floor = groundY - 8;
        int top = floor - 6;
        for (int x = baseX + 4; x <= baseX + 8; x++)
        {
            SetTile(x, floor, TileID.WoodBlock);
        }

        for (int y = top; y <= floor; y++)
        {
            SetTile(left, y, TileID.WoodBlock);
        }

        // The right-hand wall at baseX + 8 is built up four tiles; the roof ends at baseX + 2, leaving the gap between.
        for (int y = floor - 4; y <= floor; y++)
        {
            SetTile(baseX + 8, y, TileID.WoodBlock);
        }

        for (int x = left; x <= baseX + 2; x++)
        {
            SetTile(x, top, TileID.WoodBlock);
        }

        // Palm wood walls, finished on the left of the storey and open on the right.
        for (int x = left + 1; x <= baseX + 7; x++)
        {
            for (int y = top + 1; y < floor; y++)
            {
                if (x > baseX + 2 && y < floor - 5)
                {
                    continue;
                }

                Main.tile[x, y].WallType = BuildWall;
            }
        }

        for (int x = left + 1; x < baseX + 8; x++)
        {
            for (int y = floor + 1; y < groundY; y++)
            {
                if (Main.tile[x, y].WallType != 0)
                {
                    Main.tile[x, y].WallType = BuildWall;
                }
            }
        }

        WorldGen.RangeFrame(left - 2, top - 2, baseX + 10, groundY + 2);
        PlaceAt(TileID.Chandeliers, 0, -4, top + 1);
        PlaceAt(TileID.Torches, 0, -8, floor - 3);
        PlaceAt(TileID.Torches, 0, 1, floor - 3);
        PlaceAt(TileID.Bookcases, 0, -7, floor - 1);
        PlaceAt(TileID.Tables, 1, -3, floor - 1);
        PlaceAt(TileID.Chairs, 0, -5, floor - 1);
    }

    /// <summary>Clears everything above ground level and fills or trims each column so the plot is flat at groundY.</summary>
    private void LevelPlot(int left, int right)
    {
        for (int x = left; x <= right; x++)
        {
            for (int y = groundY - 45; y < groundY; y++)
            {
                Tile tile = Main.tile[x, y];
                tile.ClearEverything();
            }

            int surface = SurfaceY(x);
            for (int y = Math.Min(surface, groundY); y < Math.Max(surface, groundY) + 1; y++)
            {
                Tile tile = Main.tile[x, y];
                if (y >= groundY)
                {
                    tile.HasTile = true;
                    tile.TileType = y == groundY ? TileID.Grass : TileID.Dirt;
                }
            }
        }

        WorldGen.RangeFrame(left - 2, groundY - 46, right + 2, groundY + 4);
    }

    private void BuildGraveyard()
    {
        LevelPlot(baseX - 1, baseX + 25);
        int placed = 0;
        for (int offset = 7; offset <= 26 && placed < 6; offset++)
        {
            if (WorldGen.PlaceObject(baseX + offset, groundY - 1, TileID.Tombstones, true, placed % 5 + 1))
            {
                WorldGen.RangeFrame(baseX + offset - 3, groundY - 4, baseX + offset + 3, groundY + 1);
                placed++;
                offset += 2;
            }
        }

        if (placed < 4)
        {
            Fail($"placed only {placed} tombstones");
        }
    }

    /// <summary>
    /// Levels a flat plot, fells nothing else, and builds a plank house that is still missing part of its roof,
    /// with a wall, furniture and light, so the tile grid is seen while building.
    /// </summary>
    private void BuildHouse()
    {
        const int reach = 14;
        LevelPlot(baseX - reach, baseX + reach);

        int houseLeft = baseX - 9;
        int houseRight = baseX + 8;
        int roof = groundY - 8;
        for (int x = houseLeft; x <= houseRight; x++)
        {
            SetTile(x, groundY, TileID.WoodBlock);
            if (x <= baseX + 3)
            {
                SetTile(x, roof, TileID.WoodBlock);
            }
        }

        for (int y = roof; y < groundY; y++)
        {
            SetTile(houseLeft, y, TileID.WoodBlock);
            if (y >= groundY - 3 || y <= roof + 1)
            {
                continue;
            }

            SetTile(houseRight, y, TileID.WoodBlock);
        }

        for (int x = houseLeft + 1; x < houseRight; x++)
        {
            for (int y = roof; y < groundY; y++)
            {
                if (y == roof && x > baseX + 3)
                {
                    continue;
                }

                Main.tile[x, y].WallType = WallID.Planked;
            }
        }

        WorldGen.RangeFrame(houseLeft - 2, roof - 2, houseRight + 2, groundY + 2);
        PlaceAt(TileID.Tables, 1, -3);
        PlaceAt(TileID.Chairs, 0, -5);
        PlaceAt(TileID.Bookcases, 0, -7);
        PlaceAt(TileID.Containers, 0, 1);
        PlaceAt(TileID.WorkBenches, 0, 4);
        PlaceAt(TileID.Torches, 0, -8, groundY - 5);
        PlaceAt(TileID.Torches, 0, -1, groundY - 5);
        PlaceAt(TileID.Torches, 0, 6, groundY - 5);
        PlaceAt(TileID.Chandeliers, 0, -4, roof + 1);
    }

    private void PlaceAt(int type, int style, int offsetX, int y = int.MinValue)
    {
        int placeY = y == int.MinValue ? groundY - 1 : y;
        bool placed = type == TileID.Torches
            ? WorldGen.PlaceTile(baseX + offsetX, placeY, type, true, true, -1, style)
            : WorldGen.PlaceObject(baseX + offsetX, placeY, type, true, style);
        if (!placed)
        {
            Mod.Logger.Warn($"{Prefix} could not place tile {type} at offset {offsetX}");
        }
    }

    private static void SetTile(int x, int y, ushort type)
    {
        Tile tile = Main.tile[x, y];
        tile.HasTile = true;
        tile.TileType = type;
        tile.Slope = SlopeType.Solid;
        tile.IsHalfBlock = false;
        tile.TileFrameX = 0;
        tile.TileFrameY = 0;
    }

    private static int SurfaceY(int x)
    {
        for (int y = Main.spawnTileY - 80; y < Main.spawnTileY + 80; y++)
        {
            Tile tile = Main.tile[x, y];
            if (tile.HasTile && Main.tileSolid[tile.TileType] && tile.TileType != TileID.Trees)
            {
                return y;
            }
        }

        return Main.spawnTileY;
    }

    /// <summary>Picks three well separated stretches of flat, wooded grassland near spawn: two natural ones and one for the house.</summary>
    private bool FindSites()
    {
        const int reach = 26;
        const int core = 14;
        const int separation = 90;
        int left = Math.Max(200, Main.spawnTileX - 1400);
        int right = Math.Min(Main.maxTilesX - 200, Main.spawnTileX + 1400);
        int[] surface = new int[right - left + 1];
        for (int x = left; x <= right; x++)
        {
            surface[x - left] = GrassSurface(x);
        }

        int[] scores = new int[surface.Length];
        for (int x = left + reach; x <= right - reach; x++)
        {
            scores[x - left] = int.MinValue;
            int trees = 0;
            int coreLow = int.MaxValue, coreHigh = 0, low = int.MaxValue, high = 0;
            bool grass = true;
            for (int dx = -reach; dx <= reach && grass; dx++)
            {
                int y = surface[x + dx - left];
                grass = y > 0;
                low = Math.Min(low, y);
                high = Math.Max(high, y);
                if (Math.Abs(dx) <= core)
                {
                    coreLow = Math.Min(coreLow, y);
                    coreHigh = Math.Max(coreHigh, y);
                }

                if (grass && Main.tile[x + dx, y - 1].HasTile && Main.tile[x + dx, y - 1].TileType == TileID.Trees)
                {
                    trees++;
                }
            }

            if (grass)
            {
                scores[x - left] = trees * 2 - (coreHigh - coreLow) * 6 - (high - low);
            }
        }

        int[] picked = new int[3];
        for (int site = 0; site < 2; site++)
        {
            int best = int.MinValue;
            int bestX = -1;
            for (int x = left + reach; x <= right - reach; x++)
            {
                if (scores[x - left] <= best || picked.Take(site).Any(other => Math.Abs(other - x) < separation))
                {
                    continue;
                }

                best = scores[x - left];
                bestX = x;
            }

            if (bestX < 0)
            {
                return false;
            }

            picked[site] = bestX;
        }

        // The house plot wants an open, flat core, so count tree tiles in the whole core rectangle.
        int bestHouse = int.MinValue;
        int houseX = -1;
        for (int x = left + reach; x <= right - reach; x++)
        {
            if (scores[x - left] == int.MinValue || picked.Take(2).Any(other => Math.Abs(other - x) < separation))
            {
                continue;
            }

            int inCore = 0;
            int outer = 0;
            int low = int.MaxValue, high = 0;
            for (int dx = -reach; dx <= reach; dx++)
            {
                int y = surface[x + dx - left];
                if (Math.Abs(dx) <= core)
                {
                    low = Math.Min(low, y);
                    high = Math.Max(high, y);
                    for (int t = y - 40; t < y; t++)
                    {
                        if (Main.tile[x + dx, t].HasTile && Main.tile[x + dx, t].TileType == TileID.Trees)
                        {
                            inCore++;
                        }
                    }
                }
                else if (Main.tile[x + dx, y - 1].HasTile && Main.tile[x + dx, y - 1].TileType == TileID.Trees)
                {
                    outer++;
                }
            }

            int score = outer * 2 - inCore * 3 - (high - low) * 8;
            if (score > bestHouse)
            {
                bestHouse = score;
                houseX = x;
            }
        }

        if (houseX < 0)
        {
            return false;
        }

        picked[2] = houseX;
        for (int i = 0; i < 3; i++)
        {
            sites[i] = new Point(picked[i], surface[picked[i] - left]);
        }

        // The house plot is levelled to its median ground height.
        int[] heights = Enumerable.Range(-core, core * 2 + 1).Select(dx => surface[houseX + dx - left]).OrderBy(y => y).ToArray();
        sites[2] = new Point(houseX, heights[heights.Length / 2]);
        return true;
    }

    /// <summary>The y of open-air grass in a column, or 0 when the surface there is anything else.</summary>
    private static int GrassSurface(int x)
    {
        for (int y = Main.spawnTileY - 60; y < Main.spawnTileY + 60; y++)
        {
            Tile tile = Main.tile[x, y];
            if (tile.LiquidAmount > 0 || tile.WallType != WallID.None)
            {
                return 0;
            }

            if (tile.HasTile && Main.tileSolid[tile.TileType])
            {
                return tile.TileType == TileID.Grass ? y : 0;
            }
        }

        return 0;
    }

    private void RequestSave(string file)
    {
        waitingForSave = true;
        pendingFile = file;
    }

    private void OnPostDraw(GameTime gameTime)
    {
        if (!active || done || Main.dedServ)
        {
            return;
        }

        // The Resource Packs screen is a main menu: world and UI updates stop while it is open, so it advances per frame.
        if (shotIndex == ResourcePackShot && !waitingForSave)
        {
            UpdateResourcePackShot();
        }

        if (!waitingForSave)
        {
            return;
        }

        waitingForSave = false;
        string path = Path.Combine(captureDir, pendingFile);
        try
        {
            SaveScreenshot(path);
        }
        catch (Exception exception)
        {
            Fail($"could not save {pendingFile}: {exception}");
            return;
        }

        Mod.Logger.Info($"{Prefix} SAVED {pendingFile}");
        savedCount++;
        shotIndex = -1;
        phase = 0;
        timer = 0;
        if (savedCount >= ShotFiles.Length)
        {
            if (timedOut)
            {
                Fail("a shot never finished, see UNCLEAR lines");
                return;
            }

            done = true;
            Mod.Logger.Info($"{Prefix} DONE");
            Main.instance.Exit();
        }
    }

    private void SaveScreenshot(string path)
    {
        GraphicsDevice graphics = Main.instance.GraphicsDevice;
        int width = graphics.PresentationParameters.BackBufferWidth;
        int height = graphics.PresentationParameters.BackBufferHeight;
        Color[] data = new Color[width * height];
        graphics.GetBackBufferData(data);
        using Texture2D texture = new(graphics, width, height);
        texture.SetData(data);
        using FileStream stream = File.Create(path);
        texture.SaveAsPng(stream, width, height);
    }

    private void Fail(string message)
    {
        Mod.Logger.Error($"{Prefix} FAIL {message}");
        done = true;
        Main.instance.Exit();
    }

    private static Type FindModType(string fullName)
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .Select(assembly => assembly.GetType(fullName, throwOnError: false))
            .FirstOrDefault(type => type != null);
    }

    private static object GetConfig(string typeName)
    {
        Type type = FindModType(typeName);
        if (type == null)
        {
            return null;
        }

        FieldInfo instance = type.GetField("Instance", BindingFlags.Public | BindingFlags.Static);
        if (instance?.GetValue(null) is ModConfig fieldConfig)
        {
            return fieldConfig;
        }

        MethodInfo getInstance = typeof(ModContent).GetMethods()
            .FirstOrDefault(method => method.Name == "GetInstance" && method.IsGenericMethodDefinition && method.GetParameters().Length == 0);
        return getInstance?.MakeGenericMethod(type).Invoke(null, null);
    }

    private void SetConfig(string typeName, string propertyName, object value)
    {
        object config = GetConfig(typeName);
        PropertyInfo property = config?.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        if (property == null)
        {
            Fail($"config {typeName}.{propertyName} was not found");
            return;
        }

        property.SetValue(config, value);
    }

    private static object EnumValue(string enumTypeName, string member)
    {
        Type type = FindModType(enumTypeName);
        return type == null ? member : Enum.Parse(type, member);
    }

    private void ApplyPvpLock(string mode)
    {
        SetConfig("TerrariaQoL.Common.PvpLockConfig", "Lock", EnumValue("TerrariaQoL.Common.PvpLockMode", mode));
    }
}
