using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ExtraItemMod.Content.Items.Weapons;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.Common.PublicTools.Tailing;
using ExtraItemMod.Projectiles;

namespace ExtraItemMod.Projectiles
{
    public class GramSwordP : ModProjectile
    {
        private bool swingUpwards;//记录从下往上
        private ref float InitialAngle => ref Projectile.ai[1]; // 瞄准的角度（带约束）
        private ref float Progress => ref Projectile.localAI[1]; // 剑相对于初始角度的位置
        private ref float Size => ref Projectile.localAI[2];     // 剑的大小
        private const float SWINGRANGE = 1.33f * (float)Math.PI; // 一次挥砍攻击覆盖的角度2f=360度
        private const float FIRSTHALFSWING = 0.35f; // 在达到目标角度之前，挥砍发生了多少（相对于 swingRange）越小越贴近玩家中心y轴，顺时针增加
        public override string Texture => "ExtraItemMod/Content/Items/Weapons/GramSword";
        private Player Owner => Main.player[Projectile.owner];
        // 用于单阶段挥砍的计时器（使用 ai[2] 可自动网络同步）
        private ref float Timer => ref Projectile.ai[2];
        public override void SetStaticDefaults()//配置模组内容（如物品、NPC、弹幕等）全局静态属性
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10; // 记录最近帧
            ProjectileID.Sets.TrailingMode[Type] = 0;      // 0 = 不旋转旧位置
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 132;
            Projectile.height = 132;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 10000;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
        }
        public override void OnSpawn(IEntitySource source)
        {
            // 读取武器传来的奇偶标志：0为正常，1为反向
            swingUpwards = Projectile.ai[0] == 1f;
            //确定玩家朝向
            Projectile.spriteDirection = Main.MouseWorld.X > Owner.MountedCenter.X ? 1 : -1;
            //计算鼠标方向（瞄准方向）
            float targetAngle = (Main.MouseWorld - Owner.MountedCenter).ToRotation();
            if (Projectile.spriteDirection == 1)
            {
                // 然而，我们限制可能方向的幅度，这样它看起来不会太荒谬
                targetAngle = MathHelper.Clamp(targetAngle, (float)-Math.PI * 1 / 3, (float)Math.PI * 1 / 6);
            }
            else
            {
                // 朝右时，限制在 -60° 到 30°
                // 朝左时，限制在 150° 到 240°
                if (targetAngle < 0)
                {
                    targetAngle += 2 * (float)Math.PI; // 这使得范围连续，以便于操作
                }
                targetAngle = MathHelper.Clamp(targetAngle, (float)Math.PI * 5 / 6, (float)Math.PI * 4 / 3);
            }
            InitialAngle = targetAngle - FIRSTHALFSWING * SWINGRANGE * Projectile.spriteDirection; //限制范围
            if (swingUpwards)
            {
                // 从下方起始：将起始角度设在瞄准方向的另一侧，并偏移到下方
                // 例如：通常正常挥砍起始在瞄准方向后上方，反向则在瞄准方向前下方
                InitialAngle = targetAngle + FIRSTHALFSWING * SWINGRANGE * Projectile.spriteDirection;
            }
            else
            {
                InitialAngle = targetAngle - FIRSTHALFSWING * SWINGRANGE * Projectile.spriteDirection;
            }
        }
        //同步多人游戏弹幕方向，下面SendExtraAI与ReceiveExtraAI同步配套出现
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((sbyte)Projectile.spriteDirection);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.spriteDirection = reader.ReadSByte();
        }

        public override void AI()
        {
            // 记录剑尖的世界坐标
            Vector2 swordTip = Projectile.Center + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length()* 0.67f* Projectile.scale);
            if (trailPositions.Count == 0 ||
               Vector2.DistanceSquared(trailPositions[trailPositions.Count - 1], swordTip) > 1f)
            {
                trailPositions.Add(swordTip);
            }

            // 只保留最近 N 个位置
            int maxTrail = 14;
            while (trailPositions.Count > maxTrail)
                trailPositions.RemoveAt(0);
            // 保持玩家使用动画，防止切换物品
            Owner.itemAnimation = 2;
            Owner.itemTime = 2;
            // 玩家死亡或被控制时销毁
            if (!Owner.active || Owner.dead || Owner.noItems || Owner.CCed)
            {
                Projectile.Kill();
                return;
            }

            // 计时器递增
            Timer++;

            // 计算挥砍总时间（受近战攻速影响）
            //totalTime越长，动画时间越长
            float totalTime = 22f / Owner.GetTotalAttackSpeed(Projectile.DamageType);
            // 进度从 0 到 1
            float progress = MathHelper.Clamp(Timer / totalTime, 0f, 1f);
            Progress = MathHelper.SmoothStep(0, SWINGRANGE, progress);
            float sizeMultiplier;
            if (progress <= 0.5f)
            {
                float t = progress / 0.5f; // 0到1
                sizeMultiplier = MathHelper.Lerp(1f, 1.4f, t);
            }
            else
            {
                float t = (progress - 0.5f) / 0.5f;
                sizeMultiplier = MathHelper.Lerp(1.4f, 1f, t);
            }
            // 应用到 Size（或直接设置 Projectile.scale）
            Size = sizeMultiplier;//剑的尺寸发生变化，越靠近中间越大，越靠近两端越小
            // 更新剑的位置和旋转
            SetSwordPosition();
            SpawnSwingSparkles(progress);
            // 挥砍结束后销毁弹幕
            if (Timer >= totalTime)
            {
                Projectile.Kill();
            }
        }
        //粒子
        private void SpawnSwingSparkles(float progress)
        {
            if (Main.dedServ)
                return;
            // 剑身方向与长度，和 AI 里算 swordTip 的方式保持一致
            Vector2 bladeDir = Projectile.rotation.ToRotationVector2();
            float bladeLen = Projectile.Size.Length() * 0.67f * Projectile.scale;
            // 中段角速度最快 → 粒子最密；起手和收尾零星几粒
            float speedFactor = 1f - MathF.Abs(progress - 0.5f) * 2f;   // 0 → 1 → 0
            float chance = 0.30f + 0.55f * speedFactor;
            if (Main.rand.NextFloat() > chance)
                return;
            // 高攻速下也别铺满屏，一次最多两粒
            int count = Main.rand.Next(4) == 0 ? 2 : 1;
            for (int i = 0; i < count; i++)
            {
                // 沿剑身取点，0.35 之外避开手部
                float along = Main.rand.NextFloat(0.35f, 1f);
                Vector2 pos = Projectile.Center + bladeDir * (bladeLen * along);
                // 垂直剑身散开一点，别压成一条直线
                pos += bladeDir.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-6f, 6f);
                // 带一点挥出的惯性 + 随机扩散
                Vector2 vel = bladeDir * Main.rand.NextFloat(0.6f, 2.2f)
                            + Main.rand.NextVector2Circular(1f, 1f);
                Dust d = Dust.NewDustPerfect(
                    pos,
                    DustID.SilverFlame,                                 
                    vel,
                    0,
                    new Color(160, 255, 240),                        // 青白，和拖尾 (10,75,75) 同色系
                    Main.rand.NextFloat(1f, 2.3f)); //粒子的大小变动范围
                d.noGravity = true;
                d.fadeIn = 0.8f;    // 淡入，出现更柔和
            }
        }
        private List<Vector2> trailPositions = new List<Vector2>();
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 origin;
            float rotationOffset;
            SpriteEffects effects;

            if (Projectile.spriteDirection > 0)
            {
                origin = new Vector2(0, Projectile.height);
                rotationOffset = MathHelper.ToRadians(45f);
                effects = SpriteEffects.None;
            }
            else
            {
                origin = new Vector2(Projectile.width, Projectile.height);
                rotationOffset = MathHelper.ToRadians(135f);
                effects = SpriteEffects.FlipHorizontally;
            }
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Texture2D tailTex = ModContent.Request<Texture2D>(
              "ExtraItemMod/Common/PublicTools/Tailing/CoolTail").Value;

            CoolTail.DrawTail(
                trailPositions,
                tailTex,
                Vector2.Zero,               // 不再需要 drawOrigin，因为位置已经是剑尖坐标
                new Color(10, 75, 75),
                Color.Transparent,
                76f,
                true,
                 1f,
                1.8f);
            Main.spriteBatch.Draw(
                texture,
                Projectile.Center - Main.screenPosition,         // 世界坐标
                default,
                lightColor * Projectile.Opacity,
                Projectile.rotation + rotationOffset,
                origin,
                Projectile.scale,
                effects,
                0f);

            return false;
        }
        //刀光绘制
        //下面三段可复用
        // 找到剑的起点和终点，并使用线段碰撞器检查与敌人的碰撞
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 start = Owner.MountedCenter;
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * ((Projectile.Size.Length()) * Projectile.scale);
            float collisionPoint = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, 15f * Projectile.scale, ref collisionPoint);
        }
        // 为物块进行类似的碰撞检查
        public override void CutTiles()
        {
            Vector2 start = Owner.MountedCenter;
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);
            Utils.PlotTileLine(start, end, 15 * Projectile.scale, DelegateMethods.CutTiles);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            // 使击退方向远离玩家
            modifiers.HitDirectionOverride = target.position.X > Owner.MountedCenter.X ? 1 : -1;
        }
        private const float HIT_SPARK_BASE_SCALE = 2f;  // 基础尺寸（普通粒子是 1f~2.3f，这里取中上位）       
        private const float HIT_SPARK_ALONG = 0.95f;      // 落在剑身哪个位置：0 = 手，1 = 剑尖
        private bool hitSparkSpawned;   // 本次挥砍是否已经出过命中粒子
        private void SpawnHitSpark()
        {
            if (Main.dedServ)
                return;
            // 剑身方向与长度，和大剑里其他计算保持一致
            Vector2 bladeDir = Projectile.rotation.ToRotationVector2();
            float bladeLen = Projectile.Size.Length() * 0.67f * Projectile.scale;
            // 落点：剑身上
            Vector2 pos = Projectile.Center + bladeDir * (bladeLen * HIT_SPARK_ALONG);
            // 速度很小，让它“炸在原地”而不是飞出去
            Vector2 vel = bladeDir * 0.8f + Main.rand.NextVector2Circular(0.6f, 0.6f);
            Dust d = Dust.NewDustPerfect(
                pos,
                DustID.SilverFlame,                              // 和挥舞粒子同一材质
                vel,
                0,
                new Color(190, 255, 245),                        // 比挥舞粒子更亮一档，突出“打中了”
                HIT_SPARK_BASE_SCALE * 2.5f);        
            d.noGravity = true;
            d.fadeIn = 0.6f;
            d.velocity *= 0.5f;   
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            hitSparkSpawned = false;
            if (!hitSparkSpawned)
            {
                hitSparkSpawned = true;
                SpawnHitSpark();
            }
            if (!Projectile.active || target.active == false)
                return;
            Vector2 rectCenter = target.Center;
            int direction = Projectile.spriteDirection; 
            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                rectCenter,
                Vector2.Zero,
                ModContent.ProjectileType<GSPHit>(),
                Projectile.damage/3,
                Projectile.knockBack/5,
                Projectile.owner,
                ai0: direction);
        }
        // 用于轻松设置弹幕和手臂位置的函数
        public void SetSwordPosition()
        {
            // 设置弹幕旋转
            Projectile.rotation = InitialAngle + Projectile.spriteDirection * (swingUpwards ? -Progress : Progress);
            // Set composite arm 允许你独立设置手臂的旋转以及前臂和后臂的伸展
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.ToRadians(90f)); // 设置手臂位置（90度偏移，因为手臂初始是下垂的）
            Vector2 armPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, Projectile.rotation - (float)Math.PI / 2); // 获取手的位置
            // 为重力反转调整位置。
            if (Owner.gravDir == -1f)
            {
                Projectile.rotation = 0f - Projectile.rotation;
                armPosition.Y = Owner.Bottom.Y + (Owner.position.Y - armPosition.Y);
            }
            armPosition.Y += Owner.gfxOffY;
            Projectile.Center = armPosition; // 将弹幕设置到手臂位置
            Projectile.scale = Size * 1.2f * Owner.GetAdjustedItemScale(Owner.HeldItem); // 略微放大弹幕，并且也考虑近战尺寸修饰符

            Owner.heldProj = Projectile.whoAmI; // 将手持弹幕设置为此弹幕
        }

    }
}