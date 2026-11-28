using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.Content.Items.Materials;

namespace ExtraItemMod.Content.Items.Accessories 
{
    public class MoldSapphire : ModItem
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
            // 增加最大魔力值（例如 20 点）
            player.statManaMax2 += 20;
            player.manaRegenBonus += 2;//魔力再生
           //player.GetDamage(DamageClass.Magic) += 0.05f;//魔法伤害，百分比
            player.manaCost -= 0.10f;//魔法消耗
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<Mold>(), 1);
            recipe.AddIngredient(ItemID.Sapphire, 2);
            recipe.AddIngredient(ItemID.ManaCrystal,1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
