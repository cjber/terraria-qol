using System;
using Microsoft.Xna.Framework;
using MonoMod.Cil;
using Terraria;
using Terraria.ModLoader;

namespace TerrariaQoL.Common;

/// <summary>
/// Vanilla draws the tile grid in Main.DrawInterface_6_TileGridOption from MouseBuildingGridAlpha,
/// which fades with player movement and hides while the player is dead or the cursor is busy.
/// tModLoader has no hook for that draw, so the IL edits raise the movement-faded target when the
/// fade slider asks for it and scale the draw alpha read. The fade itself keeps working.
/// </summary>
public class GridOpacitySystem : ModSystem
{
    public static GridOpacitySystem Instance { get; private set; }

    public bool GridHidden { get; set; }

    public override void Load()
    {
        Instance = this;
        IL_Main.DrawInterface_6_TileGridOption += PatchTileGrid;
    }

    public override void Unload()
    {
        IL_Main.DrawInterface_6_TileGridOption -= PatchTileGrid;
        Instance = null;
    }

    public override void OnWorldUnload()
    {
        GridHidden = false;
    }

    private static void PatchTileGrid(ILContext il)
    {
        var c = new ILCursor(il);
        // Vanilla computes the movement-faded target with MathHelper.Lerp(0f, 0.7f, speedFactor).
        if (!c.TryGotoNext(MoveType.Before, i => i.MatchLdcR4(GridOpacity.VanillaPeakAlpha)))
            throw new Exception("TerrariaQoL: the tile grid fade target was not found in Main.DrawInterface_6_TileGridOption");
        if (!c.TryGotoNext(MoveType.After, i => i.MatchCall(typeof(MathHelper), nameof(MathHelper.Lerp))))
            throw new Exception("TerrariaQoL: the tile grid fade Lerp was not found in Main.DrawInterface_6_TileGridOption");
        c.EmitDelegate(static (float target) =>
        {
            QoLConfig config = ModContent.GetInstance<QoLConfig>();
            return GridOpacity.MovementFadeTarget(target, config?.TileGridEnabled ?? true, config?.TileGridMovementFadePercent ?? GridOpacity.DefaultMovementFadePercent);
        });

        // The draw alpha is the MouseBuildingGridAlpha read stored straight into a local.
        if (!c.TryGotoNext(MoveType.After,
                i => i.MatchLdsfld<Main>(nameof(Main.MouseBuildingGridAlpha)),
                i => i.MatchStloc(out _)))
            throw new Exception("TerrariaQoL: the tile grid alpha read was not found in Main.DrawInterface_6_TileGridOption");
        c.Index--;
        c.EmitDelegate(static (float alpha) => GridOpacity.Scale(alpha, CurrentPercent()));
    }

    private static int CurrentPercent()
    {
        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        if (config == null)
            return GridOpacity.VanillaPercent;
        bool peek = TerrariaQoL.PeekTileGridKeybind?.Current == true;
        bool hidden = Instance?.GridHidden == true;
        bool bossAlive = false;
        if (config.TileGridEnabled && config.TileGridHideDuringBosses && !hidden && !peek)
            bossAlive = AnyBossAlive();
        return GridOpacity.EffectivePercent(
            config.TileGridEnabled,
            config.TileGridOpacityPercent,
            hidden,
            peek,
            bossAlive,
            config.TileGridHideDuringBosses);
    }

    private static bool AnyBossAlive()
    {
        for (int i = 0; i < Main.maxNPCs; i++)
        {
            if (Main.npc[i].active && Main.npc[i].boss)
                return true;
        }
        return false;
    }
}
