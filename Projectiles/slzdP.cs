using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ExtraItemMod.Content.Dusts;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    public class slzdP : ModProjectile
    {
        private const float SWINGRANGE = 1.33f * (float)Math.PI; // 一次挥砍攻击覆盖的总角度（约240度）
        private const float FIRSTHALFSWING = 0.5f;               // 在挥砍开始前，剑向后摆的角度占比
        private const float WINDUP = 0.3f;                       // 准备阶段（蓄力）占 SWINGRANGE 的比例
        private const int MAX_HITS = 6;                          // 最多命中的“敌人”数量，达到后取消伤害判定

        // 已命中的敌人数量（普通字段，不占用 localAI 槽位 —— localAI 只有 3 个下标）
        private int hitCount;
        private bool HitLimitReached => hitCount >= MAX_HITS;

        // 本次挥砍已命中过的敌人（存 realLife / whoAmI）
        // 用 realLife 归并蠕虫类体节，避免一只多体节敌人吃掉全部配额
        private readonly HashSet<int> hitTargets = new HashSet<int>();

        // 仅保留准备和执行两个阶段，去掉收尾
        private enum AttackStage
        {
            Prepare,   // 准备：剑从背后慢慢抬起
            Execute    // 执行：剑向前挥出，这是造成伤害的主要阶段
        }

        // 当前所处的攻击阶段，切换阶段时会自动将计时器归零
        private AttackStage CurrentStage
        {
            get => (AttackStage)Projectile.localAI[0];
            set { Projectile.localAI[0] = (float)value; Timer = 0; }
        }

        // 利用弹幕内置的 ai 和 localAI 数组存储关键变量
        private ref float InitialAngle => ref Projectile.ai[1];   // 挥砍的起始角度
        private ref float Timer => ref Projectile.ai[2];          // 当前阶段内的帧计时器
        private ref float Progress => ref Projectile.localAI[1];  // 剑在挥砍路径上的进度（角度偏移）
        private ref float Size => ref Projectile.localAI[2];      // 剑的当前大小（用于淡入淡出）
        private int SwingDirection => Projectile.spriteDirection;

        // 阶段持续时间 
        // 受攻速加成影响
        private float prepTime => 28f / Owner.GetTotalAttackSpeed(Projectile.DamageType);
        private float execTime => 18f / Owner.GetTotalAttackSpeed(Projectile.DamageType);
        public override string Texture => "ExtraItemMod/Content/Items/Weapons/slzd";
        private Player Owner => Main.player[Projectile.owner];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 78;
            Projectile.height = 78;
            Projectile.friendly = true;
            Projectile.timeLeft = 10000;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // 根据鼠标相对于玩家的位置决定挥砍方向
            Projectile.spriteDirection = Main.MouseWorld.X > Owner.MountedCenter.X ? 1 : -1;

            // 计算从玩家到鼠标的基础角度
            float targetAngle = (Main.MouseWorld - Owner.MountedCenter).ToRotation();

            // 限制挥砍方向的角度范围
            if (Projectile.spriteDirection == 1)
                targetAngle = MathHelper.Clamp(targetAngle, (float)-Math.PI * 1 / 3, (float)Math.PI * 1 / 6);
            else
            {
                if (targetAngle < 0) targetAngle += 2 * (float)Math.PI;
                targetAngle = MathHelper.Clamp(targetAngle, (float)Math.PI * 5 / 6, (float)Math.PI * 4 / 3);
            }

            // 计算初始角度：从目标角度向后偏移，实现后摆
            InitialAngle = targetAngle - FIRSTHALFSWING * SWINGRANGE * Projectile.spriteDirection;
            CurrentStage = AttackStage.Prepare;
            Size = 0f;
            Progress = 0f;

            // 重置命中记录
            hitCount = 0;
            hitTargets.Clear();
        }
        //同步多人游戏中玩家的挥砍方向
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((sbyte)Projectile.spriteDirection);
            writer.Write((byte)hitCount);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.spriteDirection = reader.ReadSByte();
            hitCount = reader.ReadByte();
        }
        private List<(Vector2 pos, float rot, int age)> trailList = new List<(Vector2, float, int)>();
        private int frameCounter = 0;
        public override void AI()
        {
            // 保持玩家的使用动画持续进行
            Owner.itemAnimation = 2;
            Owner.itemTime = 2;

            if (!Owner.active || Owner.dead || Owner.noItems || Owner.CCed)
            {
                Projectile.Kill();
                return;
            }

            // 根据当前攻击阶段执行对应的逻辑
            switch (CurrentStage)
            {
                case AttackStage.Prepare: PrepareStrike(); break;
                case AttackStage.Execute: ExecuteStrike(); break;
            }

            SetSwordPosition(); // 将弹幕位置同步到玩家手部
            SpawnSwordDust();   // 粒子

            // 挥砍时武器发出淡白红光
            if (CurrentStage != AttackStage.Prepare)
            {
                float lightStrength = Size * 0.8f;
                Lighting.AddLight(Projectile.Center, 1.0f * lightStrength, 0.7f * lightStrength, 0.6f * lightStrength);
            }
            Timer++; // 帧计时器递增
                     // 只有在执行阶段才处理残影
            if (CurrentStage == AttackStage.Execute)
            {
                frameCounter++;
                if (frameCounter % 3 == 0)
                {
                    // 记录当前弹幕的位置、旋转，初始年龄为0
                    // 数据结构：(Vector2 位置, float 旋转角度, int 年龄)
                    trailList.Add((Projectile.Center, Projectile.rotation, 0));
                }

                for (int i = trailList.Count - 1; i >= 0; i--)
                {
                    var item = trailList[i];
                    item.age++;
                    if (item.age >= 6)
                        trailList.RemoveAt(i);
                    else
                        trailList[i] = item;
                }
            }
            else
            {
                // 非执行阶段（如准备阶段），清空残影
                trailList.Clear();
                frameCounter = 0;
            }
        }
        private void PrepareStrike()
        {
            // 准备阶段：后摆 + 淡入
            Progress = WINDUP * SWINGRANGE * (1f - Timer / prepTime);
            Size = MathHelper.SmoothStep(0f, 1f, Timer / prepTime);
            if (Timer >= prepTime)
            {
                SoundEngine.PlaySound(SoundID.Item1);
                CurrentStage = AttackStage.Execute;
            }
        }

        private void ExecuteStrike()
        {
            float direction = SwingDirection; // 1 顺时针，-1 逆时针
            float totalAngle = SWINGRANGE * direction;
            float progress = MathHelper.SmoothStep(0f, 1f, Timer / execTime);
            Progress = totalAngle * progress;
            if (Timer >= execTime)
            {
                Projectile.Kill();
            }
        }
        private void SetSwordPosition()
        {
            float currentAngle = InitialAngle + Progress;
            Projectile.rotation = currentAngle;

            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, currentAngle - MathHelper.ToRadians(90f));
            Vector2 armPosition = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, currentAngle - (float)Math.PI / 2);
            armPosition.Y += Owner.gfxOffY;
            Projectile.Center = armPosition;
            Projectile.scale = Size * 1.7f * Owner.GetAdjustedItemScale(Owner.HeldItem);
            Owner.heldProj = Projectile.whoAmI;
        }

        private void SpawnSwordDust()
        {
            if (CurrentStage == AttackStage.Prepare)
                return;
            float chance = CurrentStage == AttackStage.Execute ? 0.8f : 0.4f;
            if (Main.rand.NextFloat() > chance)
                return;
            int dustType = ModContent.DustType<slzdF>();
            Vector2 start = Owner.MountedCenter;
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);
            Vector2 spawnPos = Vector2.Lerp(start, end, Main.rand.NextFloat(0.2f, 0.9f));

            Vector2 perpendicular = new Vector2(-Projectile.velocity.Y, Projectile.velocity.X).SafeNormalize(Vector2.Zero);
            if (perpendicular == Vector2.Zero)
                perpendicular = Projectile.rotation.ToRotationVector2().RotatedBy(MathHelper.PiOver2);
            Vector2 dustVelocity = perpendicular * Main.rand.NextFloat(1f, 3f) + Main.rand.NextVector2Circular(1f, 1f);

            Dust dust = Dust.NewDustPerfect(spawnPos, dustType, dustVelocity, 0, default, Main.rand.NextFloat(0.8f, 1.5f));
            dust.noGravity = true;
            dust.fadeIn = 0.1f;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            for (int i = 0; i < trailList.Count; i++)
            {
                var item = trailList[i];
                float alpha = 1f - (float)item.age / 6f; // 透明度递增
                Color color = lightColor * alpha * 0.6f;

                Vector2 origin;
                float rotationOffset;
                SpriteEffects effects;
                if (Projectile.spriteDirection > 0)
                {
                    origin = new Vector2(8, 82);
                    rotationOffset = MathHelper.ToRadians(45f);
                    effects = SpriteEffects.None;
                }
                else
                {
                    origin = new Vector2(82, 82);
                    rotationOffset = MathHelper.ToRadians(135f);
                    effects = SpriteEffects.FlipHorizontally;
                }

                Vector2 drawPos = item.pos - Main.screenPosition;
                Main.spriteBatch.Draw(texture, drawPos, null, color, item.rot + rotationOffset, origin, Projectile.scale, effects, 0);
            }
            Vector2 originMain;
            float rotationOffsetMain;
            SpriteEffects effectsMain;

            if (Projectile.spriteDirection > 0)
            {
                originMain = new Vector2(8, 82);
                rotationOffsetMain = MathHelper.ToRadians(45f);
                effectsMain = SpriteEffects.None;
            }
            else
            {
                originMain = new Vector2(82, 82);
                rotationOffsetMain = MathHelper.ToRadians(135f);
                effectsMain = SpriteEffects.FlipHorizontally;
            }

            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation + rotationOffsetMain, originMain, Projectile.scale, effectsMain, 0);
            return false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (CurrentStage == AttackStage.Prepare) return false;   // 蓄力阶段不判定
            if (HitLimitReached) return false;                       // 已达上限：同帧内立刻断掉后续敌人

            Vector2 start = Owner.MountedCenter;
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);
            float point = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, 15f * Projectile.scale, ref point);
        }

        public override void CutTiles()
        {
            Vector2 start = Owner.MountedCenter;
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);
            Utils.PlotTileLine(start, end, 15 * Projectile.scale, DelegateMethods.CutTiles);
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (HitLimitReached) return false;
            return base.CanHitNPC(target);
        }
        public override bool? CanDamage()
        {
            if (CurrentStage == AttackStage.Prepare) return false;
            if (HitLimitReached) return false;                       
            return base.CanDamage();
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.position.X > Owner.MountedCenter.X ? 1 : -1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // realLife >= 0 表示这是蠕虫/多体节敌人，用它归并成“一只”
            int id = target.realLife >= 0 ? target.realLife : target.whoAmI;

            if (!hitTargets.Add(id)) return;   // 同一个敌人重复触发不再计数

            hitCount = hitTargets.Count;
            Projectile.netUpdate = true;       // 及时同步给其他客户端
        }
    }
}