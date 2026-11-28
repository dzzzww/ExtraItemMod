using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.Content.Items.Materials;

namespace ExtraItemMod.Content.Items.Accessories
{
    public class MoldTopaz : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 64;
            Item.accessory = true;          // 标记为饰品
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = 4;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += 3; // 防御力加4点
            player.endurance += 0.05f;//百分之几的免伤
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<Mold>(), 1);
            recipe.AddIngredient(ItemID.Topaz, 3);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }

    }
}