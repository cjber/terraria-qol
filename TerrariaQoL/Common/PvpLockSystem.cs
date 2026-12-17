using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TerrariaQoL.Common;

/// <summary>Drops PvP toggle packets on the server while the lock is on, so vanilla never applies or announces them.</summary>
public class PvpLockSystem : ModSystem
{
    private static readonly Color NoticeColor = new(255, 120, 120);
    private PvpLockMode lastMode = PvpLockMode.Unlocked;

    public override void OnWorldLoad()
    {
        lastMode = ModContent.GetInstance<PvpLockConfig>().Lock;
    }

    public override void PostUpdateEverything()
    {
        PvpLockConfig config = ModContent.GetInstance<PvpLockConfig>();
        PvpLockMode mode = config.Lock;
        if (mode == lastMode)
            return;
        lastMode = mode;
        if (Main.netMode != NetmodeID.Server)
            return;

        // Apply a live lock change to everyone at once instead of waiting for each player's next update.
        foreach (Player player in Main.player)
        {
            if (!player.active || !PvpLockRules.NeedsCorrection(mode, player.hostile))
                continue;
            player.hostile = PvpLockRules.Resolve(mode, player.hostile);
            NetMessage.SendData(MessageID.TogglePVP, -1, -1, null, player.whoAmI);
        }
    }

    public override bool HijackGetData(ref byte messageType, ref BinaryReader reader, int playerNumber)
    {
        if (Main.netMode != NetmodeID.Server || messageType != MessageID.TogglePVP)
            return false;

        PvpLockConfig config = ModContent.GetInstance<PvpLockConfig>();
        PvpLockMode mode = config.Lock;
        if (!PvpLockRules.IsLocked(mode))
            return false;

        // Consume the vanilla payload (player index, requested state) and answer with the locked state.
        reader.ReadByte();
        reader.ReadBoolean();
        if (playerNumber < 0 || playerNumber >= Main.maxPlayers)
            return true;

        Player player = Main.player[playerNumber];
        if (!player.active)
            return true;

        player.hostile = PvpLockRules.Resolve(mode, player.hostile);
        NetMessage.SendData(MessageID.TogglePVP, -1, -1, null, playerNumber);
        string key = PvpLockRules.ToggleNoticeKey(mode, config.Notify);
        if (key != null)
            ChatHelper.SendChatMessageToClient(NetworkText.FromKey(key), NoticeColor, playerNumber);
        return true;
    }
}
