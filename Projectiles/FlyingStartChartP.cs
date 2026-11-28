using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace ExtraItemMod.Projectiles
{
    internal class FlyingStartChartP:ModProjectile
    {
        public override string Texture => "ExtraItemMod/Content/Items/Weapons/FlyingStartChart";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;               // 可以多次命中
            Projectile.tileCollide = true;           // 碰到物块会触发返回
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;  // 每个敌人单独免疫计时
            Projectile.localNPCHitCooldown = 10;     // 同一敌人 10 帧内只伤一次
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }
            Lighting.AddLight(Projectile.Center, 0.8f, 0.56f, 0.08f);
            Projectile.rotation += 0.3f;
            if (Projectile.ai[0] == 0f)
            {
                Projectile.ai[1]++;
                if (Projectile.ai[1] > 38f)
                {
                    Projectile.ai[0] = 1f;
                }
            }
            else
            {
                Vector2 toPlayer = player.Center - Projectile.Center;//计算与玩家中心的距离向量
                if (toPlayer.Length() < 40f)
                {
                    Projectile.Kill();
                    return;
                }
                toPlayer.Normalize();
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, toPlayer * 32f, 0.5f);
                // 返回途中无视物块，直接飞回手里
                Projectile.tileCollide = false;
            }
            Projectile.timeLeft = 2;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            // 飞出阶段碰到物块 → 开始返回（不销毁）
            if (Projectile.ai[0] == 0f)
            {
                Projectile.ai[0] = 1f;
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 240); // 4秒 = 240帧
        }
    }
}

