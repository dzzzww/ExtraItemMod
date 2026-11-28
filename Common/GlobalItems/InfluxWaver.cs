using Microsoft.Xna.Framework;
using ExtraItemMod.Projectiles.yuanban;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common.GlobalItems
{
    internal class InfluxWaver : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            return entity.type == ItemID.InfluxWaver;
        }
        public override void SetDefaults(Item item)
        {
            item.damage -= 3;
            item.scale = 1.2f;
            item.useAnimation -= 2;
            item.useTime -= 2;
            item.shootsEveryUse = true;
            item.shootSpeed += 1.5f;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float direction = Main.MouseWorld.X > player.MountedCenter.X ? 1f : -1f;
            float duration = player.itemAnimationMax;
            float scale = player.GetAdjustedItemScale(item);
            Vector2 swingVelocity = new Vector2(direction, 0f);
            Projectile.NewProjectile(
                source,
                player.MountedCenter,
                swingVelocity,
                ModContent.ProjectileType<InfluxWaverP>(),
                damage,      // 额外剑气伤害可以调低
                knockback,
                player.whoAmI,
                ai0: direction,
                ai1: duration,
                ai2: scale * 0.95f
            );
            return true;
        }
    }
}
