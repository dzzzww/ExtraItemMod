using Microsoft.Xna.Framework;
using ExtraItemMod.Projectiles.yuanban;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common.GlobalItems
{
    internal class FlyingKnife : GlobalItem
    {
        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == ItemID.FlyingKnife)
            {
                int projType = ModContent.ProjectileType<FlyingKnifeP>();

                if (player.ownedProjectileCounts[projType] >= 1)
                {
                    return false;
                }

                // 生成新弹幕
                Projectile.NewProjectile(source, position, velocity * 1.3f, projType, damage, knockback, player.whoAmI);

                return false; // 阻止原版弹幕生成
            }
            return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
        }
    }
}
