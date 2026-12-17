using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.UI;
using VanillaSearchBar = Terraria.GameContent.UI.Elements.UISearchBar;

namespace TerrariaQoLCapture;

/// <summary>
/// Test-only client screenshot helper for scripts/capture.sh. Stages fixed scenes in a fresh
/// world, drives the real game UI and mod hooks, and saves the real game backbuffer as PNGs.
/// It only runs when TERRARIA_QOL_CAPTURE=1 is set and is never part of the release mod.
/// </summary>
public class CaptureSystem : ModSystem
{
    private const string Prefix = "TERRARIA_QOL_CAPTURE";
    private const string CapturePlayerName = "Capture";

    private static readonly string[] ShotFiles =
    {
        "cursor.png",
        "tile-grid.png",
        "particles-visible.png",
        "particles-suppressed.png",
        "fog.png",
        "pvp-lock.png",
    };

    private bool active;
    private bool menuRun;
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
    private Vector2 cameraFocus;
    private int burstFrames;
    private bool menuOpened;
    private bool menuQuerySet;
    private UIState menuState;
    private int menuTimer;

    public override void Load()
    {
        active = Environment.GetEnvironmentVariable("TERRARIA_QOL_CAPTURE") == "1" && !Main.dedServ;
        if (!active)
        {
            return;
        }

        menuRun = Environment.GetEnvironmentVariable("TERRARIA_QOL_CAPTURE_MENU") == "1";
        captureDir = Environment.GetEnvironmentVariable("TERRARIA_QOL_CAPTURE_DIR") ?? "";
        if (string.IsNullOrEmpty(captureDir))
        {
            captureDir = Path.Combine(Directory.GetCurrentDirectory(), "docs", "screenshots");
        }

        Directory.CreateDirectory(captureDir);
        Main.OnPostDraw += OnPostDraw;
        Mod.Logger.Info($"{Prefix} START dir={captureDir} menu={menuRun}");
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
        burstFrames = 0;
    }

