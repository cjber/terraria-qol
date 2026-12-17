using System;

namespace TerrariaQoL.Common;

public enum CursorOpacity
{
    Opaque,
    Translucent,
    NearTransparent,
    Custom,
}

/// <summary>Terraria-free cursor and held-item rules, so they can be tested without tModLoader.</summary>
public static class CursorOpacityRules
{
    public const int OpaquePercent = 100;
    public const int TranslucentPercent = 60;
    public const int NearTransparentPercent = 25;

    public const int MinCustomPercent = 5;
    public const int MaxCustomPercent = 100;
    public const int DefaultCustomPercent = 40;

    public const bool DefaultEnabled = true;
    public const CursorOpacity DefaultOpacity = CursorOpacity.Translucent;
    public const bool DefaultShowHeldItem = true;
    public const bool DefaultKeepOpaqueInUi = true;

    public const float DefaultHeldItemScale = 1f;
    public const float MinHeldItemScale = 0.5f;
    public const float MaxHeldItemScale = 1.5f;
    public const int DefaultHeldItemOpacityPercent = 100;
    public const int MinHeldItemOpacityPercent = 20;
    public const int MaxHeldItemOpacityPercent = 100;
    public const float HeldItemOffset = 18f;

    public static int ClampCustomPercent(int percent)
        => Math.Clamp(percent, MinCustomPercent, MaxCustomPercent);

    public static int AlphaPercent(CursorOpacity opacity, int customPercent = DefaultCustomPercent) => opacity switch
    {
        CursorOpacity.Opaque => OpaquePercent,
        CursorOpacity.Translucent => TranslucentPercent,
        CursorOpacity.NearTransparent => NearTransparentPercent,
        CursorOpacity.Custom => ClampCustomPercent(customPercent),
        _ => OpaquePercent,
    };

    /// <summary>Scales a color channel alpha byte by a percentage, rounding to nearest.</summary>
    public static byte ScaleAlphaPercent(byte alpha, int percent)
    {
        int clamped = Math.Clamp(percent, 0, OpaquePercent);
        if (clamped >= OpaquePercent)
            return alpha;
        return (byte)((alpha * clamped + 50) / 100);
    }

    public static byte ScaleAlpha(byte alpha, CursorOpacity opacity, int customPercent = DefaultCustomPercent)
        => ScaleAlphaPercent(alpha, AlphaPercent(opacity, customPercent));

    public static int EffectivePercent(CursorOpacity opacity, int customPercent, bool keepOpaqueInUi, bool uiOpen)
        => keepOpaqueInUi && uiOpen ? OpaquePercent : AlphaPercent(opacity, customPercent);

    public static byte ScaleCursorAlpha(byte alpha, CursorOpacity opacity, int customPercent, bool keepOpaqueInUi, bool uiOpen)
        => ScaleAlphaPercent(alpha, EffectivePercent(opacity, customPercent, keepOpaqueInUi, uiOpen));

    /// <summary>Scales the cursor alpha only when the cursor feature is enabled; otherwise leaves it vanilla.</summary>
    public static byte ScaleCursorAlpha(bool enabled, byte alpha, CursorOpacity opacity, int customPercent, bool keepOpaqueInUi, bool uiOpen)
        => enabled ? ScaleCursorAlpha(alpha, opacity, customPercent, keepOpaqueInUi, uiOpen) : alpha;

    public static bool IsUiOpen(
        bool gameMenu,
        bool ingameOptionsWindow,
        bool mapFullscreen,
        bool playerInventory,
        bool mouseInterface,
        bool drawingPlayerChat)
        => gameMenu || ingameOptionsWindow || mapFullscreen || playerInventory || mouseInterface || drawingPlayerChat;

    public static bool ShouldShowHeldItem(bool showHeldItem, bool inWorld, bool uiOpen, bool playerDead, bool hasItem)
        => showHeldItem && inWorld && !uiOpen && !playerDead && hasItem;

    public static bool ShouldShowHeldItem(bool enabled, bool showHeldItem, bool inWorld, bool uiOpen, bool playerDead, bool hasItem)
        => enabled && ShouldShowHeldItem(showHeldItem, inWorld, uiOpen, playerDead, hasItem);

    public static float ClampHeldItemScale(float scale)
        => Math.Clamp(scale, MinHeldItemScale, MaxHeldItemScale);

    public static byte HeldItemAlpha(int opacityPercent)
        => ScaleAlphaPercent(
            byte.MaxValue,
            Math.Clamp(opacityPercent, MinHeldItemOpacityPercent, MaxHeldItemOpacityPercent));

    public static CursorOpacity NextOpacity(CursorOpacity opacity) => opacity switch
    {
        CursorOpacity.Opaque => CursorOpacity.Translucent,
        CursorOpacity.Translucent => CursorOpacity.NearTransparent,
        CursorOpacity.NearTransparent => CursorOpacity.Custom,
        CursorOpacity.Custom => CursorOpacity.Opaque,
        _ => DefaultOpacity,
    };
}
