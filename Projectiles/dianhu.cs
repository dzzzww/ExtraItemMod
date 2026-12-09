using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    public class dianhu : ModProjectile
    {
        private const int FRAME_COUNT = 7;//动画帧数总数
        private const int HOLD_NORMAL = 5;
        private const int SLOW_DELAY = 60;
        private const float SLOW_RATE = 0.95f;
        private const float MIN_SPEED_RATIO = 0.4f;
        private const float PIERCE_DAMAGE_MULT = 0.75f;
        private const int MAX_PIERCE = 16;
        private const float WALL_SLOW_MULT = 0.35f;
        private const int WALL_ALPHA_ADD = 6;
        private const int WALL_ALPHA_MAX = 255;
        private const int FADE_FRAMES = 30;
        private int tick;
        private int piercedCount;
        private bool penetratedWall;
        private float startSpeed;
        private float minSpeed => startSpeed * MIN_SPEED_RATIO;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = FRAME_COUNT;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.scale = 1f;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 1f;
            Projectile.timeLeft = 180;
            Projectile.penetrate = MAX_PIERCE;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void OnSpawn(IEntitySource source)
        {
            startSpeed = Projectile.velocity.Length();
            if (startSpeed < 0.1f)
            {
                startSpeed = 10f;
                Projectile.velocity = Vector2.UnitX * startSpeed;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
        }
        public override void AI()
        {
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= HOLD_NORMAL)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= FRAME_COUNT)
                    Projectile.frame = 0;
            }

            if (Projectile.velocity.LengthSquared() > 0.01f)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
            }

            tick++;
            if (!penetratedWall && tick > SLOW_DELAY)
            {
                if (Projectile.velocity.Length() > minSpeed)
                    Projectile.velocity *= SLOW_RATE;
            }

            if (penetratedWall && Projectile.alpha < WALL_ALPHA_MAX)
            {
                Projectile.alpha = (int)MathHelper.Clamp(
                    Projectile.alpha + WALL_ALPHA_ADD, 0, WALL_ALPHA_MAX);
            }
            else if (!penetratedWall && Projectile.timeLeft <= FADE_FRAMES)
            {
                float t = 1f - Projectile.timeLeft / (float)FADE_FRAMES;
                Projectile.alpha = 
                    (int)MathHelper.Clamp
                   (MathHelper.Lerp(0, WALL_ALPHA_MAX, t), 0, WALL_ALPHA_MAX);
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (!penetratedWall)
            {
                penetratedWall = true;
                Projectile.tileCollide = false;
                Projectile.friendly = false;
                Projectile.velocity *= WALL_SLOW_MULT;
                Projectile.netUpdate = true;
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 baseDirection = Projectile.velocity;
            if (baseDirection == Vector2.Zero)
                baseDirection = Vector2.UnitX;
            baseDirection.Normalize();

            // 循环生成 12 个粒子
            for (int i = 0; i < 6; i++)
            {
                int dustType = DustID.Electric;
                Color dustColor = new Color(173, 216, 230);
                // 在敌人身体周围随机散开生成
                Vector2 spawnPos = target.Center + Main.rand.NextVector2Circular(target.width / 2f, target.height / 2f);
                // 顺着弹幕飞行的方向偏转
                float randomAngle = MathHelper.ToRadians(Main.rand.NextFloat(-65f, 65f));
                Vector2 sprayVelocity = baseDirection.RotatedBy(randomAngle) * Main.rand.NextFloat(3f, 9f);

                Dust dust = Dust.NewDustPerfect(spawnPos, dustType, sprayVelocity, 100, dustColor, Main.rand.NextFloat(1f, 1.5f));
                dust.noGravity = true;
                dust.velocity *= 0.85f;
            }

            // 原有的穿透逻辑
            piercedCount++;
            if (piercedCount >= MAX_PIERCE)
            {
                Projectile.Kill();
                return;
            }
            int newDamage = (int)(Projectile.damage * PIERCE_DAMAGE_MULT);
            if (newDamage < 1) newDamage = 1;
            Projectile.damage = newDamage;
        }
        public override bool? CanDamage()
        {
            if (penetratedWall) return false;
            return null;
        }
    }
}