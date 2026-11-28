using Microsoft.Xna.Framework;
using ExtraItemMod.Projectiles;
using System.Linq;
using System.Threading.Channels;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Content.Items.Weapons
{
    public class agwsd : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 32;
            Item.DamageType = DamageClass.Melee;
            Item.width = 40;
            Item.height = 40;
            Item.crit = 16;
            Item.channel = true;
            Item.knockBack = 10;
            Item.UseSound = SoundID.Item1;
            Item.useTime = 48;// 原版常用值
            Item.useAnimation = 48; // 与useTime保持一致，确保无卡顿
            Item.useStyle = ItemUseStyleID.Shoot; // 使用官方挥砍样式
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.rare = 6;
            Item.value = Item.buyPrice(gold: 1, silver: 50);
            Item.shoot = ModContent.ProjectileType<jq>();
            Item.shootSpeed = 1f;
        }
        public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // 检查当前玩家是否已经拥有一个类型为 jq 的活动弹幕
            bool alreadyExists = Main.projectile.Any(p => p.active && p.owner == player.whoAmI && p.type == type);
            if (alreadyExists)
                return false;  // 已经存在，不再生成新弹幕

            // 不存在，生成一个
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            return false;  // 返回 false 阻止默认发射（因为我们已经手动发射了）
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Katana, 1);         // 武士刀 ×1
            recipe.AddIngredient(ItemID.MeteoriteBar, 5);   // 陨星锭 ×5
            recipe.AddIngredient(ItemID.HellstoneBar, 3);    // 狱石锭 ×3
            recipe.AddTile(TileID.Hellforge);                // 地狱熔炉
            recipe.Register();
        }
    }
}
