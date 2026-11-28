using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.Content.Items.Materials;

namespace ExtraItemMod.Content.Items.Accessories
{
    public class MoldRuby : ModItem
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
            player.statLifeMax2 += 20;//最大生命值
            player.lifeRegen += 2; //生命再生
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<Mold>(), 1);
            recipe.AddIngredient(ItemID.Ruby, 2);
            recipe.AddIngredient(ItemID.LifeCrystal, 3); // 生命水晶
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
