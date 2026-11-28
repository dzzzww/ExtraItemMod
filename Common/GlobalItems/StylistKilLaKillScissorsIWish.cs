using Microsoft.Xna.Framework;
using ExtraItemMod.Projectiles;
using ExtraItemMod.Projectiles.yuanban;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common.GlobalItems
{
    public class StylistKilLaKillScissorsIWish : GlobalItem
    {
        private int swingCount = 0; // 挥砍次数
        // 关键：让每个物品实例独立，避免共享字段
        public override bool InstancePerEntity => true;
        public override void SetDefaults(Item item)
        {
            if (item.type == ItemID.StylistKilLaKillScissorsIWish)
            {
                item.damage = 10;
                item.shoot = ModContent.ProjectileType<StylistKilLaKillScissorsIWishP>();
                item.shootSpeed = 0f;
                // 隐藏原版剑的贴图，并让武器本身不造成近战伤害，都由弹幕负责
                item.noUseGraphic = true;
                item.noMelee = true;
                // 使用 Shoot 样式，以便在发射时触发 Shoot 方法
                item.useStyle = ItemUseStyleID.Shoot;
            }
        }
        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type != ItemID.StylistKilLaKillScissorsIWish)
                return true;

            int projType = ModContent.ProjectileType<StylistKilLaKillScissorsIWishP>();
            if (player.ownedProjectileCounts[projType] > 0)
                return false;
            Projectile.NewProjectile(source, position, velocity, projType, damage, knockback, player.whoAmI, ai0: swingCount % 2);
            swingCount++;
            return false;
        }
    }
}
