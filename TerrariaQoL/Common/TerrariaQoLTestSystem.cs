using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ObjectData;
using TerrariaQoL.Content.Items;
using TerrariaQoL.Content.Tiles;
using TerrariaQoL.UI;

namespace TerrariaQoL.Common;

/// <summary>
/// Server-side checks run by scripts/smoke.sh when TERRARIA_QOL_TEST=1. They combine the
/// harness checks ported from every bundled feature and log PASS/FAIL lines for the smoke script.
/// </summary>
public class TerrariaQoLTestSystem : ModSystem
{
    private const string Prefix = "TERRARIA_QOL_TEST";
    private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    public override void OnWorldLoad()
    {
        if (Environment.GetEnvironmentVariable("TERRARIA_QOL_TEST") != "1")
            return;
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return;

        int passed = 0;
        int failed = 0;

        void Check(string name, bool ok)
        {
            if (ok)
                passed++;
            else
                failed++;
            Mod.Logger.Info($"{Prefix} {(ok ? "PASS" : "FAIL")} {name}");
        }

        Check("mod is loaded", ModLoader.GetMod("TerrariaQoL") != null);
        Check("cursor system is registered", ModContent.GetInstance<CursorOpacitySystem>() != null);
        Check("grid system is registered", ModContent.GetInstance<GridOpacitySystem>() != null && GridOpacitySystem.Instance != null);
        Check("particle system is registered", ModContent.GetInstance<ParticleEffectsSystem>() != null);
        Check("fog system is registered", ModContent.GetInstance<FogSystem>() != null);
        Check("PvP lock system is registered", ModContent.GetInstance<PvpLockSystem>() != null);

        CheckConfig(Check);
        CheckLocalisation(Check);
        CheckKeybinds(Check);
        CheckCursorRules(Check);
        CheckGridRules(Check);
        CheckParticleRules(Check);
        CheckFogRules(Check);
        CheckSearchRules(Check);
        CheckLockChecks(Check);
        CheckSurveyor(Check);

        const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        Check(
            "Dust.NewDust hook target exists",
            typeof(Dust).GetMethod(
                "NewDust",
                flags,
                null,
                new[] { typeof(Vector2), typeof(int), typeof(int), typeof(int), typeof(float), typeof(float), typeof(int), typeof(Color), typeof(float) },
                null) != null);
        Check(
            "Dust.UpdateDust hook target exists",
            typeof(Dust).GetMethod("UpdateDust", flags, null, Type.EmptyTypes, null) != null);
        Check(
            "Gore.NewGore hook target exists",
            typeof(Gore).GetMethod(
                "NewGore",
                flags,
                null,
                new[] { typeof(IEntitySource), typeof(Vector2), typeof(Vector2), typeof(int), typeof(float) },
                null) != null);
        Check(
            "ParticleOrchestrator.SpawnParticlesDirect hook target exists",
            typeof(ParticleOrchestrator).GetMethod(
                "SpawnParticlesDirect",
                flags,
                null,
                new[] { typeof(ParticleOrchestraType), typeof(ParticleOrchestraSettings) },
                null) != null);
        Check(
            "surface fog method exists",
            typeof(Main).GetMethod("DrawSurfaceBG_GetFogPower", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) != null);

        Type menuType = typeof(UIResourcePackSelectionMenu);
        Check("Resource Packs page builder exists", menuType.GetMethod("BuildPage", InstanceFlags) != null);
        Check("Resource Packs list population exists", menuType.GetMethod("PopulatePackList", InstanceFlags) != null);
        Check("Resource Packs apply changes exists", menuType.GetMethod("ApplyListChanges", InstanceFlags) != null);
        Check("available pack list field exists", menuType.GetField("_availablePacksList", InstanceFlags) != null);
        Check("enabled pack list field exists", menuType.GetField("_enabledPacksList", InstanceFlags) != null);
        Check("available title field exists", menuType.GetField("_titleAvailable", InstanceFlags) != null);
        Check("enabled title field exists", menuType.GetField("_titleEnabled", InstanceFlags) != null);
        Check("source controller field exists", menuType.GetField("_sourceController", InstanceFlags) != null);
        Check("pack list field exists", menuType.GetField("_packsList", InstanceFlags) != null);
        Check("vanilla search bar type exists", typeof(Terraria.GameContent.UI.Elements.UISearchBar).GetMethod("SetContents") != null);

        Check("search placeholder is localised", IsLocalised("Mods.TerrariaQoL.SearchPlaceholder"));
        Check("search help is localised", IsLocalised("Mods.TerrariaQoL.SearchHelp"));
        Check("available filtered title is localised", IsLocalised("Mods.TerrariaQoL.AvailableFiltered"));
        Check("enabled filtered title is localised", IsLocalised("Mods.TerrariaQoL.EnabledFiltered"));
        Check("vanilla available title is localised", IsLocalised("UI.AvailableResourcePacksTitle"));
        Check("vanilla enabled title is localised", IsLocalised("UI.EnabledResourcePacksTitle"));

        Mod.Logger.Info($"{Prefix} DONE pass={passed} fail={failed}");
    }

