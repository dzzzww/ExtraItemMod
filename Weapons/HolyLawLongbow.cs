using Microsoft.Xna.Framework;
using ExtraItemMod.Content.Items.Weapons;
using ExtraItemMod.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Content.Items.Weapons
{
    internal class HolyLawLongbow : ModItem
    {
        public override void SetDefaults()
        {
            Item.SetWeaponValues(46, 1.5f, 18);//伤害，击退，暴击
            Item.useStyle = 5;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Arrow;
            Item.DamageType = DamageClass.Ranged;
            Item.useAnimation = 22;
            Item.useTime = 22;
            Item.shootSpeed = 48f;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item5;
            Item.shoot = 1;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 4, silver: 20);
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-8f, 0f); // 调整这两个数值让弓贴手
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.CrystalShard, 5);     // 水晶碎块 5 个
            recipe.AddIngredient(ItemID.PearlstoneBlock, 15); // 珍珠石块 15 个
            recipe.AddIngredient(ItemID.Pearlwood, 20);       // 珍珠木 20 个
            recipe.AddTile(TileID.Anvils);                    // 铁砧处合成
            recipe.Register();
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
      Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // 只判断最普通的木箭
            bool isWoodenArrow = type == ProjectileID.WoodenArrowFriendly;
            if (isWoodenArrow)
            {
                Vector2 newVelocity = Vector2.Normalize(velocity) * Item.shootSpeed * 0.6f;

                int projIndex = Projectile.NewProjectile(
                    source,
                    position,
                    newVelocity,
                    ModContent.ProjectileType<HLLWP>(),
                    damage,
                    knockback,
                    player.whoAmI
                );
                Main.projectile[projIndex].penetrate = 3;
                return false; 
            }
            else
            {
                // === 其他箭矢：保持原版弹幕，但穿透设为 2 ===
                Vector2 newVelocity = Vector2.Normalize(velocity) * Item.shootSpeed * 1.0f;

                int projIndex = Projectile.NewProjectile(
                    source,
                    position,
                    newVelocity,
                    type,         
                    damage,
                    knockback,
                    player.whoAmI
                );
                Main.projectile[projIndex].penetrate = 2;
                Main.projectile[projIndex].usesLocalNPCImmunity = true;
                Main.projectile[projIndex].localNPCHitCooldown = 20;
                return false; 
            }
        }
    }
}
