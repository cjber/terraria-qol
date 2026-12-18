namespace TerrariaQoL.Common;

/// <summary>Terraria-free opacity math for the tile grid, so it can be tested without tModLoader.</summary>
public static class GridOpacity
{
    public const int MinPercent = 0;
    public const int VanillaPercent = 100;
    /// <summary>Above 100 the grid is drawn brighter than vanilla, which is faint on sky and bright walls.</summary>
    public const int MaxPercent = 300;
    public const int DefaultPercent = 50;
    public const int DefaultMovementFadePercent = 100;
    public const bool DefaultHideDuringBosses = false;
    public const bool DefaultEnabled = true;
    public const float VanillaPeakAlpha = 0.7f;

    public static int ClampPercent(int percent)
        => percent < MinPercent ? MinPercent : percent > MaxPercent ? MaxPercent : percent;

    public static int ClampFadePercent(int percent)
        => percent < MinPercent ? MinPercent : percent > VanillaPercent ? VanillaPercent : percent;

    /// <summary>Scales the vanilla grid alpha by a percentage; 100 keeps the vanilla look, 0 hides the grid and more than 100 brightens it.</summary>
    public static float Scale(float vanillaAlpha, int percent)
    {
        int clamped = ClampPercent(percent);
        return vanillaAlpha * clamped / 100f;
    }

    /// <summary>
    /// Picks the grid opacity from the config, the quick toggle, the hold-to-reveal key and whether
    /// a boss is alive. Hold-to-reveal wins over hidden, and both win over hiding during a boss.
    /// </summary>
    public static int EffectivePercent(int configured, bool hidden, bool peek, bool bossAlive, bool hideDuringBosses)
    {
        if (peek)
            return ClampPercent(configured) < VanillaPercent ? VanillaPercent : ClampPercent(configured);
        if (hidden)
            return MinPercent;
        if (hideDuringBosses && bossAlive)
            return MinPercent;
        return ClampPercent(configured);
    }

    /// <summary>Picks the grid opacity, or vanilla 100 when the feature is switched off.</summary>
    public static int EffectivePercent(bool enabled, int configured, bool hidden, bool peek, bool bossAlive, bool hideDuringBosses)
        => enabled ? EffectivePercent(configured, hidden, peek, bossAlive, hideDuringBosses) : VanillaPercent;

    /// <summary>
    /// Raises the movement-faded target alpha toward the vanilla peak. At 100 the fade is unchanged;
    /// at 0 the grid keeps its chosen strength while moving.
    /// </summary>
    public static float MovementFadeTarget(float vanillaTarget, int fadePercent)
    {
        int clamped = ClampFadePercent(fadePercent);
        return vanillaTarget + (VanillaPeakAlpha - vanillaTarget) * (1f - clamped / 100f);
    }

    /// <summary>Applies the movement fade setting only when the feature is switched on.</summary>
    public static float MovementFadeTarget(float vanillaTarget, bool enabled, int fadePercent)
        => enabled ? MovementFadeTarget(vanillaTarget, fadePercent) : vanillaTarget;
}
