using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.ModLoader;
using TerrariaQoL.UI;

namespace TerrariaQoL;

public class TerrariaQoL : Mod
{
    public static ModKeybind CycleCursorOpacityKeybind { get; private set; }
    public static ModKeybind ToggleTileGridKeybind { get; private set; }
    public static ModKeybind PeekTileGridKeybind { get; private set; }
    public static ModKeybind ToggleParticleSuppressionKeybind { get; private set; }
    public static ModKeybind ToggleFogRemovalKeybind { get; private set; }

    public override void Load()
    {
        // Register every keybind even on the dedicated server so localisation and load checks see them.
        CycleCursorOpacityKeybind = KeybindLoader.RegisterKeybind(this, "CycleOpacity", Keys.OemCloseBrackets);
        ToggleTileGridKeybind = KeybindLoader.RegisterKeybind(this, "ToggleGrid", Keys.OemOpenBrackets);
        PeekTileGridKeybind = KeybindLoader.RegisterKeybind(this, "PeekGrid", Keys.OemPipe);
        ToggleParticleSuppressionKeybind = KeybindLoader.RegisterKeybind(this, "ToggleSuppression", Keys.OemComma);
        ToggleFogRemovalKeybind = KeybindLoader.RegisterKeybind(this, "ToggleFog", Keys.OemPeriod);
        ResourcePackSearch.Load(this);
    }

    public override void Unload()
    {
        ResourcePackSearch.Unload();
        CycleCursorOpacityKeybind = null;
        ToggleTileGridKeybind = null;
        PeekTileGridKeybind = null;
        ToggleParticleSuppressionKeybind = null;
        ToggleFogRemovalKeybind = null;
    }
}
