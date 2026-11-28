using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    public class jingyoyoProject : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Projectile.type] = 4.5f;
            // 原版值范围从 3f（木悠悠球）到 16f（奇克悠悠球），默认为 -1f。保留 -1 将使时间无限。
            // 原版值范围从 130f（木悠悠球）到 400f（泰拉悠悠球），默认为 200f。
            ProjectileID.Sets.YoyosMaximumRange[Projectile.type] = 165f;
            // YoyosTopSpeed 是悠悠球弹幕的最高速度。
            // 原版值范围从 9f（木悠悠球）到 17.5f（泰拉悠悠球），默认为 10f。
            ProjectileID.Sets.YoyosTopSpeed[Projectile.type] = 11.5f;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;//无限穿透
                                      // Projectile.scale = 1f; //弹幕大小缩放
        }
    }
}
