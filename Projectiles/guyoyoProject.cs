using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class guyoyoProject:ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Projectile.type] = 8.9f;
            // 原版值范围从 3f（木悠悠球）到 16f（奇克悠悠球），默认为 -1f。保留 -1 将使时间无限。
            // 原版值范围从 130f（木悠悠球）到 400f（泰拉悠悠球），默认为 200f。
            ProjectileID.Sets.YoyosMaximumRange[Projectile.type] = 240f;
            // YoyosTopSpeed 是悠悠球弹幕的最高速度。
            // 原版值范围从 9f（木悠悠球）到 17.5f（泰拉悠悠球），默认为 10f。
            ProjectileID.Sets.YoyosTopSpeed[Projectile.type] = 15f;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;//无限穿透
             Projectile.scale = 1.3f;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.4f, 0.7f, 1.0f);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            bool alreadyExists = false;
            foreach (Projectile proj in Main.ActiveProjectiles)
            {
                if (proj.active && proj.owner == Projectile.owner && proj.type == ModContent.ProjectileType<guyoyoProjectShadow>())
                {
                    alreadyExists = true;
                    break;
                }
            }
            if (!alreadyExists)
            {
                Projectile.NewProjectile(
        Projectile.GetSource_OnHit(target),
        Projectile.Center,
        Vector2.Zero,
        ModContent.ProjectileType<guyoyoProjectShadow>(),
        Projectile.damage / 2,          // 继承悠悠球伤害
        Projectile.knockBack,
        Projectile.owner
                   );
            }  
        }
    }
}
