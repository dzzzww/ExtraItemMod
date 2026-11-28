using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Content.Items.Armors
{
    [AutoloadEquip(EquipType.Head)]
    public class zm : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.defense = 0;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 5);
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == ModContent.ItemType<zm>() && body.type == ItemID.FlinxFurCoat;
        }
        public override void UpdateArmorSet(Player player)//套装效果
        {
            player.AddBuff(BuffID.Warmth, 2, true); // 持续2帧，下一帧又会重新加，等于永久
            player.maxMinions += 1;
            player.setBonus = "获得保暖效果并增加1个召唤栏";
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.FlinxFur, 1);
            recipe.AddIngredient(ItemID.Silk, 5);
            recipe.AddTile(TileID.Loom);               // 在织布机制作
            recipe.Register();
        }
     }
}
