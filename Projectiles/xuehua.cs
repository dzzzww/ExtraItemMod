using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Projectiles
{
    public class xuehua : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.damage = 32;
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.scale = 1.2f;
            Projectile.friendly = true;      // 友军弹幕：会对敌人造成伤害，不会伤害玩家自己或友方 NPC
            Projectile.ignoreWater = false;  // 不无视水：弹幕接触水时会正常受到影响（减速/消失等）
            Projectile.tileCollide = true;   // 物块碰撞：弹幕撞到实体方块时会触发 OnTileCollide（通常就是弹幕被销毁）
            Projectile.light = 1f;
            Projectile.penetrate = -1; // -1 代表无限穿透
            Projectile.usesLocalNPCImmunity = true;   // 使用独立免疫计时器
            Projectile.localNPCHitCooldown = 15;      // 20帧内不对同一敌人重复伤害
            DrawOriginOffsetY = 0;   // 贴图上移，碰撞箱相对下移？
            DrawOriginOffsetX = 0;   // 实际效果：如果视觉偏上，则设置 DrawOriginOffsetY 为正值让贴图下移
        }

        public override void AI()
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
            //  随速度变化的自然自旋 
            float spinFactor = 0.2f; // 调整此值改变自旋强度
            Projectile.rotation += Projectile.velocity.Length() * spinFactor;
            if (Main.rand.NextBool(2))
            {
                Dust snow = Dust.NewDustPerfect(
                    Projectile.Center,
                    DustID.Snow,
                    -Projectile.velocity * 0.2f + Main.rand.NextVector2Circular(1f, 1f),
                    0,
                    default,
                    Main.rand.NextFloat(0.8f, 1.4f)
                );
                snow.noGravity = true;  // 雪花飘浮，不受重力
            }
            if (Projectile.ai[0] > 20f)
            {
                Projectile.velocity *= 0.97f;
            }
                if (Projectile.ai[0] > 360f)
            {
                Projectile.Kill();
            }
        }
        public override void OnKill(int timeLeft)
        {           
            // 冰块碎裂音效
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
            // 生成弹幕的数量
            int count = Main.rand.Next(2, 5);
            float speed = 3f;
            int type = ModContent.ProjectileType<bingzhui>(); // 换成你想要的弹幕
            for (int i = 0; i < count; i++)
            {
                // 360° 随机角度
                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                Vector2 velocity = angle.ToRotationVector2() * speed;

                Projectile.NewProjectile(
                    Projectile.GetSource_Death(),
                    Projectile.Center,
                    velocity,
                    ModContent.ProjectileType<bingzhui>(),
                    Projectile.damage / 3,
                    Projectile.knockBack,
                    Projectile.owner,
                    ai0: 1,    // ★ 模式1：xuehua碎片
                    ai1: 100,  // 存在时间 120 帧
                    ai2: 0.95f // 减速系数
                );
            }
        }
    }
}
