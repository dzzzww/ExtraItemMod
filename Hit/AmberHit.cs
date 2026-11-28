using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ExtraItemMod.ModPlayers;
using ExtraItemMod.Projectiles;

namespace ExtraItemMod.Hit
{
    public class AmberHit : GlobalProjectile
    {
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[projectile.owner];
            if (player == null || !player.active) return;

            FossilSetPlayer fossilPlayer = player.GetModPlayer<FossilSetPlayer>();
            if (fossilPlayer.CanSpawnProjectile)   // 使用冷却条件
            {
                Vector2 spawnPos = target.Center + new Vector2(0, -18 * 16);
                int damage = 20;
                 if (damage < 1) damage = 1;
                int knockback = 2;

                Projectile.NewProjectile(
                    projectile.GetSource_OnHit(target),
                    spawnPos,
                    Vector2.Zero,
                    ModContent.ProjectileType<flzn>(),
                    damage,
                    knockback,
                    player.whoAmI,
                    ai0: target.whoAmI
                );

                // 更新冷却时间
                fossilPlayer.UpdateSpawnTick();
            }
        }
    }
}