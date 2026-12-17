using Terraria;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TerrariaQoL.Common;

public class ParticleEffectsPlayer : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (Main.dedServ || TerrariaQoL.ToggleParticleSuppressionKeybind?.JustPressed != true)
        {
            return;
        }

        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        if (config == null)
        {
            return;
        }

        bool enabled = !config.ParticleEffectsEnabled;
        ConfigChange.Apply(config, pending => pending.ParticleEffectsEnabled = enabled);

        string key = enabled ? "Mods.TerrariaQoL.Messages.ParticleEnabled" : "Mods.TerrariaQoL.Messages.ParticleDisabled";
        Main.NewText(Language.GetTextValue(key));
    }
}
