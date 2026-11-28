using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.Common.PublicTools.Tailing;   // 用于 VertexInfo2

namespace ExtraItemMod.Projectiles
{
    internal class GSPHit : ModProjectile
    {
        private const float WIDTH = 600f;
        private const float HEIGHT = 800f;
        private const int TotalTime = 18;
        private Vector2 start;
        private Vector2 end;
        private Vector2 lastCenter;
        private int timer;
        private List<Vector2> trailPositions = new List<Vector2>();
        private const int MaxTrail = 10;
        private const float RandomRotation = 0.35f;
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.damage = 40;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
            Projectile.aiStyle = -1;
        }
        public override void OnSpawn(IEntitySource source)
        {
            Vector2 center = Projectile.Center;
            Player owner = Main.player[Projectile.owner];

            bool toRight = Main.MouseWorld.X >= owner.Center.X;

            float spin = Main.rand.NextFloat(-RandomRotation, RandomRotation);

            Vector2 startOffset, endOffset;
            if (toRight)
            {
                startOffset = new Vector2(-WIDTH / 2f, -HEIGHT / 2f);
                endOffset = new Vector2(WIDTH / 2f, HEIGHT / 2f);
            }
            else
            {
                startOffset = new Vector2(WIDTH / 2f, -HEIGHT / 2f);
                endOffset = new Vector2(-WIDTH / 2f, HEIGHT / 2f);
            }
            startOffset = startOffset.RotatedBy(spin);
            endOffset = endOffset.RotatedBy(spin);
            start = center + startOffset;
            end = center + endOffset;
            Projectile.Center = start;
            lastCenter = start;
        }
        private const int PostLife = 5;
        public override void AI()
        {
            timer++;
            float progress = MathHelper.Clamp(timer / (float)TotalTime, 0f, 1f);
            Projectile.Center = Vector2.Lerp(start, end, progress);

            trailPositions.Add(Projectile.Center);
            while (trailPositions.Count > MaxTrail)
                trailPositions.RemoveAt(0);

            if (timer >= TotalTime + PostLife)
                Projectile.Kill();
        }

        public override void PostAI()
        {
            lastCenter = Projectile.Center;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (trailPositions.Count < 2)
                return false;

            Texture2D tailTex = ModContent.Request<Texture2D>(
                "ExtraItemMod/Common/PublicTools/Tailing/CoolTail").Value;

            DrawNeedleTail(
                trailPositions,
                tailTex,
                8f,                            
                new Color(65, 34, 28),         
                Color.Transparent);           

            return false;
        }
        private void DrawNeedleTail(List<Vector2> positions, Texture2D texture,
            float maxWidth, Color colorOld, Color colorNew)
        {
            if (positions.Count < 2)
                return;

            List<VertexInfo2> vertices = new List<VertexInfo2>();

            for (int i = 1; i < positions.Count; i++)
            {
                Vector2 prev = positions[i - 1];
                Vector2 curr = positions[i];
                Vector2 dir = curr - prev;
                if (dir == Vector2.Zero)
                    continue;
                dir.Normalize();
                Vector2 normal = new Vector2(-dir.Y, dir.X);
                float t = i / (float)(positions.Count - 1);
                float width = maxWidth * (float)Math.Sin(Math.PI * t);
                Color color = Color.Lerp(colorOld, colorNew, t);
                color.A = (byte)MathHelper.Clamp(255 * (float)Math.Sin(Math.PI * t), 0f, 255f);

                Vector2 basePos = curr - Main.screenPosition;
                Vector3 texTop = new Vector3(t, 0, 0);
                Vector3 texBottom = new Vector3(t, 1, 0);

                vertices.Add(new VertexInfo2(basePos + normal * width, texTop, color));
                vertices.Add(new VertexInfo2(basePos - normal * width, texBottom, color));
            }

            if (vertices.Count < 3)
                return;
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(
                SpriteSortMode.Immediate,
                BlendState.Additive,
                SamplerState.AnisotropicClamp,
                DepthStencilState.None,
                RasterizerState.CullNone,
                null,
                Matrix.Identity);

            Main.graphics.GraphicsDevice.Textures[0] = texture;
            Main.graphics.GraphicsDevice.DrawUserPrimitives(
                PrimitiveType.TriangleStrip,
                vertices.ToArray(),
                0,
                vertices.Count - 2);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(
                SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.AnisotropicClamp,
                DepthStencilState.None,
                RasterizerState.CullCounterClockwise,
                null,
                Matrix.Identity);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
                return true;

            float collisionPoint = 0f;
            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(),
                targetHitbox.Size(),
                lastCenter,
                Projectile.Center,
                28f,
                ref collisionPoint);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }

    }
}