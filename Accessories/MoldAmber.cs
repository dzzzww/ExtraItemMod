using ExtraItemMod.Content.Items.Materials;
using ExtraItemMod.ModPlayers;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Content.Items.Accessories
{
    public class MoldAmber : ModItem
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
            // 1. 增加远程伤害（例如 10%）
            player.GetDamage(DamageClass.Ranged) += 0.08f;
            // 3. 增加远程暴击率（例如 5%）
            player.GetCritChance(DamageClass.Ranged) += 5f;
            var modPlayer = player.GetModPlayer<FossilSetPlayer>();
            modPlayer.hasAccessory = true;

            // 检测化石套装：盔甲槽位索引 0 为头盔，1 为胸甲，2 为护腿
            bool helmet = player.armor[0].type == ItemID.FossilHelm;
            bool body = player.armor[1].type == ItemID.FossilShirt;
            bool legs = player.armor[2].type == ItemID.FossilPants;
            modPlayer.hasFossilSet = helmet && body && legs;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<Mold>(), 1);
            recipe.AddIngredient(ItemID.Amber, 5);
            recipe.AddIngredient(ItemID.SandBlock, 5);
            recipe.AddIngredient(ItemID.FossilOre, 5);
            recipe.AddIngredient(ItemID.DesertFossil, 5);  // 需要 5 个沙漠化石
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
