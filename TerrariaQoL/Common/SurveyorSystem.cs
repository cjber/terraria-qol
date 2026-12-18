using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using TerrariaQoL.Content.Tiles;

namespace TerrariaQoL.Common;

/// <summary>Draws the compass arrow beside the player while a Surveyor's Compass is carried.</summary>
public class SurveyorSystem : ModSystem
{
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        if (index < 0)
        {
            return;
        }

        layers.Insert(index, new LegacyGameInterfaceLayer("TerrariaQoL: Surveyor Compass", () =>
        {
            DrawCompass();
            return true;
        }, InterfaceScaleType.Game));
    }

    private static void DrawCompass()
    {
        Player player = Main.LocalPlayer;
        if (Main.gameMenu || !player.active || player.dead || QoLConfig.Instance is { SurveyorEnabled: false })
        {
            return;
        }

        SurveyorPlayer surveyor = player.GetModPlayer<SurveyorPlayer>();
        if (!surveyor.HasCompass)
        {
            return;
        }

        List<FlagPoint> flags = SurveyorFlagEntity.All();
        Vector2 tile = player.Center / 16f;
        int index = SurveyorRules.Nearest(flags, tile.X, tile.Y, surveyor.Track, out double tiles);
        if (index < 0)
        {
            return;
        }

        FlagPoint flag = flags[index];
        SpriteBatch spriteBatch = Main.spriteBatch;
        Vector2 centre = player.Center - Main.screenPosition;
        Vector2 flagWorld = new(flag.X * 16f + 8f, flag.Y * 16f + 24f);
        string label = SurveyorRules.Arrived(tiles)
            ? Language.GetTextValue("Mods.TerrariaQoL.Messages.CompassHere")
            : Language.GetTextValue("Mods.TerrariaQoL.Messages.CompassFeet", SurveyorRules.Feet(tiles));

        bool arrived = SurveyorRules.Arrived(tiles);
        Vector2 direction = arrived ? Vector2.Zero : Vector2.Normalize(flagWorld - player.Center);
        if (!arrived)
        {
            Texture2D arrow = ModContent.Request<Texture2D>("TerrariaQoL/Assets/CompassArrow").Value;
            float rotation = direction.ToRotation() + MathHelper.PiOver2;
            spriteBatch.Draw(arrow, centre + direction * (float)SurveyorRules.ArrowRadius, null, Color.White, rotation, arrow.Size() / 2f, 1.5f, SpriteEffects.None, 0f);
        }

        Vector2 size = FontAssets.MouseText.Value.MeasureString(label);
        (double labelX, double labelY) = SurveyorRules.LabelBottomCentre(arrived, direction.X, direction.Y);
        Vector2 labelBottom = centre + new Vector2((float)labelX, (float)labelY);
        Utils.DrawBorderString(spriteBatch, label, labelBottom - new Vector2(size.X / 2f, size.Y), Color.White);
    }
}