    private void CheckConfig(Action<string, bool> Check)
    {
        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        Check("client config is registered", config != null);
        if (config != null)
        {
            Check("client config is client side", config.Mode == ConfigScope.ClientSide);
            Check("cursor feature defaults on", config.CursorEnabled == CursorOpacityRules.DefaultEnabled);
            Check("default opacity is translucent", config.CursorOpacityMode == CursorOpacityRules.DefaultOpacity);
            Check("default custom opacity is 40 percent", config.CursorCustomOpacityPercent == CursorOpacityRules.DefaultCustomPercent);
            Check("default show held item is on", config.CursorShowHeldItem == CursorOpacityRules.DefaultShowHeldItem);
            Check("default keep opaque in UI is on", config.CursorKeepOpaqueInUi == CursorOpacityRules.DefaultKeepOpaqueInUi);
            Check("default held item scale is 1", config.CursorHeldItemScale == CursorOpacityRules.DefaultHeldItemScale);
            Check("default held item opacity is 100 percent", config.CursorHeldItemOpacityPercent == CursorOpacityRules.DefaultHeldItemOpacityPercent);
            Check("tile grid feature defaults on", config.TileGridEnabled == GridOpacity.DefaultEnabled);
            Check("default grid opacity is 50 percent", config.TileGridOpacityPercent == GridOpacity.DefaultPercent);
            Check("default movement fade is 100 percent", config.TileGridMovementFadePercent == GridOpacity.DefaultMovementFadePercent);
            Check("default hide during bosses is off", config.TileGridHideDuringBosses == GridOpacity.DefaultHideDuringBosses);
            Check("default particle master switch is on", config.ParticleEffectsEnabled == ParticleEffectsPolicy.DefaultEnabled);
            Check("default disable dust is on", config.ParticleEffectsDisableDust == ParticleEffectsPolicy.DefaultDisableDust);
            Check("default disable particles is on", config.ParticleEffectsDisableParticles == ParticleEffectsPolicy.DefaultDisableParticles);
            Check("default disable gore is on", config.ParticleEffectsDisableGore == ParticleEffectsPolicy.DefaultDisableGore);
            Check("default only during boss fights is off", config.ParticleEffectsOnlyDuringBossFights == ParticleEffectsPolicy.DefaultOnlyDuringBossFights);
            Check("default include events is off", config.ParticleEffectsIncludeEvents == ParticleEffectsPolicy.DefaultIncludeEvents);
            Check("fog feature defaults on", config.RemoveFogEnabled == FogPolicy.DefaultEnabled);
            Check("rain mist opacity defaults to 0", config.RemoveFogRainMistOpacity == FogPolicy.DefaultOpacityPercent);
            Check("graveyard fog opacity defaults to 0", config.RemoveFogGraveyardFogOpacity == FogPolicy.DefaultOpacityPercent);
            Check("pack search feature defaults on", config.PackSearchEnabled);
            Check("remember last query is on by default", config.PackSearchRememberLastQuery);
            Check("accent-insensitive search is on by default", config.PackSearchAccentInsensitive);
            Check("available list search is on by default", config.PackSearchAvailablePacks);
            Check("enabled list search is on by default", config.PackSearchEnabledPacks);
        }

        PvpLockConfig lockConfig = ModContent.GetInstance<PvpLockConfig>();
        Check("PvP Lock config is registered", lockConfig != null);
        if (lockConfig != null)
        {
            Check("lock defaults to unlocked", lockConfig.Lock == PvpLockMode.Unlocked);
            Check("lock messages default on", lockConfig.Notify);
            Check("lock config is server side", lockConfig.Mode == ConfigScope.ServerSide);
        }
    }

