using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class OrichalcumyoyoProject : ModProjectile
    {
        private int hitCounter = 0;
        private static int angleCounter = 0;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Projectile.type] = 10f;
            // 原版值范围从 3f（木悠悠球）到 16f（奇克悠悠球），默认为 -1f。保留 -1 将使时间无限。
            // 原版值范围从 130f（木悠悠球）到 400f（泰拉悠悠球），默认为 200f。
            ProjectileID.Sets.YoyosMaximumRange[Projectile.type] = 260f;
            // YoyosTopSpeed 是悠悠球弹幕的最高速度。
            // 原版值范围从 9f（木悠悠球）到 17.5f（泰拉悠悠球），默认为 10f。
            ProjectileID.Sets.YoyosTopSpeed[Projectile.type] = 15f;
        }
        public override void AI()
        {
           //r,g,b
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;//无限穿透
            Projectile.scale = 1f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            hitCounter++;
            if (hitCounter >= 3)
            {
                hitCounter = 0;
                Player player = Main.player[Projectile.owner];
                float angleDegrees = angleCounter * 60f;
                angleCounter = (angleCounter + 1) % 6;
                float angleRadians = MathHelper.ToRadians(angleDegrees);
                Vector2 shootDir = new Vector2((float)System.Math.Cos(angleRadians), (float)System.Math.Sin(angleRadians));
                shootDir.Normalize();
                // 衍生弹幕速度（可调整）
                float shootSpeed = 7f;
                Projectile.NewProjectile(
                 Projectile.GetSource_OnHit(target),
                 Projectile.Center,               // 从悠悠球位置发射
                 shootDir * shootSpeed,
                 ModContent.ProjectileType<OrichalcumyoyoProjectShadow>(),
                 Projectile.damage/2 ,           // 伤害为原伤害的一半
                 2f,
                 Projectile.owner
             );
            }
        }
    }
}
