using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class guyoyoProjectShadow : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // 设置拖尾缓存长度：0.3秒 = 18帧（60fps）
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 18;
            // 设置拖尾模式：0 = 不旋转旧位置，1 = 根据速度旋转旧位置
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;          // 命中一个敌人后消失
            Projectile.timeLeft = 150;       
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 35;
        }

        public override void AI()
        {
            // 缓慢旋转，增加视觉效果
            Projectile.rotation += 0.1f;

            // 寻找最近的敌人
            NPC target = FindNearestNPC(500f);
            if (target != null)
            {
                Vector2 toTarget = target.Center - Projectile.Center;
                toTarget.Normalize();
                float speed = 4f;               // 追踪速度（缓慢）
                float turnFactor = 0.05f;       // 转向平滑度（越小越平滑）
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, toTarget * speed, turnFactor);
            }
            // 如果没有敌人，保持当前速度或缓慢减速
            else
            {
                Projectile.velocity *= 1.01f;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;

            // 循环绘制旧位置，从最旧到最新
            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == Vector2.Zero) break;

                // 计算残影透明度：越旧越淡
                float progress = 1f - (float)i / Projectile.oldPos.Length;
                Color drawColor = new Color(150, 200, 255) * progress * 0.5f; // 淡蓝色，半透明

                Vector2 drawPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;

                Main.spriteBatch.Draw(
                    texture,
                    drawPos,
                    null,
                    drawColor,
                    Projectile.rotation,
                    texture.Size() / 2f,
                    Projectile.scale * progress, // 旧位置缩小，形成渐隐
                    SpriteEffects.None,
                    0f
                );
            }

            // 绘制本体
            Vector2 center = Projectile.Center - Main.screenPosition;
            Main.spriteBatch.Draw(
                texture,
                center,
                null,
                Color.White * Projectile.Opacity,
                Projectile.rotation,
                texture.Size() / 2f,
                Projectile.scale,
                SpriteEffects.None,
                0f
            );
            return false; // 阻止默认绘制
        }

        private NPC FindNearestNPC(float maxDistance)
        {
            NPC nearest = null;
            float nearestDistSq = maxDistance * maxDistance;
            foreach (NPC npc in Main.npc)
            {
                if (npc.active && !npc.friendly && npc.lifeMax > 5 && npc.CanBeChasedBy(Projectile))
                {
                    float distSq = Vector2.DistanceSquared(Projectile.Center, npc.Center);
                    if (distSq < nearestDistSq)
                    {
                        nearestDistSq = distSq;
                        nearest = npc;
                    }
                }
            }
            return nearest;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
           
        }
    }
}