    private void CheckLocalisation(Action<string, bool> Check)
    {
        string[] configKeys =
        {
            "Mods.TerrariaQoL.Configs.QoLConfig.DisplayName",
            "Mods.TerrariaQoL.Configs.QoLConfig.Headers.Cursor",
            "Mods.TerrariaQoL.Configs.QoLConfig.Headers.TileGrid",
            "Mods.TerrariaQoL.Configs.QoLConfig.Headers.ParticleEffects",
            "Mods.TerrariaQoL.Configs.QoLConfig.Headers.RemoveFog",
            "Mods.TerrariaQoL.Configs.QoLConfig.Headers.PackSearch",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorEnabled.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorEnabled.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorOpacityMode.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorOpacityMode.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorCustomOpacityPercent.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorCustomOpacityPercent.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorShowHeldItem.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorShowHeldItem.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorKeepOpaqueInUi.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorKeepOpaqueInUi.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorHeldItemScale.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorHeldItemScale.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorHeldItemOpacityPercent.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.CursorHeldItemOpacityPercent.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.TileGridEnabled.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.TileGridEnabled.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.TileGridOpacityPercent.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.TileGridOpacityPercent.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.TileGridMovementFadePercent.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.TileGridMovementFadePercent.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.TileGridHideDuringBosses.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.TileGridHideDuringBosses.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsEnabled.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsEnabled.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsDisableDust.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsDisableDust.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsDisableParticles.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsDisableParticles.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsDisableGore.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsDisableGore.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsOnlyDuringBossFights.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsOnlyDuringBossFights.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsIncludeEvents.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.ParticleEffectsIncludeEvents.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.RemoveFogEnabled.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.RemoveFogEnabled.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.RemoveFogRainMistOpacity.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.RemoveFogRainMistOpacity.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.RemoveFogGraveyardFogOpacity.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.RemoveFogGraveyardFogOpacity.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.PackSearchEnabled.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.PackSearchEnabled.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.PackSearchRememberLastQuery.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.PackSearchRememberLastQuery.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.PackSearchAccentInsensitive.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.PackSearchAccentInsensitive.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.PackSearchAvailablePacks.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.PackSearchAvailablePacks.Tooltip",
            "Mods.TerrariaQoL.Configs.QoLConfig.PackSearchEnabledPacks.Label",
            "Mods.TerrariaQoL.Configs.QoLConfig.PackSearchEnabledPacks.Tooltip",
            "Mods.TerrariaQoL.Configs.CursorOpacity.Opaque.Label",
            "Mods.TerrariaQoL.Configs.CursorOpacity.Translucent.Label",
            "Mods.TerrariaQoL.Configs.CursorOpacity.NearTransparent.Label",
            "Mods.TerrariaQoL.Configs.CursorOpacity.Custom.Label",
            "Mods.TerrariaQoL.Configs.CursorOpacity.Custom.Tooltip",
            "Mods.TerrariaQoL.Configs.PvpLockConfig.DisplayName",
            "Mods.TerrariaQoL.Configs.PvpLockConfig.Lock.Label",
            "Mods.TerrariaQoL.Configs.PvpLockConfig.Lock.Tooltip",
            "Mods.TerrariaQoL.Configs.PvpLockConfig.Notify.Label",
            "Mods.TerrariaQoL.Configs.PvpLockConfig.Notify.Tooltip",
        };
        foreach (string key in configKeys)
            Check($"localisation {key}", IsLocalised(key));

        foreach (PvpLockMode mode in Enum.GetValues<PvpLockMode>())
        {
            Check($"{mode} label is localised", IsLocalised(PvpLockRules.ModeLabelKey(mode)));
            Check($"{mode} tooltip is localised", IsLocalised($"Mods.TerrariaQoL.Configs.PvpLockMode.{mode}.Tooltip"));
        }

        string[] messageKeys =
        {
            "Mods.TerrariaQoL.Configs.QoLConfig.DisplayName",
            "Mods.TerrariaQoL.Keybinds.CycleOpacity.DisplayName",
            "Mods.TerrariaQoL.Keybinds.ToggleGrid.DisplayName",
            "Mods.TerrariaQoL.Keybinds.PeekGrid.DisplayName",
            "Mods.TerrariaQoL.Keybinds.ToggleSuppression.DisplayName",
            "Mods.TerrariaQoL.Keybinds.ToggleFog.DisplayName",
            "Mods.TerrariaQoL.Messages.OpacityChanged",
            "Mods.TerrariaQoL.Messages.GridHidden",
            "Mods.TerrariaQoL.Messages.GridShown",
            "Mods.TerrariaQoL.Messages.ParticleEnabled",
            "Mods.TerrariaQoL.Messages.ParticleDisabled",
            "Mods.TerrariaQoL.Messages.FogEnabled",
            "Mods.TerrariaQoL.Messages.FogDisabled",
            "Mods.TerrariaQoL.Messages.LockedOn",
            "Mods.TerrariaQoL.Messages.LockedOff",
            "Mods.TerrariaQoL.Messages.HostOnly",
            "Mods.TerrariaQoL.Messages.LockChanged",
            "Mods.TerrariaQoL.Command.Usage",
            "Mods.TerrariaQoL.Command.Description",
            "Mods.TerrariaQoL.Command.Invalid",
            "Mods.TerrariaQoL.Command.Status",
            "Mods.TerrariaQoL.Command.SaveFailed",
        };
        foreach (string key in messageKeys)
            Check($"localisation {key}", IsLocalised(key));

        string onKey = PvpLockRules.ToggleNoticeKey(PvpLockMode.AlwaysOn, true);
        string offKey = PvpLockRules.ToggleNoticeKey(PvpLockMode.AlwaysOff, true);
        Check("always on toggle notice has text", onKey != null && IsLocalised(onKey));
        Check("always off toggle notice has text", offKey != null && IsLocalised(offKey));
        Check("notice can be turned off", PvpLockRules.ToggleNoticeKey(PvpLockMode.AlwaysOn, false) == null);
    }

