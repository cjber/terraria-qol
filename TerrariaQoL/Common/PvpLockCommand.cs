using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace TerrariaQoL.Common;

/// <summary>Chat/console command: /pvp [on|off|unlocked|status], usable by the host or server console.</summary>
public class PvpLockCommand : ModCommand
{
    public override string Command => "pvp";
    public override CommandType Type => CommandType.World | CommandType.Console;
    public override string Usage => L("Command.Usage");
    public override string Description => L("Command.Description");

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        PvpCommand request = PvpLockRules.ParseCommand(args);
        switch (request.Kind)
        {
            case PvpCommandKind.Help:
                caller.Reply(Usage, Accent);
                return;
            case PvpCommandKind.Invalid:
                caller.Reply(L("Command.Invalid"), Color.OrangeRed);
                return;
            case PvpCommandKind.Status:
                caller.Reply(L("Command.Status", ModeLabel(ModContent.GetInstance<PvpLockConfig>().Lock)), Accent);
                return;
            case PvpCommandKind.Set:
                bool isConsole = caller.Player == null;
                bool isHost = !isConsole && NetMessage.DoesPlayerSlotCountAsAHost(caller.Player.whoAmI);
                if (!PvpLockRules.CanChangeLock(isConsole, isHost))
                {
                    caller.Reply(L("Messages.HostOnly"), Color.OrangeRed);
                    return;
                }

                ConfigSaveResult result = Apply(request.Mode);
                if (result != ConfigSaveResult.Success)
                {
                    caller.Reply(L("Command.SaveFailed"), Color.OrangeRed);
                    return;
                }

                NetworkText changed = NetworkText.FromKey("Mods.TerrariaQoL.Messages.LockChanged", ModeLabel(request.Mode));
                caller.Reply(changed.ToString(), Accent);
                if (Main.netMode == NetmodeID.Server && caller.Player != null)
                    ChatHelper.BroadcastChatMessage(changed, Accent, caller.Player.whoAmI);
                return;
        }
    }

    /// <summary>Changes the lock in the live config and saves it, without the generic config-change broadcast.</summary>
    public static ConfigSaveResult Apply(PvpLockMode mode)
    {
        PvpLockConfig config = ModContent.GetInstance<PvpLockConfig>();
        return ConfigChange.Apply(config, pending => pending.Lock = mode);
    }

    private static readonly Color Accent = new(255, 222, 150);

    private static string L(string key, params object[] args)
        => Language.GetTextValue("Mods.TerrariaQoL." + key, args);

    private static string ModeLabel(PvpLockMode mode)
        => Language.GetTextValue(PvpLockRules.ModeLabelKey(mode));
}
