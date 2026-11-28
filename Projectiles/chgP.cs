using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ExtraItemMod.Content.Dusts;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    public class chgP : ModProjectile
    {
        private const int CUSTOM_DAMAGE = 25;
        private const int CUSTOM_CRIT = 0;
        private const int FRAME_COUNT = 3;
        private const int FRAME_SPEED = 10;

        private Vector2 initialDirection;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = FRAME_COUNT;
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 5;
            Projectile.scale = 3f;          // 放大显示
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 900;
            Projectile.damage = CUSTOM_DAMAGE;
            Projectile.CritChance = CUSTOM_CRIT;
            // 1. 禁用原版的全局静态免疫，防止和别的武器冲突
            Projectile.usesIDStaticNPCImmunity = false;
            // 2. 开启属于这个弹幕自己的本地免疫系统
            Projectile.usesLocalNPCImmunity = true;
            // 3. 设置独立无敌帧的冷却时间：12 帧内同一个敌人不会被这个弹幕再次伤害
            Projectile.localNPCHitCooldown = 40;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Projectile.velocity != Vector2.Zero)
                initialDirection = Projectile.velocity.SafeNormalize(Vector2.Zero);
            else
                initialDirection = Vector2.UnitX * Projectile.spriteDirection;
        }

        public override void AI()
        {
            // 沿初始方向加速
            if (initialDirection != Vector2.Zero)
            {
                float currentSpeed = Projectile.velocity.Length();
                float accel = 0.3f;
                float newSpeed = currentSpeed + accel;
                if (newSpeed > 50f) newSpeed = 50f;
                Projectile.velocity = initialDirection * newSpeed;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();

            // 动画循环
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= FRAME_SPEED)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= FRAME_COUNT)
                    Projectile.frame = 0;
            }

            // 尾部粒子
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.Zero);
            if (dir != Vector2.Zero)
            {
                float tailOffset = Projectile.width * 2f;
                Vector2 tailPos = Projectile.Center - dir * tailOffset;
                if (Main.rand.NextBool(2))
                {
                    Dust dust = Dust.NewDustDirect(
                        tailPos - new Vector2(4, 4),
                        8, 8,
                        ModContent.DustType<chgF>(),
                        dir.X * Main.rand.NextFloat(-0.3f, 0.3f) - dir.X * 0.3f,
                        dir.Y * Main.rand.NextFloat(-0.3f, 0.3f) - dir.Y * 0.3f
                    );
                    dust.noGravity = true;
                    dust.scale = Main.rand.NextFloat(1.5f, 2.5f);//粒子大小范围
                }
            }
            Lighting.AddLight(Projectile.Center, new Vector3(0.2f, 0.8f, 0.2f));
        }

        // ===== 自定义绘制：垂直切割 =====
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            int frameHeight = texture.Height / Main.projFrames[Type];
            Rectangle sourceRect = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 origin = sourceRect.Size() / 2f;
            Main.spriteBatch.Draw(texture, drawPos, sourceRect, lightColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }

        // ===== 命中敌人 =====
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.NPCHit2, Projectile.Center);
            SpawnHitParticles(Projectile.Center);
        }

        // ===== 撞墙 =====
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.NPCHit2, Projectile.Center);
            SpawnHitParticles(Projectile.Center);
            Projectile.Kill();
            return false;
        }

        // ===== 命中粒子 =====
        private void SpawnHitParticles(Vector2 position)
        {
            for (int i = 0; i < 7; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    position - new Vector2(4, 4),
                    8, 8,
                    ModContent.DustType<chgF>(),
                    Main.rand.NextFloat(-3f, 3f),
                    Main.rand.NextFloat(-3f, 3f)
                );
                dust.noGravity = true;
                dust.scale = Main.rand.NextFloat(2f, 4f);
            }
        }
    }
}