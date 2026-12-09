using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class OrichalcumStaffP : ModProjectile
    {
        private const int FRAME_COUNT = 3;
        private const int ANIM_SPEED = 5;        // 每帧停留
        private const int TRAIL_LENGTH = 3;
        private const float TRAIL_ALPHA = 0.8f; // 残影整体透明度
        private const float TRAIL_SCALE_DROP = 0.6f; // 越往后缩得越小

        private static readonly Color TintColor = new Color(255, 210, 235);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = FRAME_COUNT;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = TRAIL_LENGTH;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2; // 2 = 同时记录位置和旋转
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.scale = 1f;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 1f;
            Projectile.timeLeft = 300;
            Projectile.penetrate = 1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
        }

        public override void AI()
        {
            if (Projectile.velocity.LengthSquared() > 0.01f)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
            }

            Projectile.frameCounter++;
            if (Projectile.frameCounter >= ANIM_SPEED)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= FRAME_COUNT)
                    Projectile.frame = 0;
            }

            Lighting.AddLight(Projectile.Center, new Color(255, 170, 220).ToVector3());
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
            for (int i = 0; i < 8; i++)
            {
                Vector2 vel = Vector2.UnitY.RotatedByRandom(MathHelper.TwoPi) * Main.rand.NextFloat(1f, 3f);
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PinkTorch, vel, 0, TintColor, 1.4f);
                d.noGravity = true;
                d.noLight = true;
            }
            Projectile.Kill();
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
            for (int i = 0; i < 10; i++)
            {
                Vector2 vel = Vector2.UnitY.RotatedByRandom(MathHelper.TwoPi) * Main.rand.NextFloat(2f, 5f);
                Dust d = Dust.NewDustPerfect(target.Center, DustID.PinkTorch, vel, 0, TintColor, 1.6f);
                d.noGravity = true;
                d.noLight = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int frameHeight = texture.Height / FRAME_COUNT;
            Rectangle sourceRect = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = sourceRect.Size() / 2f;
            SpriteEffects effects = Projectile.spriteDirection == -1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;

            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                    continue;

                float ratio = 1f - (float)i / Projectile.oldPos.Length;
                Color trailColor = TintColor * (ratio * TRAIL_ALPHA);

                Vector2 drawPos = Projectile.oldPos[i]
                                  + new Vector2(Projectile.width, Projectile.height) / 2f
                                  - Main.screenPosition;

                float trailScale = Projectile.scale
                                   * MathHelper.Lerp(1f - TRAIL_SCALE_DROP, 1f, ratio);

                Main.spriteBatch.Draw(texture, drawPos, sourceRect, trailColor,
                    Projectile.oldRot[i], origin, trailScale, effects, 0f);
            }

            Color drawColor = TintColor * (1f - Projectile.alpha / 255f);
            Main.spriteBatch.Draw(
                texture,
                Projectile.Center - Main.screenPosition,
                sourceRect,
                drawColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                effects,
                0f);

            return false;
        }
    }
}