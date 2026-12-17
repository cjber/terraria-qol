using System.ComponentModel;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader.Config;

namespace TerrariaQoL.Common;

public class PvpLockConfig : ModConfig
{
    public static PvpLockConfig Instance;

    public override ConfigScope Mode => ConfigScope.ServerSide;

    [DefaultValue(PvpLockMode.Unlocked)]
    [DrawTicks]
    public PvpLockMode Lock { get; set; } = PvpLockMode.Unlocked;

    [DefaultValue(true)]
    public bool Notify { get; set; } = true;

    public override bool AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message)
    {
        if (NetMessage.DoesPlayerSlotCountAsAHost(whoAmI))
            return true;
        message = NetworkText.FromKey("Mods.TerrariaQoL.Messages.HostOnly");
        return false;
    }
}
