using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaQoL.Content.Tiles;

namespace TerrariaQoL.Content.Items;

public class SurveyorFlag : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 25;
    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<SurveyorFlagTile>(), 0);
        Item.width = 16;
        Item.height = 30;
        Item.maxStack = Item.CommonMaxStack;
        Item.value = Item.sellPrice(copper: 20);
    }

    public override void AddRecipes()
    {
        Recipe.Create(Type, 3)
            .AddIngredient(ItemID.Wood, 3)
            .AddIngredient(ItemID.Silk)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}
