using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MoreAsphaltPlatforms
{
    public class AsphaltPlatformsSystem : ModSystem
    {
        public override void AddRecipeGroups()
        {
            // CrimtaneBar + DemoniteBar を "EvilBar" としてまとめる
            RecipeGroup group = new RecipeGroup(() => "Any Evil Bar", new int[]
            {
                ItemID.CrimtaneBar,
                ItemID.DemoniteBar
            });
            RecipeGroup.RegisterGroup("MoreAsphaltPlatforms:EvilBar", group);
        }
    }
}
