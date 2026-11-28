using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Security.AccessControl;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Projectiles
{
    public class BeestingP:ModProjectile
    {
        protected virtual float HoldoutRangeMin => 30f;
        protected virtual float HoldoutRangeMax => 200f;
        public override void SetDefaults()
        {
            Projectile.scale = 1f; 
            Projectile.CloneDefaults(ProjectileID.Spear);
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 35;
        }
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner]; // 由于我们频繁访问所属玩家实例，创建一个辅助局部变量会很方便
            int duration = player.itemAnimationMax; // 定义弹幕存在的总时长（帧数）

            player.heldProj = Projectile.whoAmI; // 更新玩家手持的弹幕 ID

            // 必要时重置弹幕的生命时间
            if (Projectile.timeLeft > duration)
            {
                Projectile.timeLeft = duration;
            }

            // 将 velocity 设为方向向量（速度值实际上未用于此长矛实现，但我们用这个字段存储长矛的攻击方向）
            Projectile.velocity = Vector2.Normalize(Projectile.velocity);

            float halfDuration = duration * 0.5f;
            float progress;

            // 这里的 progress 在物品使用动画期间从 0.0 渐变到 1.0 再回到 0.0
            if (Projectile.timeLeft < halfDuration)
            {
                progress = Projectile.timeLeft / halfDuration;
            }
            else
            {
                progress = (duration - Projectile.timeLeft) / halfDuration;
            }

            // 将弹幕从 HoldoutRangeMin 位置移动到 HoldoutRangeMax 位置再返回，使用 SmoothStep 进行缓动
            Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * HoldoutRangeMin, Projectile.velocity * HoldoutRangeMax, progress);

            // 对精灵应用正确的旋转
            if (Projectile.spriteDirection == -1)
            {
                // 如果精灵面朝左，旋转 45 度
                Projectile.rotation += MathHelper.ToRadians(45f);
            }
            else
            {
                // 如果精灵面朝右，旋转 135 度
                Projectile.rotation += MathHelper.ToRadians(135f);
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            target.AddBuff(BuffID.Poisoned, 180);
            bool hasHivePack = false;
            for (int i = 0; i < player.armor.Length; i++)
            {
                if (player.armor[i].type == ItemID.HiveBackpack)
                {
                    hasHivePack = true;
                    break;
                }
            }
            int beeCount = Main.rand.Next(1, 2);
            float speedMultiplier = hasHivePack ? 1.3f : 1.0f; // 速度倍率
            int extraPenetrate = hasHivePack ? 1 : 0; // 额外穿透次数
            for (int i = 0; i < beeCount; i++)
            {
                if (player.ownedProjectileCounts[ProjectileID.Bee] >= 6)
                    break;
                Vector2 beeVelocity = new Vector2(
             Main.rand.NextFloat(-3f, 3f),
             Main.rand.NextFloat(-5f, -2f)
                  );
                int bee = Projectile.NewProjectile(
                 Projectile.GetSource_OnHit(target), // 来源
                 target.Center,                      // 生成位置（敌人中心）
                  beeVelocity * speedMultiplier, // 速度受背包加成 
                 ProjectileID.Bee,                   // 弹幕类型：蜜蜂
                 Projectile.damage / 3,              // 伤害：原伤害的一半
                 1f,                                 // 击退
                 Projectile.owner,                   // 所有者
                 ai0: 0f                             // ai0 默认为0（普通蜜蜂）
                  );
                Main.projectile[bee].timeLeft = Main.rand.Next(180, 240);
                Main.projectile[bee].friendly = true;
                Main.projectile[bee].hostile = false;
            }
            if (hasHivePack)
            {
                int giantBeeType = ProjectileID.GiantBee;
                // 限制大蜜蜂数量（最多2只）
                if (player.ownedProjectileCounts[giantBeeType] < 2)
                {
                    Vector2 giantVelocity = new Vector2(
                        Main.rand.NextFloat(-3f, 3f),
                        Main.rand.NextFloat(-5f, -2f)
                    );

                    int giantBee = Projectile.NewProjectile(
                        Projectile.GetSource_OnHit(target),
                        target.Center,
                        giantVelocity * speedMultiplier, // 同样受速度加成
                        giantBeeType,
                        Projectile.damage / 2, // 大蜜蜂伤害更高
                        2f,                    // 击退更强
                        Projectile.owner,
                        ai0: 0f
                    );

                    // 大蜜蜂存活时间更长
                    Main.projectile[giantBee].timeLeft = Main.rand.Next(240, 360);
                    Main.projectile[giantBee].friendly = true;
                    Main.projectile[giantBee].hostile = false;
                    if (extraPenetrate > 0)
                        Main.projectile[giantBee].penetrate += extraPenetrate;
                }
            }
        }
    }
}
