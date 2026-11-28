using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Audio;

namespace ExtraItemMod.Projectiles
{
    internal class TungstenSpearP : ModProjectile
    {
        protected virtual float HoldoutRangeMin => 45f;
        protected virtual float HoldoutRangeMax => 150f;
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Spear);
        }
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner]; // 由于我们频繁访问所属玩家实例，创建一个辅助局部变量会很方便
            int duration = player.itemAnimationMax; // 定义弹幕存在的总时长（帧数）

            player.heldProj = Projectile.whoAmI;
            if (Projectile.timeLeft > duration)
            {
                Projectile.timeLeft = duration;
            }

            // 将 velocity 设为方向向量（速度值实际上未用于此长矛实现，但我们用这个字段存储长矛的攻击方向）
            Projectile.velocity = Vector2.Normalize(Projectile.velocity);
            float halfDuration = duration * 0.55f;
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
            Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * HoldoutRangeMin, Projectile.velocity * HoldoutRangeMax, progress);
            if (Projectile.spriteDirection == -1)
            {
                Projectile.rotation += MathHelper.ToRadians(45f);
            }
            else
            {
                Projectile.rotation += MathHelper.ToRadians(135f);
            }
            return false;
          }
        }
    }
