using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class AshWindP : ModProjectile
    {
        private const float TurnSpeed = 0.6f;   // 转向灵敏度（越大越跟手）
        private const float MinSpeed = 6f;      // 追踪时最低速度
        private const float MaxSpeed = 13f;     // 追踪时最高速度
        private const float StopRadius = 18f;   // 进入该范围开始刹车
        private const float ParkRadius = 4f;    // 进入该范围视为与鼠标重合，停驻

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            Projectile.width = 76;
            Projectile.height = 76;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 25;
            base.SetDefaults();
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }

            // 松手 / 施法结束 → 消失（只由拥有者判断，Kill 会自动同步）
            if (Projectile.owner == Main.myPlayer &&
                owner.itemAnimation <= 0 && !owner.controlUseItem)
            {
                Projectile.Kill();
                return;
            }

            // ===== 移动：只有拥有者根据本机鼠标控制 =====
            //     其他玩家的鼠标坐标不同，若各自计算会不同步 → 只让拥有者决定
            if (Projectile.owner == Main.myPlayer)
            {
                Vector2 mouse = Main.MouseWorld;
                Vector2 toMouse = mouse - Projectile.Center;
                float dist = toMouse.Length();

                if (dist > StopRadius)
                {
                    float currentAngle = Projectile.velocity.ToRotation();
                    float desiredAngle = toMouse.ToRotation();
                    float diff = MathHelper.WrapAngle(desiredAngle - currentAngle);
                    float newAngle = currentAngle + MathHelper.Clamp(diff, -TurnSpeed, TurnSpeed);

                    float speed = MathHelper.Clamp(Projectile.velocity.Length() + 0.15f, MinSpeed, MaxSpeed);
                    Projectile.velocity = newAngle.ToRotationVector2() * speed;
                }
                else if (dist > ParkRadius)
                {
                    // 靠近鼠标 → 刹车（不再有最低速度下限，才停得住）
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Vector2.Zero, 0.12f);
                }
                else
                {
                    // 与鼠标重合 → 停驻；鼠标再次移动时会自动重新追踪
                    Projectile.Center = mouse;
                    Projectile.velocity = Vector2.Zero;
                }

                // 把位置/速度同步给其他玩家
                Projectile.netUpdate = true;
            }
            Projectile.rotation += 0.18f;

            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }

            if (Main.rand.NextBool(3))
            {
                int d = Dust.NewDust(Projectile.Center - new Vector2(10, 10), 20, 20,
                    DustID.Torch, 0f, 0f, 0, default, 1.1f);
                Main.dust[d].noGravity = true;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 240);   // 4 秒
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            // 反弹只在拥有者端做，其他玩家通过同步跟随
            if (Projectile.owner == Main.myPlayer)
            {
                if (Projectile.velocity.X != oldVelocity.X)
                    Projectile.velocity.X = -oldVelocity.X;
                if (Projectile.velocity.Y != oldVelocity.Y)
                    Projectile.velocity.Y = -oldVelocity.Y;
                Projectile.netUpdate = true;
            }
            return false;
        }
    }
}