using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    public class GladiusStabP : ModProjectile
    {
        private bool isStab;              // true=刺(偶数), false=挥180°(奇数)
        private ref float InitialAngle => ref Projectile.ai[1];
        private ref float Progress => ref Projectile.localAI[1];
        private ref float Size => ref Projectile.localAI[2];
        private ref float Timer => ref Projectile.ai[2];
        private const float SwingRange180 = (float)Math.PI;          // 180°
        private const float StabRangeTiny = 0.10f * (float)Math.PI;  // 只有 18°,几乎看不出扇形

        // 用原版罗马短剑贴图(想换自己的图就改成你的路径)
        public override string Texture => "Terraria/Images/Item_" + ItemID.Gladius;

        private Player Owner => Main.player[Projectile.owner];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 10000;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // ai[0]: 0=刺, 1=挥180°
            isStab = Projectile.ai[0] == 0f;

            Projectile.spriteDirection = Main.MouseWorld.X > Owner.MountedCenter.X ? 1 : -1;
            float targetAngle = (Main.MouseWorld - Owner.MountedCenter).ToRotation();

            // 鼠标方向约束(和精金剑一致)
            if (Projectile.spriteDirection == 1)
                targetAngle = MathHelper.Clamp(targetAngle, (float)-Math.PI / 3f, (float)Math.PI / 6f);
            else
            {
                if (targetAngle < 0) targetAngle += MathHelper.TwoPi;
                targetAngle = MathHelper.Clamp(targetAngle, (float)Math.PI * 5f / 6f, (float)Math.PI * 4f / 3f);
            }

            // 不同动作的起始角度不同
            if (isStab)
            {
                // 刺：起始角就几乎指向鼠标(极小角度绕着它摆)
                InitialAngle = targetAngle;
            }
            else
            {
                // 挥180°：从瞄准方向一侧开始摆一个大弧
                // (沿用精金剑的"反向挥"起始偏移思路)
                InitialAngle = targetAngle - 0.5f * SwingRange180 * Projectile.spriteDirection;
            }
        }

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
            Owner.itemAnimation = 2;
            Owner.itemTime = 2;

            if (!Owner.active || Owner.dead || Owner.noItems || Owner.CCed)
            {
                Projectile.Kill();
                return;
            }

            Timer++;

            float totalTime = 18f / Owner.GetTotalAttackSpeed(Projectile.DamageType);
            float progress = MathHelper.Clamp(Timer / totalTime, 0f, 1f);

            // ===== 挥 / 刺 共用核心：旋转 + 大小 =====
            if (isStab)
            {
                // ----- 刺：极小角度摆动 + 长度从小到大再收回 -----
                // 旋转：以鼠标方向为中心,小幅摆动(stabWave 0→1→0)
                float stabWave = (float)Math.Sin(progress * Math.PI);   // 0→1→0
                Projectile.rotation = InitialAngle + stabWave * 0.12f * Projectile.spriteDirection;

                // 大小脉冲：伸出时(前60%)长大,收回时缩小 → 视觉上前刺
                float sizeCurve = 1f + stabWave * 0.55f;   // 0.7 → 1.25 → 0.7
                Size = sizeCurve;
                Projectile.scale = Size * 1.2f * Owner.GetAdjustedItemScale(Owner.HeldItem);
            }
            else
            {
                // ----- 挥180°：沿大弧摆动(和精金剑类似) -----
                Progress = MathHelper.SmoothStep(0, SwingRange180, progress);
                float sizeMultiplier;
                float t = (progress <= 0.5f) ? progress / 0.5f : (progress - 0.5f) / 0.5f;
                sizeMultiplier = (progress <= 0.5f) ? MathHelper.Lerp(1.2f, 1.3f, t) : MathHelper.Lerp(1.3f, 1.2f, t);
                Size = sizeMultiplier;
                Projectile.scale = Size * 1.2f * Owner.GetAdjustedItemScale(Owner.HeldItem);

                Projectile.rotation = InitialAngle + Projectile.spriteDirection * Progress;
            }

            // ===== 手臂位置同步(刺和挥都用手臂当握点) =====
            SetSwordPosition();

            if (Timer >= totalTime)
                Projectile.Kill();
        }

        // ===== 手臂/位置同步(直接沿用精金剑) =====
        public void SetSwordPosition()
        {
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full,
                Projectile.rotation - MathHelper.ToRadians(90f));

            Vector2 armPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full,
                Projectile.rotation - (float)Math.PI / 2);

            if (Owner.gravDir == -1f)
            {
                Projectile.rotation = 0f - Projectile.rotation;
                armPosition.Y = Owner.Bottom.Y + (Owner.position.Y - armPosition.Y);
            }
            armPosition.Y += Owner.gfxOffY;
            Projectile.Center = armPosition;
            Projectile.scale = Size * 1.2f * Owner.GetAdjustedItemScale(Owner.HeldItem);
            Owner.heldProj = Projectile.whoAmI;
        }

        // ===== 自定义绘制(沿用精金剑;宽高和贴图对应) =====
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
            Main.spriteBatch.Draw(
                texture,
                Projectile.Center - Main.screenPosition,
                default,
                lightColor * Projectile.Opacity,
                Projectile.rotation + rotationOffset,
                origin,
                Projectile.scale,
                effects,
                0f);
            return false;
        }

        // ===== 线段碰撞(沿用精金剑) =====
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 start = Owner.MountedCenter;
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);
            float collisionPoint = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                start, end, 15f * Projectile.scale, ref collisionPoint);
        }

        public override void CutTiles()
        {
            Vector2 start = Owner.MountedCenter;
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);
            Utils.PlotTileLine(start, end, 15 * Projectile.scale, DelegateMethods.CutTiles);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.position.X > Owner.MountedCenter.X ? 1 : -1;
        }
    }
}
