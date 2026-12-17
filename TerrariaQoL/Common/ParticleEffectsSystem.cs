using System;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;

namespace TerrariaQoL.Common;

/// <summary>
/// Suppresses dust, gore and Particle Orchestrator effects on the client. tModLoader has no hook
/// API for these static vanilla spawn and update methods, so they are patched with MonoModHooks.
/// </summary>
public class ParticleEffectsSystem : ModSystem
{
    // Vanilla uses slot 6000 in Main.dust and slot 600 in Main.gore as the "nothing spawned" dummy.
    private const int NoDustIndex = 6000;
    private const int NoGoreIndex = 600;

    private delegate int OrigNewDust(Vector2 position, int width, int height, int type, float speedX, float speedY, int alpha, Color newColor, float scale);

    private delegate int NewDustDetour(OrigNewDust orig, Vector2 position, int width, int height, int type, float speedX, float speedY, int alpha, Color newColor, float scale);

    private delegate void OrigUpdateDust();

    private delegate void UpdateDustDetour(OrigUpdateDust orig);

    private delegate int OrigNewGore(IEntitySource source, Vector2 position, Vector2 velocity, int type, float scale);

    private delegate int NewGoreDetour(OrigNewGore orig, IEntitySource source, Vector2 position, Vector2 velocity, int type, float scale);

    private delegate void OrigSpawnParticlesDirect(ParticleOrchestraType type, ParticleOrchestraSettings settings);

    private delegate void SpawnParticlesDirectDetour(OrigSpawnParticlesDirect orig, ParticleOrchestraType type, ParticleOrchestraSettings settings);

    private static bool loggedSuppression;

    public override void Load()
    {
        loggedSuppression = false;

        if (Main.dedServ)
        {
            return;
        }

        Hook(
            typeof(Dust),
            "NewDust",
            new[] { typeof(Vector2), typeof(int), typeof(int), typeof(int), typeof(float), typeof(float), typeof(int), typeof(Color), typeof(float) },
            (NewDustDetour)HookNewDust);
        Hook(typeof(Dust), "UpdateDust", Type.EmptyTypes, (UpdateDustDetour)HookUpdateDust);
        Hook(
            typeof(Gore),
            "NewGore",
            new[] { typeof(IEntitySource), typeof(Vector2), typeof(Vector2), typeof(int), typeof(float) },
            (NewGoreDetour)HookNewGore);
        Hook(
            typeof(ParticleOrchestrator),
            "SpawnParticlesDirect",
            new[] { typeof(ParticleOrchestraType), typeof(ParticleOrchestraSettings) },
            (SpawnParticlesDirectDetour)HookSpawnParticlesDirect);
    }

    public override void Unload()
    {
        loggedSuppression = false;
    }

    private void Hook(Type type, string name, Type[] parameters, Delegate hook)
    {
        MethodInfo method = type.GetMethod(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, parameters, null);
        if (method == null)
        {
            Mod.Logger.Warn($"TerrariaQoL: could not find {type.Name}.{name}; that effect stays vanilla.");
            return;
        }

        MonoModHooks.Add(method, hook);
        Mod.Logger.Info($"TerrariaQoL: hooked {type.Name}.{name}.");
    }

    private static bool EventActive()
    {
        return ParticleEffectsPolicy.EventInProgress(
            Main.invasionType > 0,
            Main.bloodMoon,
            Main.eclipse,
            Main.snowMoon,
            Main.pumpkinMoon,
            Main.slimeRain);
    }

    private static bool DustSuppressed()
    {
        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        if (config == null)
        {
            return false;
        }

        return ParticleEffectsPolicy.SuppressDust(
            config.ParticleEffectsEnabled,
            config.ParticleEffectsDisableDust,
            config.ParticleEffectsOnlyDuringBossFights,
            config.ParticleEffectsIncludeEvents,
            Main.CurrentFrameFlags.AnyActiveBossNPC,
            EventActive());
    }

    private static bool ParticleEffectsSuppressed()
    {
        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        if (config == null)
        {
            return false;
        }

        return ParticleEffectsPolicy.SuppressParticleEffects(
            config.ParticleEffectsEnabled,
            config.ParticleEffectsDisableParticles,
            config.ParticleEffectsOnlyDuringBossFights,
            config.ParticleEffectsIncludeEvents,
            Main.CurrentFrameFlags.AnyActiveBossNPC,
            EventActive());
    }

    private static bool GoreSuppressed()
    {
        QoLConfig config = ModContent.GetInstance<QoLConfig>();
        if (config == null)
        {
            return false;
        }

        return ParticleEffectsPolicy.SuppressGore(
            config.ParticleEffectsEnabled,
            config.ParticleEffectsDisableGore,
            config.ParticleEffectsOnlyDuringBossFights,
            config.ParticleEffectsIncludeEvents,
            Main.CurrentFrameFlags.AnyActiveBossNPC,
            EventActive());
    }

    private static void LogFirstSuppression()
    {
        if (loggedSuppression)
        {
            return;
        }

        loggedSuppression = true;
        ModContent.GetInstance<TerrariaQoL>()?.Logger.Info("TerrariaQoL: suppressing particle effects.");
    }

    private static void ClearDust()
    {
        Dust[] dust = Main.dust;
        if (dust == null)
        {
            return;
        }

        for (int i = 0; i < dust.Length; i++)
        {
            dust[i].active = false;
        }
    }

    private static void ClearGore()
    {
        Gore[] gore = Main.gore;
        if (gore == null)
        {
            return;
        }

        for (int i = 0; i < gore.Length; i++)
        {
            gore[i].active = false;
        }
    }

    private static void ClearParticles()
    {
        Main.ParticleSystem_World_OverPlayers?.Clear();
        Main.ParticleSystem_World_BehindPlayers?.Clear();
    }

    private static int HookNewDust(OrigNewDust orig, Vector2 position, int width, int height, int type, float speedX, float speedY, int alpha, Color newColor, float scale)
    {
        if (DustSuppressed())
        {
            LogFirstSuppression();
            return NoDustIndex;
        }

        return orig(position, width, height, type, speedX, speedY, alpha, newColor, scale);
    }

    private static void HookUpdateDust(OrigUpdateDust orig)
    {
        if (DustSuppressed())
        {
            LogFirstSuppression();
            ClearDust();
        }

        if (GoreSuppressed())
        {
            LogFirstSuppression();
            ClearGore();
        }

        if (ParticleEffectsSuppressed())
        {
            LogFirstSuppression();
            ClearParticles();
        }

        // Run vanilla update even when suppressed so counters such as Dust.dCount,
        // Main.snowDust, Dust.SandStormCount and Dust.lavaBubbles keep resetting each frame.
        orig();
    }

    private static int HookNewGore(OrigNewGore orig, IEntitySource source, Vector2 position, Vector2 velocity, int type, float scale)
    {
        if (GoreSuppressed())
        {
            LogFirstSuppression();
            return NoGoreIndex;
        }

        return orig(source, position, velocity, type, scale);
    }

    private static void HookSpawnParticlesDirect(OrigSpawnParticlesDirect orig, ParticleOrchestraType type, ParticleOrchestraSettings settings)
    {
        if (ParticleEffectsSuppressed())
        {
            LogFirstSuppression();
            return;
        }

        orig(type, settings);
    }
}
