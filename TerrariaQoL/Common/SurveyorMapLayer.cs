using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Map;
using Terraria.DataStructures;
using Terraria.UI;
using TerrariaQoL.Content.Tiles;

namespace TerrariaQoL.Common;

/// <summary>Draws a pennant on the fullscreen map and minimap for every placed flag.</summary>
public class SurveyorMapLayer : ModMapLayer
{
    private static readonly string[] IconPaths =
    {
        "TerrariaQoL/Assets/MapFlagRed",
        "TerrariaQoL/Assets/MapFlagBlue",
        "TerrariaQoL/Assets/MapFlagGreen",
        "TerrariaQoL/Assets/MapFlagGold",
    };

    public override void Draw(ref MapOverlayDrawContext context, ref string text)
    {
        if (QoLConfig.Instance is { SurveyorEnabled: false })
        {
            return;
        }

        foreach (FlagPoint flag in SurveyorFlagEntity.All())
        {
            Texture2D icon = ModContent.Request<Texture2D>(IconPaths[flag.Colour]).Value;
            Vector2 position = new(flag.X + 0.5f, flag.Y + 2.5f);
            if (context.Draw(icon, position, Color.White, new SpriteFrame(1, 1), 1f, 2.5f, Alignment.Bottom).IsMouseOver)
            {
                text = Language.GetTextValue("Mods.TerrariaQoL.Messages.FlagOnMap", SurveyorPlayer.TrackName(flag.Colour));
            }
        }
    }
}
