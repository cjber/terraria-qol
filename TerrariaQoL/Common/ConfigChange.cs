using System;
using Terraria.ModLoader.Config;

namespace TerrariaQoL.Common;

/// <summary>Applies a local config edit through a populated clone and saves it silently.</summary>
public static class ConfigChange
{
    public static ConfigSaveResult Apply<T>(T config, Action<T> change) where T : ModConfig
    {
        T pending = (T)ConfigManager.GeneratePopulatedClone(config);
        change(pending);
        return config.SaveChanges(pending, null, true, false);
    }
}
