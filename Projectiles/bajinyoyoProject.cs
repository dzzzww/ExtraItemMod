using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class bajinyoyoProject:ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Projectile.type] = 9.5f;
            // 原版值范围从 3f（木悠悠球）到 16f（奇克悠悠球），默认为 -1f。保留 -1 将使时间无限。
            // 原版值范围从 130f（木悠悠球）到 400f（泰拉悠悠球），默认为 200f。
            ProjectileID.Sets.YoyosMaximumRange[Projectile.type] = 260f;
            // YoyosTopSpeed 是悠悠球弹幕的最高速度。
            // 原版值范围从 9f（木悠悠球）到 17.5f（泰拉悠悠球），默认为 10f。
            ProjectileID.Sets.YoyosTopSpeed[Projectile.type] = 15f;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.8f, 0.56f, 0.08f);
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;//无限穿透
            Projectile.scale = 1f;
        }
        private int hitCount = 0;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            hitCount++;
            if (hitCount >= 3)
            {
                Player player = Main.player[Projectile.owner];
                player.statLife += 1;          
                player.HealEffect(1);          //显示回复字样
                hitCount = 0;                  
            }
        }
    }
}
