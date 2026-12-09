using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class LuminousCrystalThornsP: ModProjectile
    {
        public const int FadeInDuration = 5;   // 淡入持续时间
        public const int FadeOutDuration = 4;  // 淡出持续时间
        public const int TotalDuration = 12;
        public float CollisionWidth => 1f * Projectile.scale;
        public int Timer
        {
            get => (int)Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }
        public override void SetDefaults()
        {
            Projectile.width = 92;
            Projectile.height = 102;
            Projectile.aiStyle = -1; // 使用我们自己的 AI 来自定义行为，如果你不想要那样，保持此项为 ProjAIStyleID.ShortSword。不过你仍然需要使用 SetVisualOffsets() 中的代码
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.scale = 1f;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ownerHitCheck = true; // 防止穿墙攻击。大多数使用弹幕的近战武器都会设置此项
            Projectile.extraUpdates = 1; // 每个 tick 更新 1+extraUpdates 次
            Projectile.timeLeft = 360; // 这个值不重要，因为我们会提前手动销毁它，只需高于我们在 AI 中使用的持续时间即可
            Projectile.hide = true; // 与 player.heldProj 一起使用时很重要。"隐藏"的弹幕有特殊的绘制条件
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 7;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            Timer += 1;
            if (Timer >= TotalDuration)
            {
                Projectile.Kill();
                return;
            }
            else
            {
                // 这很重要，可以让精灵图绘制在玩家的"手中"，而不是完全在玩家前面或后面
                player.heldProj = Projectile.whoAmI;
            }
            // 淡入和淡出
            // GetLerpValue 返回一个 0f 到 1f 之间的值——如果 clamped 为 true——表示 Timer 沿着前两个参数定义的"距离"走了多远
            // 第一次调用处理淡入，第二次调用处理淡出。
            // 注意第二次调用的参数是交换的，这意味着结果会被反转
            Projectile.Opacity = Utils.GetLerpValue(0f, FadeInDuration, Timer, clamped: true) * Utils.GetLerpValue(TotalDuration, TotalDuration - FadeOutDuration, Timer, clamped: true);
            // 保持锁定在玩家身上，但根据给定的速度向前延伸（需要 ShouldUpdatePosition 返回 false 才能生效）
            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter, reverseRotation: false, addGfxOffY: false);
            Projectile.Center = playerCenter + Projectile.velocity * (Timer + 3f);
            // 根据向左或向右移动设置 spriteDirection。左为 -1，右为 1
            Projectile.spriteDirection = (Vector2.Dot(Projectile.velocity, Vector2.UnitX) >= 0f).ToDirectionInt();
            // 指向它移动的方向，并应用偏移以适应精灵图的右上角，同时尊重 spriteDirection
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 - MathHelper.PiOver4 * Projectile.spriteDirection;
            // 这个方法中的代码对于让精灵图与碰撞箱按我们想要的方式对齐很重要
            SetVisualOffsets();
        }

        private void SetVisualOffsets()
        {
            // 32 是精灵图大小（此处宽度和高度相等）
            const int HalfSpriteWidth = 96 / 2;
            const int HalfSpriteHeight = 106 / 2;
            int HalfProjWidth = Projectile.width / 2;
            int HalfProjHeight = Projectile.height / 2;
            // 原版配置，用于"碰撞箱位于精灵图中间"
            DrawOriginOffsetX = 0;
            DrawOffsetX = -(HalfSpriteWidth - HalfProjWidth) ;
            DrawOriginOffsetY = -(HalfSpriteHeight - HalfProjHeight) ;
        }

        public override bool ShouldUpdatePosition()
        {
            return false;
        }

        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Vector2 start = Projectile.Center;
            Vector2 end = start + Projectile.velocity.SafeNormalize(-Vector2.UnitY) * 10f;
            Utils.PlotTileLine(start, end, CollisionWidth, DelegateMethods.CutTiles);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 start = Projectile.Center;
            Vector2 end = start + Projectile.velocity * 10f;
            float collisionPoint = 0f; // 不需要这个变量，但作为参数是必需的
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, CollisionWidth, ref collisionPoint);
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
