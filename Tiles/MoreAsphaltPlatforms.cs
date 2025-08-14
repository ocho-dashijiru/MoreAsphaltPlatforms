using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.DataStructures;
using Terraria.ObjectData;
using MoreAsphaltPlatforms;

namespace MoreAsphaltPlatforms.Tiles
{
    public class AsphaltPlatformT1 : ModTile
    {
		public override void SetStaticDefaults()
		{
			Main.tileLighted[Type] = true;
			Main.tileFrameImportant[Type] = true;
			Main.tileSolidTop[Type] = true;
			Main.tileSolid[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileTable[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileWaterDeath[Type] = false;
			TileID.Sets.Platforms[Type] = true;
			TileObjectData.newTile.CoordinateHeights = new[] { 16 };
			TileObjectData.newTile.CoordinateWidth = 16;
			TileObjectData.newTile.CoordinatePadding = 2;
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.StyleMultiplier = 27;
			TileObjectData.newTile.StyleWrapLimit = 27;
			TileObjectData.newTile.UsesCustomCanPlace = false;
			TileObjectData.newTile.LavaDeath = false;
			TileObjectData.addTile(Type);
			AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
			AddMapEntry(new Color(47, 51, 58));
			DustType = 54;
			RegisterItemDrop(ModContent.ItemType<Items.Placeable.AsphaltPlatformT1>());
			TileID.Sets.DisableSmartCursor[Type] = true;
			AdjTiles = new int[] { TileID.Platforms };
		}
		public override void PostSetDefaults() {
			Main.tileNoSunLight[Type] = false;
		}
		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = 10;
		}

        public override void FloorVisuals(Player player)
        {
            // プレイヤーがこのブロックの上にいるとき、加速する
            player.powerrun = true;
        }
    }
    public class AsphaltPlatformT2 : ModTile
    {
		public override void SetStaticDefaults()
		{
			Main.tileLighted[Type] = true;
			Main.tileFrameImportant[Type] = true;
			Main.tileSolidTop[Type] = true;
			Main.tileSolid[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileTable[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileWaterDeath[Type] = false;
			TileID.Sets.Platforms[Type] = true;
			TileObjectData.newTile.CoordinateHeights = new[] { 16 };
			TileObjectData.newTile.CoordinateWidth = 16;
			TileObjectData.newTile.CoordinatePadding = 2;
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.StyleMultiplier = 27;
			TileObjectData.newTile.StyleWrapLimit = 27;
			TileObjectData.newTile.UsesCustomCanPlace = false;
			TileObjectData.newTile.LavaDeath = false;
			TileObjectData.addTile(Type);
			AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
			AddMapEntry(new Color(47, 51, 58));
			DustType = 54;
			RegisterItemDrop(ModContent.ItemType<Items.Placeable.AsphaltPlatformT2>());
			TileID.Sets.DisableSmartCursor[Type] = true;
			AdjTiles = new int[] { TileID.Platforms };
		}
		public override void PostSetDefaults() {
			Main.tileNoSunLight[Type] = false;
		}
		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = 10;
		}
        
        public override void FloorVisuals(Player player)
        {
            var config = ModContent.GetInstance<AsphaltConfig>();
            float multiplier = config.SpeedFactor;
            player.powerrun = true;
            player.moveSpeed *= 1.5f * multiplier;
            Main.NewText($"T4 FloorVisuals called. multiplier: {multiplier}, moveSpeed: {player.moveSpeed}");
        }
    }
        public class AsphaltPlatformT3 : ModTile
    {
		public override void SetStaticDefaults()
		{
			Main.tileLighted[Type] = true;
			Main.tileFrameImportant[Type] = true;
			Main.tileSolidTop[Type] = true;
			Main.tileSolid[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileTable[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileWaterDeath[Type] = false;
			TileID.Sets.Platforms[Type] = true;
			TileObjectData.newTile.CoordinateHeights = new[] { 16 };
			TileObjectData.newTile.CoordinateWidth = 16;
			TileObjectData.newTile.CoordinatePadding = 2;
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.StyleMultiplier = 27;
			TileObjectData.newTile.StyleWrapLimit = 27;
			TileObjectData.newTile.UsesCustomCanPlace = false;
			TileObjectData.newTile.LavaDeath = false;
			TileObjectData.addTile(Type);
			AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
			AddMapEntry(new Color(47, 51, 58));
			DustType = 54;
			RegisterItemDrop(ModContent.ItemType<Items.Placeable.AsphaltPlatformT3>());
			TileID.Sets.DisableSmartCursor[Type] = true;
			AdjTiles = new int[] { TileID.Platforms };
		}
		public override void PostSetDefaults() {
			Main.tileNoSunLight[Type] = false;
		}
		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = 10;
		}
        
        public override void FloorVisuals(Player player)
        {
            var config = ModContent.GetInstance<AsphaltConfig>();
            float multiplier = config.SpeedFactor;
            player.powerrun = true;
            player.moveSpeed *= 1.8f * multiplier;
            Main.NewText($"T4 FloorVisuals called. multiplier: {multiplier}, moveSpeed: {player.moveSpeed}");
        }
    }
    public class AsphaltPlatformT4 : ModTile
    {
		public override void SetStaticDefaults()
		{
			Main.tileLighted[Type] = true;
			Main.tileFrameImportant[Type] = true;
			Main.tileSolidTop[Type] = true;
			Main.tileSolid[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileTable[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileWaterDeath[Type] = false;
			TileID.Sets.Platforms[Type] = true;
			TileObjectData.newTile.CoordinateHeights = new[] { 16 };
			TileObjectData.newTile.CoordinateWidth = 16;
			TileObjectData.newTile.CoordinatePadding = 2;
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.StyleMultiplier = 27;
			TileObjectData.newTile.StyleWrapLimit = 27;
			TileObjectData.newTile.UsesCustomCanPlace = false;
			TileObjectData.newTile.LavaDeath = false;
			TileObjectData.addTile(Type);
			AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
			AddMapEntry(new Color(47, 51, 58));
			DustType = 54;
			RegisterItemDrop(ModContent.ItemType<Items.Placeable.AsphaltPlatformT4>());
			TileID.Sets.DisableSmartCursor[Type] = true;
			AdjTiles = new int[] { TileID.Platforms };
		}
		public override void PostSetDefaults() {
			Main.tileNoSunLight[Type] = false;
		}
		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = 10;
		}
        
        public override void FloorVisuals(Player player)
        {
            var config = ModContent.GetInstance<AsphaltConfig>();
            float multiplier = config.SpeedFactor;
            player.powerrun = true;
            player.moveSpeed *= 2.5f * multiplier;
            Main.NewText($"T4 FloorVisuals called. multiplier: {multiplier}, moveSpeed: {player.moveSpeed}");
        }
    }
}
