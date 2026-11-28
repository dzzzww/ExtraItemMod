using ExtraItemMod.Content.Items.Weapons;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using ExtraItemMod.Hit;   // 确保引入

namespace ExtraItemMod.Content.Items.Weapons
{
    public class chg : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 96;
            Item.scale = 1f;
            Item.SetWeaponValues(19, 1.5f, 13);
            Item.useStyle = 5;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Arrow;
            Item.DamageType = DamageClass.Ranged;
            Item.useAnimation = 22;
            Item.useTime = 22;
            Item.shootSpeed = 32f;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item5;
            Item.shoot = 1; // 发射原版箭矢
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 80);
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(0f, -2f);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int projectileIndex = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            Projectile proj = Main.projectile[projectileIndex];
            proj.velocity.Y += 0.03f; // 每帧增加Y轴速度，模拟重力
                                      // 标记来源
            ArrowHitBuff buff = proj.GetGlobalProjectile<ArrowHitBuff>();
            buff.fromChg = true;
            proj.timeLeft = 1600;
            return false;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<Feicuigong>(), 1);
            recipe.AddIngredient(ItemID.RichMahoganyBow,1);
            recipe.AddIngredient(ItemID.Vine, 4);
            recipe.AddIngredient(ItemID.JungleSpores, 5);
            recipe.AddIngredient(ItemID.LargeEmerald, 1);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
