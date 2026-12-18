using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace TerrariaQoL.Common;

/// <summary>
/// Fades the mouse cursor draws in Main.DrawCursor, Main.DrawThickCursor and the
/// cursor override branch of Main.DrawInterface_36_Cursor, and draws the selected hotbar item icon
/// next to the cursor in its own interface layer. tModLoader has no hook for the colours of the
/// vanilla cursor draws, so the three methods that build the cursor colours are IL-patched.
/// </summary>
public class CursorOpacitySystem : ModSystem
{
    public override void Load()
    {
        IL_Main.DrawCursor += ScaleCursorColors;
        IL_Main.DrawThickCursor += ScaleThickCursorColor;
        IL_Main.DrawInterface_36_Cursor += ScaleOverrideCursorColors;
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int cursorIndex = layers.FindIndex(layer => layer.Name == "Vanilla: Cursor");
        if (cursorIndex < 0)
            return;
        layers.Insert(cursorIndex + 1, new LegacyGameInterfaceLayer(
            "Terraria Quality of Life: Held Item",
            DrawHeldItemIcon,
            InterfaceScaleType.UI));
    }

    public static Color ApplyOpacity(Color color)
    {
        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        if (config == null || !config.CursorEnabled)
            return color;
        int percent = CursorOpacityRules.EffectivePercent(
            config.CursorOpacityMode,
            config.CursorCustomOpacityPercent,
            config.CursorKeepOpaqueInUi,
            IsUiOpen(Main.LocalPlayer != null && Main.LocalPlayer.mouseInterface));
        return Fade(color, percent);
    }

    // The cursor is drawn with premultiplied alpha, so every channel fades together: alpha alone would brighten it.
    private static Color Fade(Color color, int percent) => color * (percent / 100f);

    private static bool IsUiOpen(bool mouseInterface)
        => CursorOpacityRules.IsUiOpen(
            Main.gameMenu,
            Main.ingameOptionsWindow,
            Main.mapFullscreen,
            Main.playerInventory,
            mouseInterface,
            Main.drawingPlayerChat);

    private static void ScaleCursorColors(ILContext il)
    {
        var cursor = new ILCursor(il);
        int patched = 0;
        while (cursor.TryGotoNext(MoveType.After, instruction => instruction.OpCode == OpCodes.Stloc_0))
        {
            EmitApplyOpacityAfterLocal(cursor, OpCodes.Ldloc_0, OpCodes.Stloc_0);
            patched++;
        }
        if (patched == 0)
            throw new Exception("TerrariaQoL: no color stores found in Main.DrawCursor");
    }

    private static void ScaleThickCursorColor(ILContext il)
    {
        var cursor = new ILCursor(il);
        if (!cursor.TryGotoNext(MoveType.After,
                instruction => instruction.MatchLdsfld<Main>(nameof(Main.MouseBorderColor)),
                instruction => instruction.OpCode == OpCodes.Stloc_2))
            throw new Exception("TerrariaQoL: MouseBorderColor store not found in Main.DrawThickCursor");
        EmitApplyOpacityAfterLocal(cursor, OpCodes.Ldloc_2, OpCodes.Stloc_2);
    }

    private static void ScaleOverrideCursorColors(ILContext il)
    {
        var cursor = new ILCursor(il);
        if (!cursor.TryGotoNext(MoveType.After, instruction => instruction.MatchCall(typeof(Color), ".ctor")))
            throw new Exception("TerrariaQoL: cursor shadow color not found in Main.DrawInterface_36_Cursor");
        EmitApplyOpacityAfterLocal(cursor, OpCodes.Ldloc_0, OpCodes.Stloc_0);
        int patched = 0;
        while (cursor.TryGotoNext(MoveType.After, instruction => instruction.OpCode == OpCodes.Stloc_1))
        {
            EmitApplyOpacityAfterLocal(cursor, OpCodes.Ldloc_1, OpCodes.Stloc_1);
            patched++;
        }
        if (patched == 0)
            throw new Exception("TerrariaQoL: cursor override colors not found in Main.DrawInterface_36_Cursor");
    }

    private static void EmitApplyOpacityAfterLocal(ILCursor cursor, OpCode load, OpCode store)
    {
        cursor.Emit(load);
        cursor.EmitDelegate<Func<Color, Color>>(ApplyOpacity);
        cursor.Emit(store);
    }

    private static bool DrawHeldItemIcon()
    {
        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        if (config == null)
            return true;
        Player player = Main.LocalPlayer;
        Item item = player.inventory[player.selectedItem];
        bool inWorld = !Main.gameMenu;
        if (!CursorOpacityRules.ShouldShowHeldItem(
                config.CursorEnabled,
                config.CursorShowHeldItem,
                inWorld,
                IsUiOpen(player.mouseInterface),
                player.dead,
                item != null && !item.IsAir))
            return true;

        float scale = CursorOpacityRules.ClampHeldItemScale(config.CursorHeldItemScale);
        Vector2 center = Main.MouseScreen
            + new Vector2(CursorOpacityRules.HeldItemOffset)
            + Item.GetDrawHitbox(item.type, null).Size() * scale * 0.5f;
        Terraria.UI.ItemSlot.DrawItemIcon(
            item,
            31,
            Main.spriteBatch,
            center,
            scale,
            9999f,
            Fade(Color.White, CursorOpacityRules.ClampHeldItemPercent(config.CursorHeldItemOpacityPercent)));
        return true;
    }
}
