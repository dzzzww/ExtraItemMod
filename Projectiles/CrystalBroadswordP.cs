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
        private bool deathEffectPlayed;
        private Vector2 lastVelocity;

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
            Projectile.tileCollide = true;
            Projectile.penetrate = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            // 撞墙瞬间速度已被原版引擎清零前，先备一份
            if (oldVelocity.LengthSquared() > 0.01f)
                lastVelocity = oldVelocity;

            SpawnDeathEffect();
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            SpawnDeathEffect();
        }

        public override void AI()
        {
            // 每帧记录，供"超时/死亡"路径使用
            if (Projectile.velocity.LengthSquared() > 0.01f)
                lastVelocity = Projectile.velocity;

            Projectile.rotation = lastVelocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 1.0f, 0.6f, 0.9f);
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

        private void SpawnDeathEffect()
        {
            if (deathEffectPlayed) return;
            deathEffectPlayed = true;

            for (int i = 0; i < 12; i++)
            {
                Dust pink = Dust.NewDustDirect(
                    Projectile.position, Projectile.width, Projectile.height,
                    DustID.PinkTorch, 0f, 0f, 100, default, 1.5f);
                pink.noGravity = true;
                pink.velocity = Main.rand.NextVector2Circular(3f, 3f);

                Dust purple = Dust.NewDustDirect(
                    Projectile.position, Projectile.width, Projectile.height,
                    DustID.PurpleTorch, 0f, 0f, 100, default, 1.5f);
                purple.noGravity = true;
                purple.velocity = Main.rand.NextVector2Circular(3f, 3f);
            }

            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
            SpawnDerivatives();
        }

        private void SpawnDerivatives()
        {
            if (lastVelocity.LengthSquared() < 0.01f)
                return;

            float speed = lastVelocity.Length();
            float reverseAng = lastVelocity.ToRotation() + MathHelper.Pi;

            int projType = ModContent.ProjectileType<CrystalBroadswordPP>();
            IEntitySource source = Projectile.GetSource_Death();

            //  MathHelper 里没有 PiOver3，用 Pi / 3f 表示 60°
            const float Sixty = 50f * MathHelper.Pi / 180f;

            float[] offsets =
            {
                0f,
                -Sixty,   // -60°
                 Sixty    // +60°
            };

            foreach (float offset in offsets)
            {
                float angle = reverseAng + offset;
                Vector2 dir = angle.ToRotationVector2();
                Vector2 spawnPos = Projectile.Center + dir * 12f;

                Projectile.NewProjectile(
                    source,
                    spawnPos,
                    dir * speed,
                    projType,
                    Projectile.damage,
                    Projectile.knockBack,
                    Projectile.owner);
            }
        }
    }
}