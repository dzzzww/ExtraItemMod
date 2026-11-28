using ExtraItemMod.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace ExtraItemMod.Content.Items.Weapons
{
    public class GramSword : ModItem
    {
        private int swingCount = 0; // 挥砍次数
        public override void SetDefaults()
        {
            Item.damage = 140;
            Item.DamageType = DamageClass.Melee;
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 8;
            Item.value = Item.buyPrice(gold: 18);
            Item.scale = 1f;
            Item.rare = 9;
            Item.crit = 14;
            Item.UseSound = SoundID.Item60;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<GramSwordP>();
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int projType = ModContent.ProjectileType<GramSwordP>();
            // 如果已存在该弹幕，不再生成
            if (player.ownedProjectileCounts[projType] > 0)
                return false;
            // 否则生成
            // 发射弹幕，ai[0] 传入当前挥砍次数的奇偶（0或1）
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, ai0: swingCount % 2);
            swingCount++; // 递增次数
            return false;
        }
        public override void AddRecipes()
        {
            Recipe recipe1 = CreateRecipe();
            recipe1.AddIngredient(ItemID.BrokenHeroSword,1);
            recipe1.AddIngredient(ItemID.HallowedBar, 15);
            recipe1.AddIngredient(ItemID.AdamantiteBar, 6);
            recipe1.AddIngredient(ItemID.SoulofLight, 2);
            recipe1.AddIngredient(ItemID.SoulofNight, 2);
            recipe1.AddTile(TileID.MythrilAnvil);
            recipe1.Register();
            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(ItemID.BrokenHeroSword, 1);
            recipe2.AddIngredient(ItemID.HallowedBar, 15);
            recipe2.AddIngredient(ItemID.TitaniumBar, 6);
            recipe2.AddIngredient(ItemID.SoulofLight, 2);
            recipe2.AddIngredient(ItemID.SoulofNight, 2);
            recipe2.AddTile(TileID.MythrilAnvil);
            recipe2.Register();
        }
    }
}