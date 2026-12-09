using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles.yuanban
{
    public class FlyingKnifeP : ModProjectile
    {
        private const int TRAIL_LENGTH = 5;          // 让拖尾更紧凑
        private const float TRAIL_ALPHA = 0.8f;      // 拖尾整体透明度
        private const float TRAIL_SCALE_DROP = 0.4f; // 让拖尾缩小的速度变慢，显得更扎实

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = TRAIL_LENGTH;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.aiStyle = -1; // 禁用原版AI，使用自定义
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1; // 无限穿透
            Projectile.timeLeft = 3600;
            Projectile.tileCollide = true; // 原版是撞墙反弹的
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.localAI[1] += 0.05f;

            //鼠标操控
            if (Projectile.owner == Main.myPlayer && Projectile.ai[0] <= 0f)
            {
                if (player.channel && player.HeldItem.type == ItemID.FlyingKnife)
                {
                    float maxSpeed = 30f; // 原版飞刀最大速度

                    Vector2 projCenter = Projectile.Center;
                    Vector2 pointPosition = Main.MouseWorld;
                    player.LimitPointToPlayerReachableArea(ref pointPosition);

                    Vector2 toMouse = pointPosition - projCenter;
                    float distance = toMouse.Length();

                    // 撞墙后的失控恢复期：-10 到 0，每帧 +1
                    if (Projectile.ai[0] < 0f)
                        Projectile.ai[0] += 1f;

                    // 鼠标贴脸;原地加速，并进入失控状态
                    if (distance < 75f)
                    {
                        if (Projectile.velocity.Length() < maxSpeed)
                        {
                            Projectile.velocity *= 1.1f;
                            if (Projectile.velocity.Length() > maxSpeed)
                            {
                                Projectile.velocity.Normalize();
                                Projectile.velocity *= maxSpeed;
                            }
                        }

                        if (Projectile.ai[0] == 0f)
                            Projectile.ai[0] = -10f;
                    }
                    // 距离 > 最大速度：1/5 插值平滑转向
                    else if (distance > maxSpeed)
                    {
                        toMouse.Normalize();
                        toMouse *= maxSpeed;
                        Projectile.velocity = (Projectile.velocity * 4f + toMouse) / 5f;
                        Projectile.netUpdate = true;
                    }
                    // 距离 <= 最大速度：直接设置速度
                    else
                    {
                        Projectile.velocity = toMouse;
                        Projectile.netUpdate = true;
                    }
                }
                // 松手或切换物品 -> 进入回旋阶段
                else if (Projectile.ai[0] <= 0f)
                {
                    Projectile.netUpdate = true;
                    Projectile.ai[0] = 1f; // 标记为回旋状态
                }
            }

            //阶段 B：回旋
            Projectile.localAI[0] += 1f;

            if (Projectile.ai[0] > 0f)
            {
                // 松手 15 帧后：穿墙，并以 5/6 的权重追踪玩家
                if (Projectile.localAI[0] > 15f)
                {
                    Projectile.tileCollide = false;

                    Vector2 toPlayer = player.Center - Projectile.Center;

                    if (toPlayer.Length() < 20f)
                    {
                        Projectile.Kill();
                        return;
                    }

                    toPlayer.Normalize();
                    toPlayer *= 45f; // 追踪速度
                    Projectile.velocity = (Projectile.velocity * 2f + toPlayer) / 3f;
                }
            }

            // 原版旋转逻辑
            if (Projectile.ai[0] < 0f || (Projectile.velocity.X == 0f && Projectile.velocity.Y == 0f))
            {
                // 失控/静止时：自旋
                Projectile.rotation += 0.3f;
            }
            else if (Projectile.ai[0] > 0f)
            {
                // 回旋时：按朝向自旋
                Projectile.rotation += 0.3f * (float)Projectile.direction;
            }
            else
            {
                // 正常飞行时：刀尖指向速度方向
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            //防丢刀
            if (Vector2.Distance(Projectile.Center, player.Center) > 2000f)
            {
                Projectile.Kill();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle sourceRect = texture.Frame();
            Vector2 origin = sourceRect.Size() / 2f;

            SpriteEffects effects = Projectile.direction == -1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;
            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                    continue;
                float ratio = 1f - (float)i / Projectile.oldPos.Length;
                Color trailColor = lightColor * (ratio * TRAIL_ALPHA);
                Vector2 drawPos = Projectile.oldPos[i]
                                  + new Vector2(Projectile.width, Projectile.height) / 2f
                                  - Main.screenPosition;

                float trailScale = Projectile.scale * MathHelper.Lerp(1f - TRAIL_SCALE_DROP, 1f, ratio);

                // 绘制
                Main.EntitySpriteDraw(texture, drawPos, sourceRect, trailColor,
                    Projectile.oldRot[i], origin, trailScale, effects, 0f);
            }
            Color drawColor = lightColor * (1f - Projectile.alpha / 255f);
            Main.EntitySpriteDraw(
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
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[0] <= 0f)
            {
                Projectile.ai[0] = -10f;
            }

            // 完全反弹（速度取反，不衰减）
            if (Projectile.velocity.X != oldVelocity.X && Math.Abs(oldVelocity.X) > 0f)
            {
                Projectile.velocity.X = oldVelocity.X * -1f;
            }

            if (Projectile.velocity.Y != oldVelocity.Y && Math.Abs(oldVelocity.Y) > 0f)
            {
                Projectile.velocity.Y = oldVelocity.Y * -1f;
            }

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // 获取当前弹幕的运动方向作为喷洒基础方向
            Vector2 baseDirection = Projectile.velocity;
            if (baseDirection == Vector2.Zero)
                baseDirection = Vector2.UnitX; // 防止速度为0导致粒子原地不动

            baseDirection.Normalize();

            // 循环生成粒子
            for (int i = 0; i < 14; i++)
            {
                // 决定是紫色还是粉色
                int dustType = Main.rand.NextBool() ? DustID.PinkTorch : DustID.PurpleTorch;
                // 计算粒子生成的位置
                Vector2 spawnPos = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 2f, Projectile.height / 2f);
                // 计算喷洒速度
                float randomAngle = MathHelper.ToRadians(Main.rand.NextFloat(-45f, 45f));
                Vector2 sprayVelocity = baseDirection.RotatedBy(randomAngle) * Main.rand.NextFloat(4f, 10f);
                // 生成粒子
                Dust dust = Dust.NewDustPerfect(spawnPos, dustType, sprayVelocity, 100, default, Main.rand.NextFloat(1f, 1.7f));
                dust.noGravity = true; // 关闭重力，让粒子飘散
                dust.fadeIn = 0.2f;    // 稍微加一点淡入效果
            }
        }
    }
}