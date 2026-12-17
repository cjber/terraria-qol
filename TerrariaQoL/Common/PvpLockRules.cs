namespace TerrariaQoL.Common;

/// <summary>How the server treats each player's PvP toggle.</summary>
public enum PvpLockMode
{
    Unlocked,
    AlwaysOn,
    AlwaysOff,
}

/// <summary>What a PvP command asks the server to do.</summary>
public enum PvpCommandKind
{
    Status,
    Help,
    Set,
    Invalid,
}

public readonly record struct PvpCommand(PvpCommandKind Kind, PvpLockMode Mode);

/// <summary>Terraria-free rules for the PvP lock, so they can be tested without tModLoader.</summary>
public static class PvpLockRules
{
    /// <summary>The PvP state the lock requires, or null when players choose for themselves.</summary>
    public static bool? Required(PvpLockMode mode) => mode switch
    {
        PvpLockMode.AlwaysOn => true,
        PvpLockMode.AlwaysOff => false,
        _ => null,
    };

    /// <summary>True when players may not change their own PvP state.</summary>
    public static bool IsLocked(PvpLockMode mode) => Required(mode) is not null;

    /// <summary>The PvP state a player should have after the lock is applied.</summary>
    public static bool Resolve(PvpLockMode mode, bool hostile) => Required(mode) ?? hostile;

    /// <summary>True when the player's current state breaks the lock and must be reset.</summary>
    public static bool NeedsCorrection(PvpLockMode mode, bool hostile) => Resolve(mode, hostile) != hostile;

    /// <summary>The chat message key for a locked player, or null when notices are off or nothing is locked.</summary>
    public static string ToggleNoticeKey(PvpLockMode mode, bool notify)
    {
        if (!notify)
            return null;
        return mode switch
        {
            PvpLockMode.AlwaysOn => "Mods.TerrariaQoL.Messages.LockedOn",
            PvpLockMode.AlwaysOff => "Mods.TerrariaQoL.Messages.LockedOff",
            _ => null,
        };
    }

    /// <summary>The localisation key for a mode's display label.</summary>
    public static string ModeLabelKey(PvpLockMode mode) => mode switch
    {
        PvpLockMode.AlwaysOn => "Mods.TerrariaQoL.Configs.PvpLockMode.AlwaysOn.Label",
        PvpLockMode.AlwaysOff => "Mods.TerrariaQoL.Configs.PvpLockMode.AlwaysOff.Label",
        _ => "Mods.TerrariaQoL.Configs.PvpLockMode.Unlocked.Label",
    };

    /// <summary>Only the server console or the host may change the lock.</summary>
    public static bool CanChangeLock(bool isConsole, bool isHost) => isConsole || isHost;

    /// <summary>Parses the arguments of the /pvp command.</summary>
    public static PvpCommand ParseCommand(string[] args)
    {
        if (args.Length == 0)
            return new PvpCommand(PvpCommandKind.Status, PvpLockMode.Unlocked);
        if (args.Length > 1)
            return new PvpCommand(PvpCommandKind.Invalid, PvpLockMode.Unlocked);

        return args[0].ToLowerInvariant() switch
        {
            "on" or "alwayson" or "always-on" => new PvpCommand(PvpCommandKind.Set, PvpLockMode.AlwaysOn),
            "off" or "alwaysoff" or "always-off" => new PvpCommand(PvpCommandKind.Set, PvpLockMode.AlwaysOff),
            "unlocked" => new PvpCommand(PvpCommandKind.Set, PvpLockMode.Unlocked),
            "status" => new PvpCommand(PvpCommandKind.Status, PvpLockMode.Unlocked),
            "help" => new PvpCommand(PvpCommandKind.Help, PvpLockMode.Unlocked),
            _ => new PvpCommand(PvpCommandKind.Invalid, PvpLockMode.Unlocked),
        };
    }
}
