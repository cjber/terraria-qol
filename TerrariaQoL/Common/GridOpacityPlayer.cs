using Terraria;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TerrariaQoL.Common;

public class GridOpacityPlayer : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (Main.dedServ || TerrariaQoL.ToggleTileGridKeybind?.JustPressed != true)
            return;
        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        if (config == null || !config.TileGridEnabled)
            return;
        GridOpacitySystem system = GridOpacitySystem.Instance;
        if (system == null)
            return;
        system.GridHidden = !system.GridHidden;
        if (system.GridHidden)
        {
            Main.NewText(Language.GetTextValue("Mods.TerrariaQoL.Messages.GridHidden"));
            return;
        }
        int percent = GridOpacity.ClampPercent(config.TileGridOpacityPercent);
        Main.NewText(Language.GetTextValue("Mods.TerrariaQoL.Messages.GridShown", percent));
    }
}
