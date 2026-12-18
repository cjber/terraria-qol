using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using TerrariaQoL.Common;

namespace TerrariaQoL.Content.Items;

/// <summary>Carry it and an arrow points to the nearest flag; using it picks which flag colour it follows.</summary>
public class SurveyorCompass : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 1;
    }

    public override void SetDefaults()
    {
        Item.width = 24;
        Item.height = 24;
        Item.maxStack = 1;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.useTime = 20;
        Item.useAnimation = 20;
        Item.UseSound = SoundID.MenuTick;
        Item.rare = ItemRarityID.Blue;
        Item.value = Item.sellPrice(silver: 50);
    }

    public override bool? UseItem(Player player)
    {
        if (player.whoAmI != Main.myPlayer)
        {
            return true;
        }

        SurveyorPlayer surveyor = player.GetModPlayer<SurveyorPlayer>();
        surveyor.Track = SurveyorRules.NextTrack(surveyor.Track);
        Main.NewText(Language.GetTextValue("Mods.TerrariaQoL.Messages.CompassTracking", SurveyorPlayer.TrackName(surveyor.Track)));
        return true;
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        SurveyorPlayer surveyor = Main.LocalPlayer.GetModPlayer<SurveyorPlayer>();
        tooltips.Add(new TooltipLine(Mod, "Tracking", Language.GetTextValue("Mods.TerrariaQoL.Messages.CompassTracking", SurveyorPlayer.TrackName(surveyor.Track))));
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddRecipeGroup(RecipeGroupID.IronBar, 6)
            .AddIngredient(ItemID.Lens, 2)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
