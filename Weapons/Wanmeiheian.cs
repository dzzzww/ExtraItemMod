using Terraria.ModLoader;
using ExtraItemMod.Projectiles;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace ExtraItemMod.Content.Items.Weapons
{
    public class Wanmeiheian : ModItem
    {
        public override void SetDefaults()
        {
            // 基础属性参考原版同级武器
            Item.damage = 58;
            Item.DamageType = DamageClass.Melee;
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 22;// 原版常用值
            Item.useAnimation = 22; // 与useTime保持一致，确保无卡顿
            Item.useStyle = ItemUseStyleID.Swing; // 使用官方挥砍样式
            Item.knockBack = 6;
            Item.value = Item.buyPrice(silver: 1);
            Item.scale = 0.9f;    
            Item.rare = 9;
            Item.crit = 14;
            Item.UseSound = SoundID.Item1; // 官方挥砍音效
            Item.autoReuse = true;
            Item.value = Item.buyPrice(silver: 1);
            Item.shoot = ModContent.ProjectileType<Shedan>();
            Item.shootSpeed = 12;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.BreakerBlade, 1);
            recipe.AddIngredient(ItemID.RottenChunk, 5);
            recipe.AddIngredient(ItemID.SoulofNight, 4);
            recipe.AddIngredient(ItemID.EbonstoneBlock, 50);
            recipe.AddTile(134); // 114 = 秘银砧(Mythril Anvil)的物品ID
            recipe.Register();
        }
    }
}

