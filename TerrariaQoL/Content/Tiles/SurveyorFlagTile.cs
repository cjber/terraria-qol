using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using TerrariaQoL.Common;
using TerrariaQoL.Content.Items;

namespace TerrariaQoL.Content.Tiles;

/// <summary>A pole and pennant three tiles tall. The frame column is the colour; right-click cycles it.</summary>
public class SurveyorFlagTile : ModTile
{
    private const int FlagHeight = 3;

    public static int ColourOf(Tile tile)
    {
        return SurveyorRules.ColourOfFrame(tile.TileFrameX);
    }

    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileLavaDeath[Type] = true;
        Main.tileNoFail[Type] = true;

        TileObjectData.newTile.CopyFrom(TileObjectData.Style1xX);
        TileObjectData.newTile.Height = FlagHeight;
        // The bottom frame has three transparent rows below the base.
        TileObjectData.newTile.DrawYOffset = 3;
        TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16 };
        TileObjectData.newTile.Origin = new Point16(0, FlagHeight - 1);
        TileObjectData.newTile.StyleHorizontal = true;
        TileObjectData.newTile.HookPostPlaceMyPlayer = ModContent.GetInstance<SurveyorFlagEntity>().Generic_HookPostPlaceMyPlayer;
        TileObjectData.addTile(Type);

        foreach (var (r, g, b) in SurveyorRules.MapColours)
        {
            AddMapEntry(new Color(r, g, b), CreateMapEntryName());
        }

        RegisterItemDrop(ModContent.ItemType<SurveyorFlag>());
        DustType = DustID.WoodFurniture;
        HitSound = SoundID.Dig;
    }

    public override void KillMultiTile(int i, int j, int frameX, int frameY)
    {
        ModContent.GetInstance<SurveyorFlagEntity>().Kill(i, j);
    }

    public override ushort GetMapOption(int i, int j)
    {
        return (ushort)ColourOf(Main.tile[i, j]);
    }

    public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
    {
        return true;
    }

    public override void MouseOver(int i, int j)
    {
        Player player = Main.LocalPlayer;
        player.noThrow = 2;
        player.cursorItemIconEnabled = true;
        player.cursorItemIconID = ModContent.ItemType<SurveyorFlag>();
    }

    public override bool RightClick(int i, int j)
    {
        Tile tile = Main.tile[i, j];
        int top = j - tile.TileFrameY / 18;
        short frameX = (short)(SurveyorRules.NextColour(ColourOf(tile)) * SurveyorRules.CellWidth);
        for (int y = 0; y < FlagHeight; y++)
        {
            Main.tile[i, top + y].TileFrameX = frameX;
        }

        SoundEngine.PlaySound(SoundID.MenuTick, new Vector2(i, j) * 16f);
        if (Main.netMode != NetmodeID.SinglePlayer)
        {
            NetMessage.SendTileSquare(-1, i, top, 1, FlagHeight);
        }

        return true;
    }
}
