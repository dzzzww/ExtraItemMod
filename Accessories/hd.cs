using ExtraItemMod.Content.Items.Materials;
using ExtraItemMod.ModPlayers;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Content.Items.Accessories
{
    [AutoloadEquip(EquipType.Shield)]
    public class hd:ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.Green; 
            Item.value = Item.sellPrice(silver: 50);
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += 2;
            // 激活护盾功能（设置 ModPlayer 标志）
            player.GetModPlayer<ShieldPlayer>().hasShieldItem = true;
        }
        public override void AddRecipes()
        {
            Recipe recipe1 = CreateRecipe();
            recipe1.AddIngredient(ItemID.Wood, 15);
            recipe1.AddIngredient(ItemID.IronBar, 5);
            recipe1.AddTile(TileID.Anvils);
            recipe1.Register();

            // 配方 2：木头 ×15 + 铅锭 ×5
            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(ItemID.Wood, 15);
            recipe2.AddIngredient(ItemID.LeadBar, 5);
            recipe2.AddTile(TileID.Anvils);
            recipe2.Register();
        }
    }
}
