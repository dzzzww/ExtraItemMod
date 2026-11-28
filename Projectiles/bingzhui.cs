using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    public class bingzhui : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.damage = 9;
            Projectile.width = 10;
            Projectile.height = 16;
            Projectile.scale = 1.2f;
            Projectile.friendly = true;      // 友军弹幕：会对敌人造成伤害，不会伤害玩家自己或友方 NPC
            Projectile.ignoreWater = false;  // 不无视水：弹幕接触水时会正常受到影响（减速/消失等）
            Projectile.tileCollide = true;   // 物块碰撞：弹幕撞到实体方块时会触发 OnTileCollide（通常就是弹幕被销毁）
            Projectile.light = 1f;
        }
        public override void AI()
        {
            float mode = Projectile.ai[0]; //不同类型的引用
                                           //  冰晶粒子（两种模式共用，但概率较低）
            if (Main.rand.NextBool(5)) // 20% 概率，比较少
            {
                Dust ice = Dust.NewDustPerfect(
                    Projectile.Center,
                    DustID.Ice,
                    -Projectile.velocity * 0.1f + Main.rand.NextVector2Circular(0.5f, 0.5f),
                    0,
                    default,
                    Main.rand.NextFloat(0.6f, 1.0f)
                );
                ice.noGravity = true;
            }
            if (mode == 0f) // 普通模式
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.ai[0] += 2;
                if (Projectile.velocity.X < 0)
                {
                    Projectile.spriteDirection = -1;
                    Projectile.rotation += MathHelper.Pi;
                }
                else
                {
                    Projectile.spriteDirection = 1;
                }
                if (Projectile.ai[0] > 45f)
                {
                    Projectile.velocity *= 0.94f;
                }
                if (Projectile.ai[0] > 150f)
                {
                    Projectile.Kill();
                }
            }
            else if (mode == 1f) // xuehua 碎片模式
            {
                // 新的行为：更快的减速、更短的存在时间
                // ---- 新模式逻辑 ----
                Projectile.rotation = Projectile.velocity.ToRotation();
                // ★ 施加重力：每帧垂直速度增加 0.3 像素/帧
                float gravity = 0.2f;
                Projectile.velocity.Y += gravity;
                // 不需要 ai[0] 计时，改用 ai[1] 倒计时
                Projectile.ai[1]--; // 倒计时
                if (Projectile.ai[1] <= 0f)
                {
                    Projectile.Kill();
                    return;
                }
                // 使用 ai[2] 作为减速系数
                Projectile.velocity *= Projectile.ai[2];

                // 可选：朝向修正（看你想不想保留）
                if (Projectile.velocity.X < 0)
                {
                    Projectile.spriteDirection = -1;
                    Projectile.rotation += MathHelper.Pi;
                }
                else
                {
                    Projectile.spriteDirection = 1;
                }
            }
        }
        /*public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Player player = Main.player[Projectile.owner];

            // 沿着鼠标方向向外偏移 x 像素（仅视觉，不影响碰撞）
            Vector2 mouseDir = Main.MouseWorld - player.Center;
            if (mouseDir != Vector2.Zero)
                mouseDir.Normalize();
            float visualOffset = 4f;   // 视觉偏移量，可根据需要调整
            drawPos += mouseDir * visualOffset;

            // 获取当前帧的源矩形
            int frameHeight = texture.Height / Main.projFrames[Type];
            Rectangle sourceRect = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = sourceRect.Size() / 2f;
            SpriteEffects effects = player.direction == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.spriteBatch.Draw(texture, drawPos, sourceRect, lightColor, Projectile.rotation, origin, Projectile.scale, effects, 0f);
            return false;   // 阻止默认绘制
        }*/
        // 命中敌人时
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
        }

        // 撞墙时
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
            return base.OnTileCollide(oldVelocity);
        }

        // 自然消失时（AI里调用 Kill() 会触发）
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);

        }
    }
}