    public override void ModifyScreenPosition()
    {
        if (!active || menuRun || done || Main.dedServ || Main.gameMenu)
        {
            return;
        }

        Main.screenPosition = cameraFocus - new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f);
    }

    public override void PostUpdateEverything()
    {
        if (!active || Main.dedServ || done)
        {
            return;
        }

        if (menuRun)
        {
            UpdateMenu();
            return;
        }

        if (Main.gameMenu)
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
            if (savedCount >= ShotFiles.Length)
            {
                return;
            }

            StartShot(savedCount);
            return;
        }

        ApplyAmbientState();
        ClearClutter();
        timer++;
        switch (shotIndex)
        {
            case 0:
                UpdateCursorShot();
                break;
            case 1:
                UpdateTileGridShot();
                break;
            case 2:
                UpdateParticleShot(suppressed: false);
                break;
            case 3:
                UpdateParticleShot(suppressed: true);
                break;
            case 4:
                UpdateFogShot();
                break;
            default:
                UpdatePvpShot();
                break;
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
        player.statLifeMax = 100;
        player.statLife = 100;
        player.statManaMax = 20;
        player.statMana = 20;
        PlayerFileData.CreateAndSave(player);
        Mod.Logger.Info($"{Prefix} created capture player");
    }

    private void UpdateMenu()
    {
        if (!Main.gameMenu)
        {
            return;
        }

        menuTimer++;
        if (menuTimer < 120 || Main.MenuUI.CurrentState == null)
        {
            return;
        }

        if (!menuOpened)
        {
            menuOpened = true;
            menuState = Main.MenuUI.CurrentState;
            Main.OpenResourcePacksMenu(menuState);
            Mod.Logger.Info($"{Prefix} opened Resource Packs menu");
            timer = 0;
            return;
        }

        if (!menuQuerySet && timer >= 30)
        {
            VanillaSearchBar bar = FindSearchBar(Main.MenuUI.CurrentState);
            if (bar == null)
            {
                Fail("search bar was not found on the Resource Packs screen");
                return;
            }

            bar.SetContents("forest", forced: true);
            menuQuerySet = true;
            timer = 0;
            Mod.Logger.Info($"{Prefix} set search query");
            return;
        }

        if (menuQuerySet && timer >= 35 && !waitingForSave)
        {
            waitingForSave = true;
            pendingFile = "resource-packs.png";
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

    private void StartShot(int index)
    {
        shotIndex = index;
        phase = 0;
        timer = 0;
        waitingForSave = false;
        burstFrames = 0;
        Main.playerInventory = false;
        Main.HoverItem = new Item();
        Main.hoverItemName = "";
        Main.mouseText = false;
        Main.chatMonitor.Clear();
        Main.MouseShowBuildingGrid = false;
        Main.SmartCursorWanted_Mouse = false;
        Main.mouseX = 5;
        Main.mouseY = Main.screenHeight - 5;
        PlayerInput.MouseX = Main.mouseX;
        PlayerInput.MouseY = Main.mouseY;
        Player player = Main.LocalPlayer;
        ClearPlayer(player);
        SetDefaultsForShot(index, player);
        if (baseX == 0)
        {
            StageWorld(player);
        }

        ApplyAmbientState();
        MovePlayerForShot(index, player);
        Lighting.Clear();
        Mod.Logger.Info($"{Prefix} STAGED {ShotFiles[index]}");
    }

    private void SetDefaultsForShot(int index, Player player)
    {
        SetConfig("TerrariaQoL.Common.QoLConfig", "CursorEnabled", true);
        SetConfig("TerrariaQoL.Common.QoLConfig", "CursorOpacityMode", EnumValue("TerrariaQoL.Common.CursorOpacity", "Translucent"));
        SetConfig("TerrariaQoL.Common.QoLConfig", "CursorCustomOpacityPercent", 40);
        SetConfig("TerrariaQoL.Common.QoLConfig", "CursorShowHeldItem", true);
        SetConfig("TerrariaQoL.Common.QoLConfig", "CursorKeepOpaqueInUi", true);
        SetConfig("TerrariaQoL.Common.QoLConfig", "CursorHeldItemScale", 1f);
        SetConfig("TerrariaQoL.Common.QoLConfig", "CursorHeldItemOpacityPercent", 100);
        SetConfig("TerrariaQoL.Common.QoLConfig", "TileGridEnabled", true);
        SetConfig("TerrariaQoL.Common.QoLConfig", "TileGridOpacityPercent", 50);
        SetConfig("TerrariaQoL.Common.QoLConfig", "TileGridMovementFadePercent", 100);
        SetConfig("TerrariaQoL.Common.QoLConfig", "TileGridHideDuringBosses", false);
        SetConfig("TerrariaQoL.Common.QoLConfig", "ParticleEffectsEnabled", index != 2);
        SetConfig("TerrariaQoL.Common.QoLConfig", "ParticleEffectsDisableDust", true);
        SetConfig("TerrariaQoL.Common.QoLConfig", "ParticleEffectsDisableParticles", true);
        SetConfig("TerrariaQoL.Common.QoLConfig", "ParticleEffectsDisableGore", true);
        SetConfig("TerrariaQoL.Common.QoLConfig", "ParticleEffectsOnlyDuringBossFights", false);
        SetConfig("TerrariaQoL.Common.QoLConfig", "ParticleEffectsIncludeEvents", false);
        SetConfig("TerrariaQoL.Common.QoLConfig", "RemoveFogEnabled", true);
        SetConfig("TerrariaQoL.Common.QoLConfig", "RemoveFogRainMistOpacity", 0);
        SetConfig("TerrariaQoL.Common.QoLConfig", "RemoveFogGraveyardFogOpacity", 0);
        SetConfig("TerrariaQoL.Common.QoLConfig", "PackSearchEnabled", true);

        player.statLifeMax = 400;
        player.statLife = 400;
        player.statManaMax = 200;
        player.statMana = 200;
        player.armor[0].SetDefaults(ItemID.HallowedHelmet);
        player.armor[1].SetDefaults(ItemID.HallowedPlateMail);
        player.armor[2].SetDefaults(ItemID.HallowedGreaves);
        player.inventory[0].SetDefaults(ItemID.GoldBroadsword);
        player.inventory[1].SetDefaults(ItemID.Torch);
        player.inventory[1].stack = 99;
        player.inventory[2].SetDefaults(ItemID.Wood);
        player.inventory[2].stack = 999;
        player.inventory[3].SetDefaults(ItemID.GoldPickaxe);
        player.inventory[4].SetDefaults(ItemID.GreaterHealingPotion);
        player.inventory[4].stack = 15;
        player.inventory[5].SetDefaults(ItemID.TruffleWorm);
        player.inventory[6].SetDefaults(ItemID.MagicMirror);
        player.selectedItem = index == 1 ? 2 : 0;
    }

    private void MovePlayerForShot(int index, Player player)
    {
        int tileX = baseX + (index == 4 ? 10 : index == 5 ? -2 : index >= 2 && index <= 3 ? 2 : 0);
        player.position = new Vector2(tileX * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        player.velocity = Vector2.Zero;
        player.fallStart = (int)(player.position.Y / 16f);
        player.fallStart2 = player.fallStart;
        player.direction = 1;
        player.selectedItem = index == 1 ? 2 : 0;
        player.itemAnimation = 0;
        player.itemTime = 0;

        if (index == 4)
        {
            cameraFocus = new Vector2((baseX + 8.5f) * 16f, (groundY - 6f) * 16f);
        }
        else if (index == 5)
        {
            cameraFocus = new Vector2((baseX + 1f) * 16f, (groundY - 7f) * 16f);
        }
        else
        {
            cameraFocus = new Vector2((baseX + 2f) * 16f, (groundY - 6.5f) * 16f);
        }
    }

    private void SetMouse(int x, int y)
    {
        Main.mouseX = x;
        Main.mouseY = y;
        PlayerInput.MouseX = x;
        PlayerInput.MouseY = y;
    }

    private void UpdateCursorShot()
    {
        KeepPlayerStill();
        SetMouse(1020, 400);
        if (phase == 0 && timer >= 75)
        {
            phase = 1;
            RequestSave(ShotFiles[shotIndex]);
        }
    }

    private void UpdateTileGridShot()
    {
        KeepPlayerStill();
        Main.MouseShowBuildingGrid = true;
        Main.SmartCursorWanted_Mouse = false;
        SetMouse(900, 470);
        if (phase == 0 && timer >= 130)
        {
            phase = 1;
            RequestSave(ShotFiles[shotIndex]);
        }
    }

    private void UpdateParticleShot(bool suppressed)
    {
        KeepPlayerStill();
        SetMouse(1200, 610);
        if (phase == 0 && timer >= 35)
        {
            phase = 1;
            timer = 0;
            burstFrames = 0;
            return;
        }

        if (phase == 1)
        {
            if (burstFrames < 8)
            {
                SpawnBurst();
                burstFrames++;
                return;
            }

            phase = 2;
            timer = 0;
            return;
        }

        if (phase == 2 && timer >= 30)
        {
            phase = 3;
            RequestSave(suppressed ? "particles-suppressed.png" : "particles-visible.png");
        }
    }

    private void SpawnBurst()
    {
        Vector2 center = new((baseX + 7f) * 16f, (groundY - 2.2f) * 16f);
        for (int i = 0; i < 16; i++)
        {
            Vector2 offset = Main.rand.NextVector2Circular(52f, 36f);
            Vector2 velocity = Main.rand.NextVector2Circular(3.4f, 2.6f);
            int dustType = i % 3 == 0 ? DustID.Smoke : DustID.Torch;
            Dust.NewDustPerfect(center + offset, dustType, velocity, 0, Color.White, i % 3 == 0 ? 1.1f : 1.35f);
        }

        for (int i = 0; i < 5; i++)
        {
            Vector2 offset = Main.rand.NextVector2Circular(34f, 26f);
            Vector2 velocity = new(Main.rand.NextFloat(-2.2f, 2.2f), Main.rand.NextFloat(-3.4f, -0.8f));
            Gore.NewGore(null, center + offset, velocity, 1, 1f);
        }

        ParticleOrchestrator.SpawnParticlesDirect(
            ParticleOrchestraType.TerraBlade,
            new ParticleOrchestraSettings { PositionInWorld = center + Main.rand.NextVector2Circular(28f, 20f) });
    }

    private void UpdateFogShot()
    {
        KeepPlayerStill();
        Main.raining = true;
        Main.maxRaining = 1f;
        Main.cloudAlpha = 0.35f;
        Main.GraveyardVisualIntensity = 0.25f;
        SetMouse(1180, 620);
        if (phase == 0 && timer >= 110)
        {
            phase = 1;
            RequestSave(ShotFiles[shotIndex]);
        }
    }

    private void UpdatePvpShot()
    {
        KeepPlayerStill();
        if (phase == 0 && timer >= 25)
        {
            ApplyPvpLock("AlwaysOn");
            Main.chatMonitor.Clear();
            Main.LocalPlayer.hostile = false;
            phase = 1;
            timer = 0;
            return;
        }

        if (phase == 1 && timer >= 12)
        {
            Main.playerInventory = true;
            SetMouse(60, 60);
            phase = 2;
            timer = 0;
            return;
        }

        if (phase == 2 && timer >= 35)
        {
            phase = 3;
            RequestSave(ShotFiles[shotIndex]);
        }
    }

    private void KeepPlayerStill()
    {
        Player player = Main.LocalPlayer;
        player.velocity = Vector2.Zero;
        player.itemAnimation = Math.Max(player.itemAnimation, 0);
    }

    private void ApplyAmbientState()
    {
        Main.dayTime = true;
        Main.time = 16200.0;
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
        Main.GraveyardVisualIntensity = 0f;
        Main.GameZoomTarget = 1.5f;
        Main.SmartCursorWanted_Mouse = false;
        if (Main.LocalPlayer != null)
        {
            Main.LocalPlayer.statLife = Main.LocalPlayer.statLifeMax;
            Main.LocalPlayer.statMana = Main.LocalPlayer.statManaMax;
            Main.LocalPlayer.velocity = Vector2.Zero;
        }
    }

    private static void ClearClutter()
    {
        InGameNotificationsTracker.Clear();
        for (int i = 0; i < Main.npc.Length; i++)
        {
            if (Main.npc[i].active)
            {
                Main.npc[i].active = false;
            }
        }

        for (int i = 0; i < Main.item.Length; i++)
        {
            if (Main.item[i].active)
            {
                Main.item[i].active = false;
            }
        }

        for (int i = 0; i < Main.projectile.Length; i++)
        {
            if (Main.projectile[i].active)
            {
                Main.projectile[i].active = false;
            }
        }

        for (int i = 0; i < Main.popupText.Length; i++)
        {
            Main.popupText[i].active = false;
        }
    }

    private void RequestSave(string file)
    {
        waitingForSave = true;
        pendingFile = file;
    }

    private void OnPostDraw(GameTime gameTime)
    {
        if (!active || done || Main.dedServ || !waitingForSave)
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
        if (menuRun || savedCount >= ShotFiles.Length)
        {
            if (menuRun && pendingFile == "resource-packs.png")
            {
                done = true;
                Mod.Logger.Info($"{Prefix} DONE");
                Main.instance.Exit();
            }
            else if (!menuRun)
            {
                done = true;
                Mod.Logger.Info($"{Prefix} DONE");
                Main.instance.Exit();
            }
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

    private void ClearPlayer(Player player)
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

        player.selectedItem = 0;
        player.itemAnimation = 0;
        player.itemTime = 0;
        player.velocity = Vector2.Zero;
    }

    private void StageWorld(Player player)
    {
        baseX = Main.spawnTileX;
        groundY = FindGroundY(baseX);
        BuildClearing();
        BuildHouse();
        BuildCamp();
        BuildGraveyard();
        player.position = new Vector2(baseX * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        Lighting.Clear();
        Mod.Logger.Info($"{Prefix} staged world baseX={baseX} groundY={groundY}");
    }

    private int FindGroundY(int x)
    {
        int start = Math.Clamp(Main.spawnTileY - 8, 40, Main.maxTilesY - 80);
        for (int y = start; y < Main.maxTilesY - 40; y++)
        {
            Tile tile = Main.tile[x, y];
            if (!tile.HasTile)
            {
                continue;
            }

            if (tile.TileType == TileID.Grass
                || tile.TileType == TileID.Dirt
                || tile.TileType == TileID.Stone
                || tile.TileType == TileID.Sand
                || tile.TileType == TileID.SnowBlock)
            {
                return y;
            }
        }

        return Math.Clamp(Main.spawnTileY, 60, Main.maxTilesY - 60);
    }

    private void BuildClearing()
    {
        int left = baseX - 22;
        int right = baseX + 25;
        int top = Math.Max(5, groundY - 34);
        int bottom = Math.Min(Main.maxTilesY - 10, groundY + 16);
        for (int x = left; x <= right; x++)
        {
            for (int y = top; y <= bottom; y++)
            {
                Tile tile = Main.tile[x, y];
                tile.HasTile = false;
                tile.WallType = WallID.None;
                tile.LiquidAmount = 0;
                tile.HasActuator = false;
                tile.IsActuated = false;
                tile.RedWire = false;
                tile.GreenWire = false;
                tile.BlueWire = false;
                tile.YellowWire = false;
                tile.TileFrameX = 0;
                tile.TileFrameY = 0;
            }
        }

        for (int x = left; x <= right; x++)
        {
            for (int y = groundY; y <= bottom; y++)
            {
                int type = TileID.Dirt;
                if (y == groundY)
                {
                    type = TileID.Grass;
                }
                else if (y > groundY + 5)
                {
                    type = TileID.Stone;
                }

                SetTile(x, y, (ushort)type);
            }
        }
    }

    private void BuildHouse()
    {
        int left = baseX - 18;
        int right = baseX - 7;
        int floor = groundY - 1;
        int top = groundY - 8;
        for (int x = left; x <= right; x++)
        {
            SetTile(x, top, TileID.WoodBlock);
            SetTile(x, floor, TileID.WoodBlock);
        }

        for (int y = top; y <= floor; y++)
        {
            SetTile(left, y, TileID.WoodBlock);
            SetTile(right, y, TileID.WoodBlock);
        }

        for (int x = left + 1; x < right; x++)
        {
            for (int y = top + 1; y < floor; y++)
            {
                SetWall(x, y, WallID.Wood);
            }
        }

        // Doorway on the east wall so the player can walk out towards the camp.
        for (int y = floor - 2; y <= floor - 1; y++)
        {
            Tile door = Main.tile[right, y];
            door.HasTile = false;
            door.WallType = WallID.Wood;
        }

        WorldGen.PlaceObject(left + 4, groundY - 1, TileID.Tables, true, 0);
        WorldGen.PlaceObject(left + 3, groundY - 1, TileID.Chairs, true, 0);
        WorldGen.PlaceObject(left + 1, groundY - 1, TileID.Containers, true, 0);
        WorldGen.PlaceTile(left + 7, groundY - 4, TileID.Torches, true);
        WorldGen.PlaceTile(right - 2, groundY - 4, TileID.Torches, true);
        FrameArea(left - 2, top - 2, right + 2, groundY + 2);
    }

    private void BuildCamp()
    {
        WorldGen.PlaceObject(baseX + 5, groundY - 1, TileID.Campfire, true, 0);
        WorldGen.PlaceTile(baseX + 1, groundY - 1, TileID.WoodBlock, true);
        WorldGen.PlaceTile(baseX + 1, groundY - 2, TileID.WoodBlock, true);
        WorldGen.PlaceTile(baseX + 1, groundY - 3, TileID.Torches, true);
        WorldGen.PlaceTile(baseX + 10, groundY - 1, TileID.WoodBlock, true);
        WorldGen.PlaceTile(baseX + 10, groundY - 2, TileID.WoodBlock, true);
        WorldGen.PlaceTile(baseX + 10, groundY - 3, TileID.Torches, true);
        WorldGen.PlaceObject(baseX - 2, groundY - 1, TileID.WorkBenches, true, 0);
        WorldGen.PlaceObject(baseX + 14, groundY - 1, TileID.Containers, true, 1);
        WorldGen.PlaceObject(baseX + 15, groundY - 1, TileID.Chairs, true, 0);
        FrameArea(baseX - 6, groundY - 10, baseX + 18, groundY + 2);
    }

    private void BuildGraveyard()
    {
        for (int i = 0; i < 7; i++)
        {
            int x = baseX + 16 + i * 2;
            if (x > baseX + 24)
            {
                break;
            }

            WorldGen.PlaceObject(x, groundY - 1, TileID.Tombstones, true, i % 5 + 1);
        }

        FrameArea(baseX + 15, groundY - 4, baseX + 25, groundY + 1);
    }

    private static void SetTile(int x, int y, ushort type)
    {
        Tile tile = Main.tile[x, y];
        tile.HasTile = true;
        tile.TileType = type;
        tile.TileFrameX = 0;
        tile.TileFrameY = 0;
        tile.HasActuator = false;
        tile.IsActuated = false;
        tile.LiquidAmount = 0;
    }

    private static void SetWall(int x, int y, ushort type)
    {
        Tile tile = Main.tile[x, y];
        tile.WallType = type;
        tile.WallFrameX = 0;
        tile.WallFrameY = 0;
    }

    private static void FrameArea(int left, int top, int right, int bottom)
    {
        for (int x = left; x <= right; x++)
        {
            for (int y = top; y <= bottom; y++)
            {
                if (x >= 0 && x < Main.maxTilesX && y >= 0 && y < Main.maxTilesY)
                {
                    WorldGen.SquareTileFrame(x, y, resetFrame: true);
                }
            }
        }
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

    private static void SetConfig(string typeName, string propertyName, object value)
    {
        object config = GetConfig(typeName);
        if (config == null)
        {
            return;
        }

        config.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance)?.SetValue(config, value);
    }

    private static object EnumValue(string enumTypeName, string member)
    {
        Type type = FindModType(enumTypeName);
        return type == null ? member : Enum.Parse(type, member);
    }

    private static void ApplyPvpLock(string mode)
    {
        Type commandType = FindModType("TerrariaQoL.Common.PvpLockCommand");
        Type modeType = FindModType("TerrariaQoL.Common.PvpLockMode");
        MethodInfo apply = commandType?.GetMethod("Apply", BindingFlags.Public | BindingFlags.Static);
        if (apply == null || modeType == null)
        {
            return;
        }

        apply.Invoke(null, new[] { Enum.Parse(modeType, mode) });
    }
}
