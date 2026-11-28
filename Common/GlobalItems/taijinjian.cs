using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.Projectiles.yuanban;

namespace ExtraItemMod.Common.GlobalItems
{
    public class taijinjian : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return entity.type == ItemID.TitaniumSword;
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Swing;
            item.shoot = ModContent.ProjectileType<taijinP>();
            item.shootsEveryUse = true;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float adjustedScale = player.GetAdjustedItemScale(item);

            // 关键：velocity 必须是一个极小的水平向量，仅用来指方向，不用于飞行
            Vector2 swingDirection = new Vector2(player.direction, 0f);
            // 如果你想根据鼠标微调方向，用下面这行替换上一行：
            // Vector2 swingDirection = (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);

            Projectile.NewProjectile(
                source,
                player.MountedCenter,
                swingDirection,                     // 极小的方向向量
                type,
                damage,
                knockback,
                player.whoAmI,
                player.direction * player.gravDir, // ai[0] = 方向
                player.itemAnimationMax,           // ai[1] = 持续时间
                adjustedScale                      // ai[2] = 缩放
            );
            return false;
        }
    }
}