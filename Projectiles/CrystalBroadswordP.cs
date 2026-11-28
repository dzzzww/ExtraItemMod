using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Projectiles
{
    internal class CrystalBroadswordP : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.scale = 1f;
            Projectile.friendly = true;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;//穿墙选择
            Projectile.penetrate = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            for (int i = 0; i < 12; i++)
            {
                Dust pink = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.PinkTorch,
                    0f, 0f, 100, default, 1.5f);
                pink.noGravity = true;
                pink.velocity = Main.rand.NextVector2Circular(3f, 3f);
                Dust purple = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.PurpleTorch,
                    0f, 0f, 100, default, 1.5f);
                purple.noGravity = true;
                purple.velocity = Main.rand.NextVector2Circular(3f, 3f);
            }
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
            return true;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 1.0f, 0.6f, 0.9f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 origin = texture.Size() / 2f;
            SpriteEffects effects = SpriteEffects.None;

            // 绘制拖尾
            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == Vector2.Zero) continue;
                float alpha = 1f - (float)i / Projectile.oldPos.Length;
                Color color = lightColor * alpha * 0.4f;
                float rot = Projectile.rotation;
                Vector2 drawPos = Projectile.oldPos[i] + new Vector2(Projectile.width / 2f, Projectile.height / 2f) - Main.screenPosition;
                float scale = Projectile.scale * (1f - i / (float)Projectile.oldPos.Length * 0.3f);
                Main.spriteBatch.Draw(
                    texture,
                    drawPos,
                    null,
                    color,
                    rot,
                    origin,
                    scale,
                    effects,
                    0f
                );
            }
            Color drawColor = lightColor * (1f - Projectile.alpha / 255f);
            Main.spriteBatch.Draw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                drawColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                effects,
                0f
            );
            return false;
        }
    }
}
