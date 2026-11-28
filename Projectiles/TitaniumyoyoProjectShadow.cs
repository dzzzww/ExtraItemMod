using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class TitaniumyoyoProjectShadow : ModProjectile
    {
        public const int LIFE_TIME = 480;
        private float orbitAngle = 0f;
        private float orbitRadius = 60f;
        private float angularSpeed = 0.1f;
        private Vector2 center;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.timeLeft = LIFE_TIME;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.scale = 1f;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
            Projectile.extraUpdates = 1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // ai[0] = 父弹幕 UUID
            // ai[1] = 初始 orbitAngle（由父弹幕在生成时同步过来）
            orbitAngle = Projectile.ai[1];
        }

        public override void AI()
        {
            // 用 UUID 在所有客户端找到父弹幕，保证一致
            Projectile parent = FindParentByUUID((int)Projectile.ai[0]);
            if (parent == null || !parent.active)
            {
                Projectile.Kill();
                return;
            }

            center = parent.Center;
            orbitAngle += angularSpeed;

            Vector2 offset = new Vector2(orbitRadius, 0).RotatedBy(orbitAngle);
            Projectile.Center = center + offset;

            Projectile.rotation = orbitAngle + MathHelper.PiOver2;
            Projectile.velocity = new Vector2(0, 1).RotatedBy(orbitAngle) * 2f;

            Lighting.AddLight(Projectile.Center, 0.8f, 0.8f, 0.8f);
        }

        private Projectile FindParentByUUID(int uuid)
        {
            int owner = Projectile.owner;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!p.active) continue;
                if (p.owner != owner) continue;
                if (Projectile.GetByUUID(owner, p.whoAmI) == uuid)
                    return p;
            }
            return null;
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
                float rot = Projectile.oldRot[i];
                Vector2 drawPos = Projectile.oldPos[i] + new Vector2(Projectile.width / 2f, Projectile.height / 2f) - Main.screenPosition;
                float scale = Projectile.scale * (1f - i / (float)Projectile.oldPos.Length * 0.3f);
                Main.spriteBatch.Draw(texture, drawPos, null, color, rot, origin, scale, effects, 0f);
            }

            Color drawColor = lightColor * (1f - Projectile.alpha / 255f);
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, drawColor, Projectile.rotation, origin, Projectile.scale, effects, 0f);
            return false;
        }
    }
}