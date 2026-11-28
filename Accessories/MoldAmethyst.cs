using Microsoft.Xna.Framework;
using ExtraItemMod.ModPlayers;  // 引入 ModPlayer 命名空间
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.Content.Items.Materials;

namespace ExtraItemMod.Content.Items.Accessories
{
    public class MoldAmethyst : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 64;
            Item.accessory = true;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = 4;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Summon) += 0.08f;
            player.GetDamage(DamageClass.SummonMeleeSpeed) += 0.08f;
            player.GetModPlayer<AmethystPlayer>().hasAmethyst = true;//获取击中状态
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<Mold>(), 1);
            recipe.AddIngredient(ItemID.Amethyst, 3);
            recipe.AddIngredient(ItemID.Stinger,3);
            recipe.AddIngredient(ItemID.Vine,2);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
