using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Audio;

namespace ExtraItemMod.Projectiles
{
    public class szcq1 : ModProjectile
    {
        // 定义长矛弹幕的范围。这些属性是可重写的，方便你创建从此类派生的子类。
        protected virtual float HoldoutRangeMin => 16f;
        protected virtual float HoldoutRangeMax => 128f;
    
    public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Spear);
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
            return false; // 不执行原版 AI
        }
    } 
}

