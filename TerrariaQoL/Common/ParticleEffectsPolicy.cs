namespace TerrariaQoL.Common;

/// <summary>
/// Pure decision logic for suppressing visual effects, free of Terraria types so
/// the tests project can compile and run it without tModLoader installed.
/// </summary>
public static class ParticleEffectsPolicy
{
    public const bool DefaultEnabled = false;
    public const bool DefaultDisableDust = true;
    public const bool DefaultDisableParticles = true;
    public const bool DefaultDisableGore = true;
    public const bool DefaultOnlyDuringBossFights = false;
    public const bool DefaultIncludeEvents = false;

    /// <summary>
    /// Returns whether effect suppression is active this frame. It requires the master switch
    /// and, when boss-only mode is on, an active boss or an active event when events are included.
    /// </summary>
    public static bool SuppressionActive(bool enabled, bool onlyDuringBossFights, bool includeEvents, bool bossActive, bool eventActive)
    {
        if (!enabled)
        {
            return false;
        }

        if (!onlyDuringBossFights)
        {
            return true;
        }

        return bossActive || (includeEvents && eventActive);
    }

    /// <summary>
    /// Returns whether dust should be suppressed this frame. Dust follows the master switch,
    /// the boss-only rule and its own category switch.
    /// </summary>
    public static bool SuppressDust(bool enabled, bool disableDust, bool onlyDuringBossFights, bool includeEvents, bool bossActive, bool eventActive)
    {
        return disableDust && SuppressionActive(enabled, onlyDuringBossFights, includeEvents, bossActive, eventActive);
    }

    /// <summary>Returns whether Particle Orchestrator effects should be suppressed this frame.</summary>
    public static bool SuppressParticleEffects(bool enabled, bool disableParticles, bool onlyDuringBossFights, bool includeEvents, bool bossActive, bool eventActive)
    {
        return disableParticles && SuppressionActive(enabled, onlyDuringBossFights, includeEvents, bossActive, eventActive);
    }

    /// <summary>
    /// Returns whether gore chunks should be suppressed this frame. Gore has its own
    /// category switch so it can be kept while dust and particles are hidden.
    /// </summary>
    public static bool SuppressGore(bool enabled, bool disableGore, bool onlyDuringBossFights, bool includeEvents, bool bossActive, bool eventActive)
    {
        return disableGore && SuppressionActive(enabled, onlyDuringBossFights, includeEvents, bossActive, eventActive);
    }

    /// <summary>
    /// Returns whether an event covered by the "also during events" option is active:
    /// invasions, Blood Moon, Solar Eclipse, Frost Moon, Pumpkin Moon and Slime Rain.
    /// </summary>
    public static bool EventInProgress(bool invasion, bool bloodMoon, bool solarEclipse, bool frostMoon, bool pumpkinMoon, bool slimeRain)
    {
        return invasion || bloodMoon || solarEclipse || frostMoon || pumpkinMoon || slimeRain;
    }
}
