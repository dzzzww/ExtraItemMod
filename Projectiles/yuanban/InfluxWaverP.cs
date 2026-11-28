using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles.yuanban
{
    public class InfluxWaverP : ModProjectile
    {
        public override string Texture => "ExtraItemMod/Projectiles/yuanban/taijinP";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 90;
            Projectile.height = 90;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;             // 视线检查，防止穿墙
            Projectile.ownerHitCheckDistance = 300f;//1f=0.625格
            Projectile.usesOwnerMeleeHitCD = true;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.localAI[0]++;                     // 当前存活帧
            if (Projectile.localAI[0] >= Projectile.ai[1]) // 动画时间结束则销毁
            {
                Projectile.Kill();
                return;
            }

            Player player = Main.player[Projectile.owner];
            float progress = Projectile.localAI[0] / Projectile.ai[1]; // 挥砍进度 0→1
            float direction = Projectile.ai[0];                        // 挥砍方向

            // 原版断钢剑旋转公式
            float baseRot = Projectile.velocity.ToRotation();
            float swingArc = MathHelper.Pi * direction * progress;      // 总弧度 180°
            float initialOffset = direction * MathHelper.Pi;            // 初始180°偏移，让剑尖朝外
            Projectile.rotation = swingArc + baseRot + initialOffset + player.fullRotation;

            // 位置锁定在玩家手上
            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter) - Projectile.velocity;

            // 缩放动画
            float scaleAdder = 1f;
            float scaleMulti = 0.75f;     // 断钢剑标准值
            Projectile.scale = (scaleAdder + progress * scaleMulti) * Projectile.ai[2];

            // 附魔视觉效果
            for (float i = -MathHelper.PiOver4; i <= MathHelper.PiOver4; i += MathHelper.PiOver2)
            {
                Rectangle rect = Utils.CenteredRectangle(
                    Projectile.Center + (Projectile.rotation + i).ToRotationVector2() * 70f * Projectile.scale,
                    new Vector2(60f * Projectile.scale, 60f * Projectile.scale)
                );
                Projectile.EmitEnchantmentVisualsAt(rect.TopLeft(), rect.Width, rect.Height);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float coneLength = 94f * Projectile.scale;
            float collisionRotation = MathHelper.Pi * 2f / 25f * Projectile.ai[0];
            float maxAngle = MathHelper.PiOver4;
            float coneRot = Projectile.rotation + collisionRotation;

            if (targetHitbox.IntersectsConeSlowMoreAccurate(Projectile.Center, coneLength, coneRot, maxAngle))
                return true;

            float back = Utils.Remap(Projectile.localAI[0], Projectile.ai[1] * 0.3f, Projectile.ai[1] * 0.5f, 1f, 0f);
            if (back > 0f)
            {
                float coneRot2 = coneRot - MathHelper.PiOver4 * Projectile.ai[0] * back;
                if (targetHitbox.IntersectsConeSlowMoreAccurate(Projectile.Center, coneLength, coneRot2, maxAngle))
                    return true;
            }
            return false;
        }

        public override void CutTiles()
        {
            Vector2 start = (Projectile.rotation - MathHelper.PiOver4).ToRotationVector2() * 60f * Projectile.scale;
            Vector2 end = (Projectile.rotation + MathHelper.PiOver4).ToRotationVector2() * 60f * Projectile.scale;
            Utils.PlotTileLine(Projectile.Center + start, Projectile.Center + end, 60f * Projectile.scale, DelegateMethods.CutTiles);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // 淡白蓝色粒子
            ParticleOrchestrator.RequestParticleSpawn(clientOnly: false, ParticleOrchestraType.ShimmerBlock,
                new ParticleOrchestraSettings { PositionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox) },
                Projectile.owner);
            hit.HitDirection = (Main.player[Projectile.owner].Center.X < target.Center.X) ? 1 : (-1);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            ParticleOrchestrator.RequestParticleSpawn(clientOnly: false, ParticleOrchestraType.ShimmerBlock,
                new ParticleOrchestraSettings { PositionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox) },
                Projectile.owner);
            info.HitDirection = (Main.player[Projectile.owner].Center.X < target.Center.X) ? 1 : (-1);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 position = Projectile.Center - Main.screenPosition;
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle sourceRectangle = texture.Frame(1, 4);
            Vector2 origin = sourceRectangle.Size() / 2f;
            float scale = Projectile.scale * 1.15f;
            SpriteEffects spriteEffects = Projectile.ai[0] >= 0f ? SpriteEffects.None : SpriteEffects.FlipVertically;

            float percentageOfLife = Projectile.localAI[0] / Projectile.ai[1];
            float lerpTime = Utils.Remap(percentageOfLife, 0f, 0.6f, 0f, 1f) * Utils.Remap(percentageOfLife, 0.6f, 1f, 1f, 0f);
            float lightingColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates()).ToVector3().Length() / (float)Math.Sqrt(3.0);
            lightingColor = Utils.Remap(lightingColor, 0.2f, 1f, 0f, 1f);

            float alpha = 0.4f;

            Color backDarkColor = new Color(120, 230, 255);
            Color middleMediumColor = new Color(180, 250, 255);
            Color frontLightColor = new Color(220, 245, 250);

            Color whiteTimesLerpTime = Color.White * lerpTime * 0.5f;
            whiteTimesLerpTime.A = (byte)(whiteTimesLerpTime.A * (1f - lightingColor));
            Color faintLightingColor = whiteTimesLerpTime * lightingColor * 0.5f;
            faintLightingColor.G = (byte)(faintLightingColor.G * lightingColor);
            faintLightingColor.B = (byte)(faintLightingColor.R * (0.25f + lightingColor * 0.75f));

            Main.EntitySpriteDraw(texture, position, sourceRectangle, backDarkColor * lightingColor * lerpTime * alpha, Projectile.rotation + Projectile.ai[0] * MathHelper.PiOver4 * -1f * (1f - percentageOfLife), origin, scale, spriteEffects, 0f);
            Main.EntitySpriteDraw(texture, position, sourceRectangle, faintLightingColor * 0.15f * alpha, Projectile.rotation + Projectile.ai[0] * 0.01f, origin, scale, spriteEffects, 0f);
            Main.EntitySpriteDraw(texture, position, sourceRectangle, middleMediumColor * lightingColor * lerpTime * 0.3f * alpha, Projectile.rotation, origin, scale, spriteEffects, 0f);
            Main.EntitySpriteDraw(texture, position, sourceRectangle, frontLightColor * lightingColor * lerpTime * 0.5f * alpha, Projectile.rotation, origin, scale * 0.975f, spriteEffects, 0f);
            Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.6f * lerpTime * alpha, Projectile.rotation + Projectile.ai[0] * 0.01f, origin, scale, spriteEffects, 0f);
            Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.5f * lerpTime * alpha, Projectile.rotation + Projectile.ai[0] * -0.05f, origin, scale * 0.8f, spriteEffects, 0f);
            Main.EntitySpriteDraw(texture, position, texture.Frame(1, 4, 0, 3), Color.White * 0.4f * lerpTime * alpha, Projectile.rotation + Projectile.ai[0] * -0.1f, origin, scale * 0.6f, spriteEffects, 0f);
            return false;
        }
    }
}
