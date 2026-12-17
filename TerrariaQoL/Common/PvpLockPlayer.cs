using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TerrariaQoL.Common;

/// <summary>Holds every player to the configured PvP lock on the server and in single player.</summary>
public class PvpLockPlayer : ModPlayer
{
    private static readonly Color NoticeColor = new(255, 120, 120);

    public override void PostUpdate()
    {
        PvpLockConfig config = ModContent.GetInstance<PvpLockConfig>();
        PvpLockMode mode = config.Lock;
        if (!PvpLockRules.NeedsCorrection(mode, Player.hostile))
            return;

        Player.hostile = PvpLockRules.Resolve(mode, Player.hostile);

        if (Main.netMode == NetmodeID.Server)
        {
            // The server is the authority: tell every client, including the one that toggled.
            NetMessage.SendData(MessageID.TogglePVP, -1, -1, null, Player.whoAmI);
            string key = PvpLockRules.ToggleNoticeKey(mode, config.Notify);
            if (key != null)
                ChatHelper.SendChatMessageToClient(NetworkText.FromKey(key), NoticeColor, Player.whoAmI);
        }
        else if (Main.netMode == NetmodeID.SinglePlayer && Player.whoAmI == Main.myPlayer)
        {
            string key = PvpLockRules.ToggleNoticeKey(mode, config.Notify);
            if (key != null)
                Main.NewText(Language.GetTextValue(key), NoticeColor);
        }
    }
}
