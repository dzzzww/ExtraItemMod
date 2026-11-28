using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class OrichalcumyoyoProjectShadow : ModProjectile
    {
        // 三帧动画参数
        private const int FRAME_COUNT = 3;
        private const int FRAME_SPEED = 6; // 每6帧切换一帧

        public override void SetStaticDefaults()
        {
            // 设置总帧数（必须在 SetStaticDefaults 中）
            Main.projFrames[Projectile.type] = FRAME_COUNT;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 4;           // 无限穿透
            Projectile.tileCollide = false;       // 不碰撞物块（可穿透）
            Projectile.timeLeft = 90;            // 2秒后自动消失（可调整）
            Projectile.scale = 1f;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;  // 防止同一帧多次命中
            Projectile.extraUpdates = 1;          // 提高飞行平滑度
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            // ---- 三帧动画循环 ----
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= FRAME_SPEED)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= FRAME_COUNT)
                    Projectile.frame = 0;
            }
            // ---- 方向旋转：让弹幕朝向飞行方向 ----
            Projectile.rotation = Projectile.velocity.ToRotation();
            Vector2 velocity = Projectile.velocity;
            if (velocity != Vector2.Zero)
            {
                // 计算垂直于速度方向的单位向量（顺时针旋转90度）
                Vector2 perpendicular = new Vector2(velocity.Y, -velocity.X);
                perpendicular.Normalize();
                // 施加一个持续的加速度（例如 0.15f 像素/帧²）
                float forceStrength = 0.5f; // 可调整
                Projectile.velocity += perpendicular * forceStrength;
            }
            // ---- 发光效果（淡金色，山铜主题） ----
            Lighting.AddLight(Projectile.Center, 0.9f, 0.2f, 0.9f);//ps的rpb值除以255
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int totalFrames = Main.projFrames[Projectile.type];
            Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / totalFrames / 2f);
            SpriteEffects effects = SpriteEffects.None;

            // 绘制拖尾（从旧到新）
            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == Vector2.Zero) continue;

                float alpha = 1f - (float)i / Projectile.oldPos.Length;
                Color color = lightColor * alpha * 0.4f;
                float rot = Projectile.oldRot[i];
                Vector2 drawPos = Projectile.oldPos[i] + new Vector2(Projectile.width / 2f, Projectile.height / 2f) - Main.screenPosition;

                // 获取当前帧的源矩形
                Rectangle sourceRect = texture.Frame(1, totalFrames, 0, Projectile.frame);
                float scale = Projectile.scale * (1f - i / (float)Projectile.oldPos.Length * 0.3f);

                Main.spriteBatch.Draw(
                    texture,
                    drawPos,
                    sourceRect,
                    color,
                    rot,
                    origin,
                    scale,
                    effects,
                    0f
                );
            }

            // 绘制本体
            Color drawColor = lightColor * (1f - Projectile.alpha / 255f);
            Rectangle mainRect = texture.Frame(1, totalFrames, 0, Projectile.frame);

            Main.spriteBatch.Draw(
                texture,
                Projectile.Center - Main.screenPosition,
                mainRect,
                drawColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                effects,
                0f
            );

            return false;
        }
    }
}