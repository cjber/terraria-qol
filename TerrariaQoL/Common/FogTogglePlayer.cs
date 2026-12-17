using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TerrariaQoL.Common;

/// <summary>Runs the client-side fog toggle hotkey while in a world and saves the new setting.</summary>
public class FogTogglePlayer : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (Main.dedServ || TerrariaQoL.ToggleFogRemovalKeybind?.JustPressed != true)
        {
            return;
        }

        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        if (config is null)
        {
            return;
        }

        bool enabled = !config.RemoveFogEnabled;
        ConfigChange.Apply(config, pending => pending.RemoveFogEnabled = enabled);
        string messageKey = enabled ? "Mods.TerrariaQoL.Messages.FogEnabled" : "Mods.TerrariaQoL.Messages.FogDisabled";
        Main.NewText(Language.GetTextValue(messageKey), enabled ? new Color(180, 240, 180) : Color.LightGray);
    }
}
