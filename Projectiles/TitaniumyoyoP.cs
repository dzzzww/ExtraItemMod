using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class TitaniumyoyoP : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Projectile.type] = 10f;
            ProjectileID.Sets.YoyosMaximumRange[Projectile.type] = 280f;
            ProjectileID.Sets.YoyosTopSpeed[Projectile.type] = 15f;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // 只有所有者才递增并触发派生弹幕，避免重复
            if (Projectile.owner != Main.myPlayer)
                return;

            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] < 2f)
                return;

            // 重置计数器
            Projectile.ai[0] = 0f;

            Player player = Main.player[Projectile.owner];
            int shadowType = ModContent.ProjectileType<TitaniumyoyoProjectShadow>();
            int uuid = Projectile.GetByUUID(Projectile.owner, Projectile.whoAmI);

            // ===== ★ 先看有没有还活着的分身 =====
            int aliveCount = 0;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!p.active || p.type != shadowType || p.owner != player.whoAmI)
                    continue;

                // 只认「这把悠悠球」的分身；ai[0] 存的是父弹幕 UUID
                if ((int)p.ai[0] != uuid)
                    continue;

                // ★ 只重置存活时间，orbitAngle / 位置 / 轨道半径全部保持原样
                p.timeLeft = TitaniumyoyoProjectShadow.LIFE_TIME;
                p.netUpdate = true;   // 尽量把新的寿命同步给其他客户端

                aliveCount++;
            }

            if (aliveCount > 0)
            {
                // 有活着的分身 → 运动进程不重来，直接收工
                Projectile.ai[1] += 1f;      // 保持轮换计数，等分身真正消失后下一对角度仍正确
                Projectile.netUpdate = true;
                return;
            }

            // ===== 没有分身 → 才走原来的生成流程 =====
            float startAngleBase = (Projectile.ai[1] % 2f) * MathHelper.Pi - MathHelper.PiOver2;

            Projectile.NewProjectile(
                Projectile.GetSource_OnHit(target),
                Projectile.Center,
                Vector2.Zero,
                shadowType,
                Projectile.damage / 2,
                2f,
                Projectile.owner,
                ai0: uuid,
                ai1: startAngleBase
            );

            Projectile.NewProjectile(
                Projectile.GetSource_OnHit(target),
                Projectile.Center,
                Vector2.Zero,
                shadowType,
                Projectile.damage / 2,
                2f,
                Projectile.owner,
                ai0: uuid,
                ai1: startAngleBase + MathHelper.Pi // 相差 π
            );

            Projectile.ai[1] += 1f;
            Projectile.netUpdate = true; 
        }
    }
}