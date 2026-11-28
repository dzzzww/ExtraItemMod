using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    public class flzn : ModProjectile
    {
        private int targetIndex = -1;                     // 追踪目标的索引，-1 表示无目标
        private NPC Target => (targetIndex >= 0 && targetIndex < Main.maxNPCs) ? Main.npc[targetIndex] : null; // 根据索引获取目标 NPC
        private int stayTimer = 0;                        // 悬停计时器
        private const int STAY_DURATION = 30;             // 悬停持续时间（0.5 秒，假设 60 帧/秒）
        private bool hasLaunched = false;                 // 是否已经发射（冲刺）

        public override void SetDefaults()
        {
            Projectile.width = 32;                        // 碰撞箱宽度
            Projectile.height = 32;                       // 碰撞箱高度
            Projectile.scale = 2f;                        // 显示缩放
            Projectile.friendly = true;                   // 友方弹幕（对敌人造成伤害）
            Projectile.hostile = false;                   // 非敌方弹幕
            Projectile.penetrate = -1;                    // 无限穿透
            Projectile.tileCollide = false;                // 与物块碰撞
            Projectile.timeLeft = 90;                     // 最大存活时间（90 帧）
            Projectile.ignoreWater = true;                // 不受水影响
            Projectile.damage = 23;                       // 基础伤害
            Projectile.DamageType = DamageClass.Generic;  // 通用伤害类型
            DrawOriginOffsetX = 0;                        // 绘制水平偏移
            DrawOriginOffsetY = 8;                        // 绘制垂直偏移（向下）
            Projectile.light = 1f;
            // ===== 独立无敌帧设置 =====
            // 1. 禁用原版的全局静态免疫，防止和别的武器冲突
            Projectile.usesIDStaticNPCImmunity = false;
            // 2. 开启属于这个弹幕自己的本地免疫系统
            Projectile.usesLocalNPCImmunity = true;
            // 3. 设置独立无敌帧的冷却时间：12 帧内同一个敌人不会被这个弹幕再次伤害
            Projectile.localNPCHitCooldown = 12;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1.0f, 0.7f, 0.1f);
            // 首次执行时，尝试从 ai[0] 获取目标索引，若无效则搜索最近目标
            if (targetIndex == -1)
            {
                targetIndex = (int)Projectile.ai[0];
                if (Target == null || !Target.active)
                    FindNearestTarget();
            }

            // 未发射状态（悬停瞄准）
            if (!hasLaunched)
            {
                if (Target == null || !Target.active)
                    FindNearestTarget();

                // 让弹幕指向目标（贴图下端朝向目标）
                if (Target != null && Target.active)
                {
                    Vector2 dirToTarget = Target.Center - Projectile.Center;
                    if (dirToTarget != Vector2.Zero)
                    {
                        float angle = dirToTarget.ToRotation();
                        // 如果贴图默认下端向下，可在此加上 MathHelper.PiOver2 来修正
                        Projectile.rotation = angle;
                    }
                }

                stayTimer++;
                // 悬停时间到达且存在有效目标时，朝目标加速冲刺
                if (stayTimer >= STAY_DURATION && Target != null && Target.active)
                {
                    Vector2 launchDir = Target.Center - Projectile.Center;
                    if (launchDir != Vector2.Zero)
                        launchDir.Normalize();
                    float speed = 30f;
                    Projectile.velocity = launchDir * speed;
                    hasLaunched = true;
                }
                // 悬停超时且无目标时销毁弹幕
                else if (stayTimer >= STAY_DURATION + 15 && Target == null)
                {
                    Projectile.Kill();
                }
            }
            else // 4. 已发射状态（飞行中）
            {
                Projectile.rotation = Projectile.velocity.ToRotation();

                // 【只保留拖尾粒子，删除了原有的粒子生成代码】
                if (Main.rand.NextBool(2)) // 50% 概率生成
                {
                    Dust trailDust = Dust.NewDustPerfect(
                        Projectile.Center,
                        DustID.AmberBolt,
                        -Projectile.velocity * 0.2f + Main.rand.NextVector2Circular(1f, 1f),
                        0,
                        default,
                        Main.rand.NextFloat(0.6f, 1.2f)
                    );
                    trailDust.noGravity = true;
                }
            }

            // 超过 150 帧后自动销毁
            if (Projectile.ai[0] > 150f)
            {
                Projectile.Kill();
            }
        }

        private void FindNearestTarget()
        {
            float closestDist = 800f; // 搜索范围：800 像素内
            int closest = -1;
            foreach (NPC npc in Main.npc)
            {
                if (npc.active && !npc.friendly && npc.CanBeChasedBy())
                {
                    float dist = Vector2.Distance(Projectile.Center, npc.Center);
                    if (dist < closestDist)
                    {
                        closestDist = dist;
                        closest = npc.whoAmI;
                    }
                }
            }
            targetIndex = closest;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.Kill(); // 撞墙时销毁
            return false;
        }
    }
}