using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ExtraItemMod.Buffs.Pets;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles.Pets
{
    // 宠物本体（弹幕），实际显示在玩家身边的宠物
    public class caidandanmu : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // 动画总帧数（贴图为垂直方向排列，共2帧）
            Main.projFrames[Projectile.type] = 2;
            // 标记为宠物弹幕（受宠物相关规则影响）
            Main.projPet[Projectile.type] = true;

            // 角色选择界面预览动画（简单循环，0~1帧，每2帧切换一次）
            ProjectileID.Sets.CharacterPreviewAnimations[Projectile.type] = ProjectileID.Sets.SimpleLoop(0, Main.projFrames[Projectile.type], 2)
                .WithOffset(-10, -20f)       // 预览时的位置偏移
                .WithSpriteDirection(1)     // 预览时的朝向
                .WithCode(DelegateMethods.CharacterPreview.Float); // 预览时的漂浮效果
        }

        public override void SetDefaults()
        {
            // 基础属性（参考原版飞鱼，但不克隆 AI）
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.scale = 1.8f;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
        }

        // 自定义 AI：飞行跟随 + 2帧动画循环
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
                return;

            // 如果玩家没有宠物 Buff，则弹幕消失
            if (!player.HasBuff(ModContent.BuffType<caidanbuff>()))
            {
                Projectile.Kill();
                return;
            }

            // 保持弹幕存活
            Projectile.timeLeft = 2;

            // 计算指向玩家的方向向量
            Vector2 moveTo = player.Center - Projectile.Center;
            float distance = moveTo.Length();

            // 飞行跟随逻辑（惯性移动）
            float speed = 5f;
            float inertia = 12f;
            if (distance > 50f)
            {
                moveTo.Normalize();
                Projectile.velocity = (Projectile.velocity * (inertia - 1) + moveTo * speed) / inertia;
            }
            else
            {
                // 足够近时缓慢减速
                Projectile.velocity *= 0.93f;
            }

            // 限制最大速度
            if (Projectile.velocity.Length() > 12f)
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 12f;

            // 设置朝向（根据速度水平方向）
            if (Projectile.velocity.X > 0)
                Projectile.spriteDirection = 1;
            else if (Projectile.velocity.X < 0)
                Projectile.spriteDirection = -1;

            // 简单旋转效果（让宠物稍微倾斜）
            Projectile.rotation = Projectile.velocity.X * 0.05f;

            // 2帧动画循环播放
            int frameSpeed = 25; // 每5帧切换一帧（数值越小动画越快）
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= frameSpeed)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }
        }
    }
}
