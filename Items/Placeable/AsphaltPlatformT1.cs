using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MoreAsphaltPlatforms.Items.Placeable
{
    public class AsphaltPlatformT1 : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 12;
            Item.height = 12;
            Item.maxStack = 9999;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createTile = ModContent.TileType<Tiles.AsphaltPlatformT1>();
            Item.value = 100;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(2);
            recipe.AddIngredient(ItemID.AsphaltBlock, 1);
            recipe.Register();
        }
    }
}
