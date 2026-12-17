using System.Reflection;
using Terraria;
using Terraria.ModLoader;

namespace TerrariaQoL.Common;

/// <summary>
/// Scales the surface background fog power on the client. tModLoader has no hook API for
/// Main.DrawSurfaceBG_GetFogPower, so the private method is patched through MonoModHooks.
/// </summary>
public class FogSystem : ModSystem
{
    private delegate float OrigDrawSurfaceBGFogPower();

    private delegate float DrawSurfaceBGFogPowerDetour(OrigDrawSurfaceBGFogPower orig);

    private static bool loggedSuppression;

    public override void Load()
    {
        loggedSuppression = false;

        if (Main.dedServ)
        {
            return;
        }

        const string fogPowerMethod = "DrawSurfaceBG_GetFogPower";
        MethodInfo method = typeof(Main).GetMethod(
            fogPowerMethod,
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        if (method == null)
        {
            Mod.Logger.Warn($"TerrariaQoL: could not find Main.{fogPowerMethod}; fog removal is inactive.");
            return;
        }

        DrawSurfaceBGFogPowerDetour hook = HookFogPower;
        MonoModHooks.Add(method, hook);
        Mod.Logger.Info("TerrariaQoL: hooked Main.DrawSurfaceBG_GetFogPower.");
    }

    public override void Unload()
    {
        loggedSuppression = false;
    }

    private static float HookFogPower(OrigDrawSurfaceBGFogPower orig)
    {
        float vanillaFogPower = orig();
        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        bool removeFog = config?.RemoveFogEnabled ?? FogPolicy.DefaultEnabled;
        int rainMistOpacity = config?.RemoveFogRainMistOpacity ?? FogPolicy.MinOpacityPercent;
        int graveyardFogOpacity = config?.RemoveFogGraveyardFogOpacity ?? FogPolicy.MinOpacityPercent;

        if (removeFog && vanillaFogPower > 0f && !loggedSuppression)
        {
            loggedSuppression = true;
            ModContent.GetInstance<TerrariaQoL>()?.Logger.Info("TerrariaQoL: suppressed the surface fog overlay.");
        }

        return FogPolicy.EffectiveFogPower(
            removeFog,
            vanillaFogPower,
            Main.cloudAlpha,
            Main.GraveyardVisualIntensity,
            rainMistOpacity,
            graveyardFogOpacity);
    }
}