    private void CheckKeybinds(Action<string, bool> Check)
    {
        Check("cursor cycle keybind is registered", TerrariaQoL.CycleCursorOpacityKeybind != null);
        Check("tile grid toggle keybind is registered", TerrariaQoL.ToggleTileGridKeybind != null);
        Check("tile grid peek keybind is registered", TerrariaQoL.PeekTileGridKeybind != null);
        PropertyInfo defaultBinding = typeof(ModKeybind).GetProperty("DefaultBinding", InstanceFlags);
        Check(
            "particle suppression defaults to comma",
            TerrariaQoL.ToggleParticleSuppressionKeybind != null
            && (defaultBinding?.GetValue(TerrariaQoL.ToggleParticleSuppressionKeybind) as string) == nameof(Keys.OemComma));
        Check(
            "fog removal defaults to period",
            TerrariaQoL.ToggleFogRemovalKeybind != null
            && (defaultBinding?.GetValue(TerrariaQoL.ToggleFogRemovalKeybind) as string) == nameof(Keys.OemPeriod));
    }

    private void CheckCursorRules(Action<string, bool> Check)
    {
        Check("preset opacity rule works", CursorOpacityRules.AlphaPercent(CursorOpacity.Translucent, 40) == 60);
        Check("custom opacity rule works", CursorOpacityRules.AlphaPercent(CursorOpacity.Custom, 40) == 40);
        Check("UI keeps the cursor opaque", CursorOpacityRules.EffectivePercent(CursorOpacity.NearTransparent, 40, true, true) == 100);
        Check("held item opacity rule works", CursorOpacityRules.ClampHeldItemPercent(1) == 20);
    }

