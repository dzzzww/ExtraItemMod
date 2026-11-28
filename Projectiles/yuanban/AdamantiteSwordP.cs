using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ExtraItemMod.Content.Items.Weapons;
using ExtraItemMod.Projectiles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.BigProgressBar;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles.yuanban
{
    public class AdamantiteSwordP : ModProjectile
    {
        private bool swingUpwards;//记录从下往上
        private ref float InitialAngle => ref Projectile.ai[1]; // 瞄准的角度（带约束）
        private ref float Progress => ref Projectile.localAI[1]; // 剑相对于初始角度的位置
        private ref float Size => ref Projectile.localAI[2];     // 剑的大小
        private const float SWINGRANGE = 1.33f * (float)Math.PI; // 一次挥砍攻击覆盖的角度2f=360度
        private const float FIRSTHALFSWING = 0.35f; // 在达到目标角度之前，挥砍发生了多少（相对于 swingRange）越小越贴近玩家中心y轴，顺时针增加
        public override string Texture => "Terraria/Images/Item_" + ItemID.AdamantiteSword;
        private Player player;
        private Player Owner => Main.player[Projectile.owner];
        // 用于单阶段挥砍的计时器（使用 ai[2] 可自动网络同步）
        private ref float Timer => ref Projectile.ai[2];
        public override void SetStaticDefaults()//配置模组内容（如物品、NPC、弹幕等）全局静态属性
        {
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 64;
            Projectile.height = 64;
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
            float totalTime = 18f / Owner.GetTotalAttackSpeed(Projectile.DamageType);
            // 进度从 0 到 1
            float progress = MathHelper.Clamp(Timer / totalTime, 0f, 1f);
            Progress = MathHelper.SmoothStep(0, SWINGRANGE, progress);
            float sizeMultiplier;
            if (progress <= 0.5f)
            {
                float t = progress / 0.5f; // 0到1
                sizeMultiplier = MathHelper.Lerp(1.2f, 1.6f, t);
            }
            else
            {
                float t = (progress - 0.5f) / 0.5f;
                sizeMultiplier = MathHelper.Lerp(1.6f, 1.2f, t);
            }

            // 应用到 Size（或直接设置 Projectile.scale）
            Size = sizeMultiplier;//剑的尺寸发生变化，越靠近中间越大，越靠近两端越小
            // 更新剑的位置和旋转
            SetSwordPosition();
            // 挥砍结束后销毁弹幕
            if (Timer >= totalTime)
            {
                Projectile.Kill();
            }
        }
        //只控制在进行挥舞时的动画
        public override bool PreDraw(ref Color lightColor)
        {
            // 根据方向和偏移剑的旋转来计算剑的旋转中心（剑柄）（因为剑在其精灵图中是倾斜的）
            Vector2 origin;// 旋转中心（剑柄在贴图中的位置）
            float rotationOffset; // 贴图默认角度与期望朝向之间的修正角
            SpriteEffects effects;  // 是否水平翻转贴图

            if (Projectile.spriteDirection > 0)//朝右
            {
                origin = new Vector2(0, Projectile.height);
                rotationOffset = MathHelper.ToRadians(45f);
                effects = SpriteEffects.None;
            }
            else//朝左
            {
                origin = new Vector2(Projectile.width, Projectile.height);
                rotationOffset = MathHelper.ToRadians(135f);
                effects = SpriteEffects.FlipHorizontally;
            }
            // 获取弹幕贴图
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            // 计算进度（与 AI 中保持一致）
            float totalTime = 18f / Owner.GetTotalAttackSpeed(Projectile.DamageType);
            float progress = MathHelper.Clamp(Timer / totalTime, 0f, 1f);
            float t = MathHelper.SmoothStep(-MathHelper.PiOver2, MathHelper.PiOver2, progress);
            if (swingUpwards) t = -t;
            Main.spriteBatch.Draw
                (
              texture,                                              // 要绘制的贴图
              Projectile.Center - Main.screenPosition,             // 屏幕坐标（世界坐标转屏幕坐标）
              default,                                              // 源矩形（null = 绘制整个贴图）
              lightColor * Projectile.Opacity,                     // 颜色和透明度
              Projectile.rotation + rotationOffset,                // 最终旋转角度（AI算好的角度+修正角）
              origin,                                               // 旋转中心（剑柄）
              Projectile.scale,                                  // 缩放
              effects,                                              // 翻转效果
              0f                                                    // 图层深度（0为默认）
             );

            // 由于我们正在进行自定义绘制，阻止它进行默认绘制
            return false;
        }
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

