using Terraria;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TerrariaQoL.Common;

public class CursorOpacityPlayer : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (Main.dedServ || TerrariaQoL.CycleCursorOpacityKeybind?.JustPressed != true)
            return;

        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        if (config == null || !config.CursorEnabled)
            return;

        CursorOpacity next = CursorOpacityRules.NextOpacity(config.CursorOpacityMode);
        if (next == config.CursorOpacityMode)
            return;

        ConfigChange.Apply(config, pending => pending.CursorOpacityMode = next);

        int percent = CursorOpacityRules.AlphaPercent(next, config.CursorCustomOpacityPercent);
        string label = Language.GetTextValue($"Mods.TerrariaQoL.Configs.CursorOpacity.{next}.Label");
        Main.NewText(Language.GetTextValue("Mods.TerrariaQoL.Messages.OpacityChanged", label, percent));
    }
}