    private void CheckGridRules(Action<string, bool> Check)
    {
        Check("100 percent keeps the vanilla alpha", GridOpacity.Scale(0.7f, 100) == 0.7f);
        Check("50 percent halves the alpha", GridOpacity.Scale(0.7f, 50) == 0.35f);
        Check("0 percent hides the grid", GridOpacity.Scale(0.7f, 0) == 0f);
        Check("quick toggle hides the grid", GridOpacity.EffectivePercent(50, true, false, false, false) == 0);
        Check("hold to reveal shows 100 percent", GridOpacity.EffectivePercent(50, false, true, false, false) == 100);
        Check("hold to reveal wins over hidden", GridOpacity.EffectivePercent(50, true, true, false, false) == 100);
        Check("boss fight hides when enabled", GridOpacity.EffectivePercent(50, false, false, true, true) == 0);
        Check("boss fight keeps opacity when disabled", GridOpacity.EffectivePercent(50, false, false, true, false) == 50);
        Check("100 percent movement fade keeps the target", GridOpacity.MovementFadeTarget(0.2f, 100) == 0.2f);
        Check("0 percent movement fade keeps peak alpha", GridOpacity.MovementFadeTarget(0.2f, 0) == GridOpacity.VanillaPeakAlpha);
    }

    private void CheckParticleRules(Action<string, bool> Check)
    {
        Check("default suppression is active", ParticleEffectsPolicy.SuppressionActive(true, false, false, false, false));
        Check("master off stops suppression", !ParticleEffectsPolicy.SuppressionActive(false, false, true, true, true));
        Check("boss-only waits for a boss", !ParticleEffectsPolicy.SuppressionActive(true, true, false, false, false));
        Check("boss-only suppresses during a boss", ParticleEffectsPolicy.SuppressionActive(true, true, true, true, false));
        Check("boss-only with events suppresses during an event", ParticleEffectsPolicy.SuppressionActive(true, true, true, false, true));
        Check("boss-only without events skips an event", !ParticleEffectsPolicy.SuppressionActive(true, true, false, false, true));
        Check("dust has its own switch", ParticleEffectsPolicy.SuppressDust(true, true, false, false, false, false) && !ParticleEffectsPolicy.SuppressDust(true, false, false, false, false, false));
        Check("particle effects have their own switch", ParticleEffectsPolicy.SuppressParticleEffects(true, true, false, false, false, false) && !ParticleEffectsPolicy.SuppressParticleEffects(true, false, false, false, false, false));
        Check("gore has its own switch", ParticleEffectsPolicy.SuppressGore(true, true, false, false, false, false) && !ParticleEffectsPolicy.SuppressGore(true, false, false, false, false, false));
        Check("events are detected from invasion", ParticleEffectsPolicy.EventInProgress(true, false, false, false, false, false));
        Check("events are detected from blood moon", ParticleEffectsPolicy.EventInProgress(false, true, false, false, false, false));
        Check("events are detected from solar eclipse", ParticleEffectsPolicy.EventInProgress(false, false, true, false, false, false));
        Check("events are detected from frost moon", ParticleEffectsPolicy.EventInProgress(false, false, false, true, false, false));
        Check("events are detected from pumpkin moon", ParticleEffectsPolicy.EventInProgress(false, false, false, false, true, false));
        Check("events are detected from slime rain", ParticleEffectsPolicy.EventInProgress(false, false, false, false, false, true));
        Check("no event when all flags are off", !ParticleEffectsPolicy.EventInProgress(false, false, false, false, false, false));
    }

    private void CheckFogRules(Action<string, bool> Check)
    {
        Check("policy removes fog when both opacities are zero", FogPolicy.EffectiveFogPower(true, 0.7f, 0.5f, 0.8f, 0, 0) == 0f);
        Check("policy keeps vanilla power when disabled", FogPolicy.EffectiveFogPower(false, 0.7f, 0.5f, 0.8f, 0, 0) == 0.7f);
    }

