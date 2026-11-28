using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.Buffs;

namespace ExtraItemMod.Projectiles
{
    public class nhzlP:ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // 使此弹幕使用鞭子的碰撞检测，并允许对它施加药剂效果（如药剂瓶增益）。
            ProjectileID.Sets.IsAWhip[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.scale = 1.8f;
            Projectile.friendly = true;            // 友方弹幕
            Projectile.penetrate = -1;             // 无限穿透
            Projectile.tileCollide = false;        // 不碰撞物块
            Projectile.ownerHitCheck = true;       // 防止弹幕穿过实心物块命中敌人
            Projectile.extraUpdates = 1;           // 额外更新次数（每帧执行2次AI逻辑）
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;   // 使用原版鞭子的默认免疫帧逻辑
            Projectile.DamageType = DamageClass.SummonMeleeSpeed; // 召唤/近战混合伤害类型
            Projectile.WhipSettings.Segments = 11;           // 鞭子段数
            Projectile.WhipSettings.RangeMultiplier = 1.3f;  // 范围倍率
        }
        // 计时器：记录挥鞭已经过去的时间（帧数）
        private float Timer
        {
            get => Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }
        // 蓄力时间：记录蓄力持续的时间（帧数）
        private float ChargeTime
        {
            get => Projectile.ai[1];
            set => Projectile.ai[1] = value;
        }
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            // 设置弹幕旋转角度，加 PiOver2 修正使贴图正确朝向（默认朝下）
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            // 将弹幕中心放在玩家手臂位置，并根据计时器沿速度方向偏移
            Projectile.Center = Main.GetPlayerArmPosition(Projectile) + Projectile.velocity * Timer;
            // 根据速度的X分量决定精灵图的绘制方向
            Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
            Timer++;
            Lighting.AddLight(Projectile.Center, Color.Pink.ToVector3() * 0.3f);
            // 计算完整的挥动总时长（物品动画帧数 × 每帧更新次数）
            float swingTime = owner.itemAnimationMax * Projectile.MaxUpdates;
            float swingProgress = Timer / swingTime;
            if (Utils.GetLerpValue(0.1f, 0.7f, swingProgress, clamped: true) * Utils.GetLerpValue(0.9f, 0.7f, swingProgress, clamped: true) > 0.5f && !Main.rand.NextBool(2))
            {
                // 获取鞭子控制点
                List<Vector2> points = Projectile.WhipPointsForCollision;
                points.Clear();
                Projectile.FillWhipControlPoints(Projectile, points);
                // 从鞭子的中后段随机选一个控制点
                int pointIndex = Main.rand.Next(points.Count - 8, points.Count - 2);
                Vector2 spawnPos = points[pointIndex];
                for (int i = 0; i < Main.rand.Next(1, 3); i++)
                {
                    // 使用水晶碎片粒子（自带淡蓝色调，也可用 TintableDust 自定义颜色）
                    Dust dust = Dust.NewDustDirect(
                        spawnPos - new Vector2(4, 4),  // 位置偏移
                        8, 8,
                        DustID.PurpleCrystalShard,          // 水晶碎片粒子
                        0f, 0f,
                        0,                             // Alpha（0 表示不透明）
                        default,                       // 使用粒子默认颜色
                        Main.rand.NextFloat(0.4f, 1.0f) // 随机大小
                    );
                    dust.noGravity = true;            // 不受重力影响
                    dust.velocity = new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-2f, 0f)); // 随机速度，向上飘散
                    dust.fadeIn = 0.2f;               // 淡入效果

                    // 在粒子位置添加发光效果（淡蓝色光）
                    Lighting.AddLight(spawnPos, new Vector3(0.4f, 0.7f, 1f) * 0.6f);
                }
            }
            // 如果计时器达到挥动总时长，或玩家的物品动画已结束，则销毁弹幕
            if (Timer >= swingTime || owner.itemAnimation <= 0)
            {
                Projectile.Kill();
                return;
            }
            // 将此弹幕标记为玩家当前持有的弹幕
            owner.heldProj = Projectile.whoAmI;

            // 在挥动到一半时播放鞭子破空音效
            if (Timer == swingTime / 2)
            {
                List<Vector2> points = Projectile.WhipPointsForCollision;
                Projectile.FillWhipControlPoints(Projectile, points);
                SoundEngine.PlaySound(SoundID.Item153, points[points.Count - 1]); // 在鞭子尖端播放
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.damage = (int)(Projectile.damage * 0.75f);
            Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
            Player player = Main.player[Projectile.owner];
            if (player != null && player.active)
            {
                player.AddBuff(ModContent.BuffType<nhzl>(), 150);
            }
        }
        private void DrawLine(List<Vector2> list)
        {
            Texture2D texture = TextureAssets.FishingLine.Value; // 使用鱼线纹理作为连接线
            Rectangle frame = texture.Frame();
            Vector2 origin = new Vector2(frame.Width / 2, 2);

            Vector2 pos = list[0];
            for (int i = 0; i < list.Count - 1; i++)
            {
                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = new Color(150, 220, 255); // R=150, G=220, B=255 (淡蓝色偏蓝)
                                                        // 计算基础长度
                float baseLength = diff.Length() + 2;
                float lengthFactor = 1f;
                if (i == list.Count - 2)
                    lengthFactor = 0.1f;
                Vector2 scale = new Vector2(1, (diff.Length() + 2) / frame.Height);

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None, 0);

                pos += diff;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            // 获取鞭子的所有控制点（包括手柄和每一段的位置）
            List<Vector2> list = new List<Vector2>();
            Projectile.FillWhipControlPoints(Projectile, list);
            DrawLine(list);
            Main.DrawWhip_WhipBland(Projectile, list);
            // 下面是被注释的原版绘制方法，如果需要使用原版绘制可以取消注释
            // Main.DrawWhip_WhipBland(Projectile, list);
            // 下面的代码是自定义绘制。
            // 如果你不想使用自定义绘制，可以移除下面所有代码，转而调用原版绘制方法。
            // 但是，如果使用原版绘制，你必须遵循其绘制方式（即贴图布局必须与原版一致）。
            return false;
        }

    }
}
