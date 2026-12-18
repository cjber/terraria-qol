using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using TerrariaQoL.Common;

namespace TerrariaQoL.Content.Tiles;

/// <summary>
/// Marks one placed Surveyor's Flag. The entity saves with the world and syncs to every client, which is
/// how the map and the compass know where the flags are; the colour lives in the tile frame.
/// </summary>
public class SurveyorFlagEntity : ModTileEntity
{
    public override bool IsTileValidForEntity(int x, int y)
    {
        Tile tile = Main.tile[x, y];
        return tile.HasTile && tile.TileType == ModContent.TileType<SurveyorFlagTile>() && tile.TileFrameY == 0;
    }

    public int Colour
    {
        get
        {
            Tile tile = Main.tile[Position.X, Position.Y];
            return tile.HasTile && tile.TileType == ModContent.TileType<SurveyorFlagTile>()
                ? SurveyorFlagTile.ColourOf(tile)
                : 0;
        }
    }

    /// <summary>Every flag the world currently knows about.</summary>
    public static List<FlagPoint> All()
    {
        return TileEntity.ByID.Values
            .OfType<SurveyorFlagEntity>()
            .Select(flag => new FlagPoint(flag.Position.X, flag.Position.Y, flag.Colour))
            .ToList();
    }
}
