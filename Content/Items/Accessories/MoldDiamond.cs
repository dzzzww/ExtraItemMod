using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.Content.Items.Materials;

namespace ExtraItemMod.Content.Items.Accessories
{
    public class MoldDiamond : ModItem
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
            player.GetArmorPenetration(DamageClass.Generic) += 3;  // 护甲穿透
            player.GetCritChance(DamageClass.Generic) += 5;        // 暴击
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<Mold>(), 1);
            recipe.AddIngredient(ItemID.Diamond, 2);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }

    }
}

