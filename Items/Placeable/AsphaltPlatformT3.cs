using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MoreAsphaltPlatforms.Items.Placeable
{
    public class AsphaltPlatformT3 : ModItem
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
            Item.createTile = ModContent.TileType<Tiles.AsphaltPlatformT3>();
            Item.value = 300;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(100);
            recipe.AddIngredient(ModContent.ItemType<AsphaltPlatformT2>(), 100);
            recipe.AddIngredient(ItemID.HallowedBar, 5);
            recipe.Register();
        }
    }
}