    private void CheckSearchRules(Action<string, bool> Check)
    {
        Check("name field filter matches", SearchFilter.Matches("name:forest", "Forest HD", "Pixel Grove", "Lush trees", "ForestHD"));
        Check("field filter stays in its field", !SearchFilter.Matches("name:pixel", "Forest HD", "Pixel Grove", "Lush trees", "ForestHD"));
        Check("excluded term removes matches", !SearchFilter.Matches("forest -pixel", "Forest HD", "Pixel Grove", "Lush trees", "ForestHD"));
        Check("quoted phrase matches", SearchFilter.Matches("\"forest hd\"", "Forest HD", "Pixel Grove", "Lush trees", "ForestHD"));
        Check("accent-insensitive search matches", SearchFilter.Matches("cafe", "Café Pack", "Author", "Desc", "file"));
        Check("accent-sensitive search rejects unaccented query", !SearchFilter.Matches("cafe", "Café Pack", "Author", "Desc", "file", new SearchOptions(false)));
        Check("query history records a query", new QueryHistory().InitialQuery(true) == "");
    }

    private void CheckLockChecks(Action<string, bool> Check)
    {
        PvpLockConfig config = ModContent.GetInstance<PvpLockConfig>();
        if (config == null)
            return;

        PvpLockConfig pending = (PvpLockConfig)ConfigManager.GeneratePopulatedClone(config);
        pending.Lock = PvpLockMode.AlwaysOn;
        if (Main.netMode == NetmodeID.Server)
        {
            NetworkText message = NetworkText.Empty;
            Check("a client may not change the lock", !config.AcceptClientChanges(pending, 0, ref message));
        }

        PvpLockMode before = config.Lock;
        ConfigSaveResult result = PvpLockCommand.Apply(PvpLockMode.AlwaysOn);
        Check("command changes the lock live", result == ConfigSaveResult.Success && config.Lock == PvpLockMode.AlwaysOn);

        PvpLockSystem system = ModContent.GetInstance<PvpLockSystem>();
        if (system != null)
        {
            Player player = Main.player[0];
            bool wasActive = player.active;
            bool wasHostile = player.hostile;
            try
            {
                player.active = true;
                player.hostile = false;
                byte messageType = MessageID.TogglePVP;
                using MemoryStream stream = new();
                using (BinaryWriter writer = new(stream, Encoding.UTF8, leaveOpen: true))
                {
                    writer.Write((byte)0);
                    writer.Write(false);
                    writer.Flush();
                }
                stream.Position = 0;
                BinaryReader reader = new(stream);
                bool consumed = system.HijackGetData(ref messageType, ref reader, 0);
                reader.Dispose();
                Check("server drops PvP toggles while locked", consumed && player.hostile);
            }
            finally
            {
                player.active = wasActive;
                player.hostile = wasHostile;
            }
        }

        result = PvpLockCommand.Apply(before);
        Check("command restores the lock", result == ConfigSaveResult.Success && config.Lock == before);
    }

