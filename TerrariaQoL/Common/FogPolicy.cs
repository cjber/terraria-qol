using System;

namespace TerrariaQoL.Common;

/// <summary>
/// Pure decision logic for the fog hook, kept free of Terraria types so the tests
/// project can compile and run it without tModLoader installed.
/// </summary>
public static class FogPolicy
{
    /// <summary>
    /// Vanilla scales graveyard fog intensity by this factor before taking the
    /// larger of the rain mist and graveyard fog contributions.
    /// </summary>
    public const float GraveyardFogScale = 0.92f;

    public const int MinOpacityPercent = 0;
    public const int MaxOpacityPercent = 100;
    public const bool DefaultEnabled = true;
    public const int DefaultOpacityPercent = 0;

    /// <summary>
    /// Returns the fog power Terraria should use for the surface background this frame.
    /// When fog removal is on, the rain mist and graveyard fog contributions are scaled
    /// by their opacity percentages (0 removes a layer, 100 keeps it at vanilla strength)
    /// and combined the same way vanilla combines them. When both layers are at 100%, or
    /// when fog removal is off, the original power passes through unchanged so other
    /// changes to the fog power are preserved.
    /// </summary>
    public static float EffectiveFogPower(
        bool enabled,
        float vanillaFogPower,
        float rainMistPower,
        float graveyardVisualIntensity,
        int rainMistOpacityPercent,
        int graveyardFogOpacityPercent)
    {
        if (!enabled)
        {
            return vanillaFogPower;
        }

        int rainPercent = ClampPercent(rainMistOpacityPercent);
        int graveyardPercent = ClampPercent(graveyardFogOpacityPercent);
        if (rainPercent == MaxOpacityPercent && graveyardPercent == MaxOpacityPercent)
        {
            return vanillaFogPower;
        }

        float rainMist = Math.Max(0f, rainMistPower) * (rainPercent / 100f);
        float graveyardFog = Math.Max(0f, graveyardVisualIntensity) * GraveyardFogScale * (graveyardPercent / 100f);
        return Math.Max(rainMist, graveyardFog);
    }

    /// <summary>Mirrors the vanilla draw guard: the fog texture is only drawn when power is above zero.</summary>
    public static bool DrawsFogOverlay(float fogPower)
    {
        return fogPower > 0f;
    }

    public static int ClampPercent(int percent)
    {
        return Math.Clamp(percent, MinOpacityPercent, MaxOpacityPercent);
    }
}
