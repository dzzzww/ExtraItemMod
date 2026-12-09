using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class CrystalBroadswordPP : ModProjectile
    {
        private const int LIFE_FRAMES = 90;   // 飞行时间上限
        private const float DECAY_PER_TICK = 0.85f; // 每帧衰减系数（越小越快停）

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.scale = 1f;   // 略小，观感上像"碎片"
            Projectile.friendly = true;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;
            Projectile.penetrate = 1;    // 衍生弹幕只打一次就消失
            Projectile.timeLeft = LIFE_FRAMES;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.8f, 0.5f, 0.8f);
            Projectile.velocity *= DECAY_PER_TICK;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 origin = texture.Size() / 2f;
            SpriteEffects effects = SpriteEffects.None;

            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == Vector2.Zero) continue;
                float alpha = 1f - (float)i / Projectile.oldPos.Length;
                Color color = lightColor * alpha * 0.4f;
                Vector2 drawPos = Projectile.oldPos[i]
                    + new Vector2(Projectile.width / 2f, Projectile.height / 2f)
                    - Main.screenPosition;
                float scale = Projectile.scale * (1f - i / (float)Projectile.oldPos.Length * 0.3f);
                Main.spriteBatch.Draw(texture, drawPos, null, color,
                    Projectile.rotation, origin, scale, effects, 0f);
            }

            Color drawColor = lightColor * (1f - Projectile.alpha / 255f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null,
                drawColor, Projectile.rotation, origin, Projectile.scale, effects, 0f);
            return false;
        }

        // 简单化死亡粒子：不生成下一代，避免无限链
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 6; i++)
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position, Projectile.width, Projectile.height,
                    Main.rand.NextBool() ? DustID.PinkTorch : DustID.PurpleTorch,
                    0f, 0f, 100, default, 1.1f);
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(2f, 2f);
            }
        }
    }
}