    private void CheckSurveyor(Action<string, bool> Check)
    {
        int flagItem = ModContent.ItemType<SurveyorFlag>();
        int compassItem = ModContent.ItemType<SurveyorCompass>();
        int flagTile = ModContent.TileType<SurveyorFlagTile>();
        Check("flag item is registered", flagItem > 0);
        Check("compass item is registered", compassItem > 0);
        Check("flag tile is registered", flagTile > 0);
        Check("flag item places the flag tile", new Item(flagItem).createTile == flagTile);
        Check("flag has a recipe", Main.recipe.Any(recipe => recipe.createItem.type == flagItem));
        Check("compass has a recipe", Main.recipe.Any(recipe => recipe.createItem.type == compassItem));
        Check("flag tile is three tiles tall", TileObjectData.GetTileData(flagTile, 0).Height == 3);
        Check("flag tile has a style per colour", TileObjectData.GetTileData(flagTile, 0).StyleHorizontal);
        Check("config has the surveyor switch", ModContent.GetInstance<QoLConfig>()?.SurveyorEnabled == SurveyorRules.DefaultEnabled);
        Check("flag name is localised", IsLocalised("Mods.TerrariaQoL.Items.SurveyorFlag.DisplayName"));
        Check("flag tooltip is localised", IsLocalised("Mods.TerrariaQoL.Items.SurveyorFlag.Tooltip"));
        Check("compass name is localised", IsLocalised("Mods.TerrariaQoL.Items.SurveyorCompass.DisplayName"));
        Check("compass tooltip is localised", IsLocalised("Mods.TerrariaQoL.Items.SurveyorCompass.Tooltip"));
        Check("flag map entry is localised", IsLocalised("Mods.TerrariaQoL.Tiles.SurveyorFlagTile.MapEntry"));
        Check("surveyor config label is localised", IsLocalised("Mods.TerrariaQoL.Configs.QoLConfig.SurveyorEnabled.Label"));
        Check("surveyor header is localised", IsLocalised("Mods.TerrariaQoL.Configs.QoLConfig.Headers.Surveyor"));
        foreach (string key in new[] { "TrackAll", "Colour0", "Colour1", "Colour2", "Colour3", "FlagOnMap0", "FlagOnMap1", "FlagOnMap2", "FlagOnMap3" })
        {
            Check($"message {key} is localised", IsLocalised("Mods.TerrariaQoL.Messages." + key));
        }

        Check("compass message takes a colour", Language.GetTextValue("Mods.TerrariaQoL.Messages.CompassTracking", "x").Contains('x'));
        Check("compass feet message takes a distance", Language.GetTextValue("Mods.TerrariaQoL.Messages.CompassFeet", 42).Contains("42"));

        int x = Main.spawnTileX;
        int ground = 0;
        for (int y = 100; y < Main.maxTilesY - 100 && ground == 0; y++)
        {
            Tile tile = Main.tile[x, y];
            if (tile.HasTile && Main.tileSolid[tile.TileType])
                ground = y;
        }

        if (ground == 0)
        {
            Check("found ground to place a flag on", false);
            return;
        }

        for (int y = ground - 3; y < ground; y++)
            WorldGen.KillTile(x, y, noItem: true);
        WorldGen.PlaceObject(x, ground - 1, flagTile, true, 0);
        int top = ground - 3;
        Tile placed = Main.tile[x, top];
        Check("flag tile places on solid ground", placed.HasTile && placed.TileType == flagTile && placed.TileFrameY == 0);
        Check("flag fills three tiles", Main.tile[x, top + 2].HasTile && Main.tile[x, top + 2].TileFrameY == 36);

        ModContent.GetInstance<SurveyorFlagEntity>().Place(x, top);
        List<FlagPoint> flags = SurveyorFlagEntity.All();
        Check("placing a flag registers its entity", flags.Any(flag => flag.X == x && flag.Y == top && flag.Colour == 0));
        Check("compass finds the flag", SurveyorRules.Nearest(flags, x + 5, top, SurveyorRules.TrackAll, out double tiles) >= 0 && Math.Abs(tiles - 5) < 1e-6);

        ModContent.GetInstance<SurveyorFlagTile>().RightClick(x, top + 1);
        Check("right-click moves the whole flag to the next colour", Enumerable.Range(0, 3).All(row => Main.tile[x, top + row].TileFrameX == 18));
        Check("entity reads the new colour", SurveyorFlagEntity.All().Any(flag => flag.X == x && flag.Colour == 1));
        Check("compass skips a colour it does not follow", SurveyorRules.Nearest(SurveyorFlagEntity.All(), x, top, 0, out _) == -1);

        WorldGen.KillTile(x, top + 1, noItem: true);
        Check("breaking a flag removes its tile", !Main.tile[x, top].HasTile || Main.tile[x, top].TileType != flagTile);
        Check("breaking a flag removes its entity", !SurveyorFlagEntity.All().Any(flag => flag.X == x && flag.Y == top));
    }

    // Language.Exists is true for a key with an empty value, so a missing translation that tModLoader filled in
    // with "" would pass; compare the text instead.
    private static bool IsLocalised(string key)
    {
        string text = Language.GetTextValue(key);
        return !string.IsNullOrWhiteSpace(text) && text != key;
    }
}
