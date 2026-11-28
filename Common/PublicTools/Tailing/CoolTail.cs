using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;

namespace ExtraItemMod.Common.PublicTools.Tailing
{
    public static class CoolTail
    {
        public static void DrawTail(
            List<Vector2> trailPositions,
            Texture2D tailTexture,
            Vector2 drawOrigin,
            Color colorHead,
            Color colorTail,
            float width,
            bool shrinkTail,
            float alphaHead = 5f,     
            float alphaPower = 0.5f)
        {
            List<VertexInfo2> vertices = new List<VertexInfo2>();

            if (trailPositions.Count < 2) return;

            // 从旧到新画
            for (int i = 1; i < trailPositions.Count; i++)
            {
                Vector2 prev = trailPositions[i - 1];
                Vector2 curr = trailPositions[i];
                Vector2 dir = curr - prev;
                if (dir == Vector2.Zero) continue;
                dir.Normalize();
                Vector2 normalDir = new Vector2(-dir.Y, dir.X);
                //    Count - 1，让最新点正好 factor = 1，最老点 = 0。），
                //   同时 i 就是"第几帧前"的记录，所以 factor 本身就等于归一化的年龄。
                float factor = i / (float)(trailPositions.Count - 1);
                float segWidth = shrinkTail ? width * factor : width;
                Color color = Color.Lerp(colorHead, colorTail, factor);
                //   那个 5f 让除最尾端一两个点之外全部顶到 255，等于"整条都是实心的"，
                //   所以看不出随时间变透明。现在改成可调的幂函数：
                //   factor 越小（越老）→ alpha 越小 → 越透明，这就是"随时间增加透明度"。
                float alpha = MathHelper.Clamp(alphaHead * MathF.Pow(factor, alphaPower), 0f, 1f);
                color.A = (byte)(255 * alpha);
                Vector2 basePos = curr + drawOrigin - Main.screenPosition;
                Vector3 texTop = new Vector3(factor, 0, 0);
                Vector3 texBottom = new Vector3(factor, 1, 0);
                vertices.Add(new VertexInfo2(basePos + normalDir * segWidth, texTop, color));
                vertices.Add(new VertexInfo2(basePos - normalDir * segWidth, texBottom, color));
            }

            if (vertices.Count < 3) return;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive,
                SamplerState.AnisotropicClamp, DepthStencilState.None,
                RasterizerState.CullNone, null, Matrix.Identity);

            Main.graphics.GraphicsDevice.Textures[0] = tailTexture;
            Main.graphics.GraphicsDevice.DrawUserPrimitives(
                PrimitiveType.TriangleStrip, vertices.ToArray(), 0, vertices.Count - 2);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend,
                SamplerState.AnisotropicClamp, DepthStencilState.None,
                RasterizerState.CullCounterClockwise, null, Matrix.Identity); 
        }
    }
    public struct VertexInfo2 : IVertexType
    {
        // 保持不变
        private static VertexDeclaration _vertexDeclaration = new VertexDeclaration(new VertexElement[3]
        {
            new VertexElement(0,VertexElementFormat.Vector2,VertexElementUsage.Position,0),
            new VertexElement(8,VertexElementFormat.Color,VertexElementUsage.Color,0),
            new VertexElement(12,VertexElementFormat.Vector3,VertexElementUsage.TextureCoordinate,0)
        });
        public Vector2 Position;
        public Color Color;
        public Vector3 TexCoord;
        public VertexInfo2(Vector2 position, Vector3 texCoord, Color color)
        {
            Position = position;
            TexCoord = texCoord;
            Color = color;
        }
        public VertexDeclaration VertexDeclaration => _vertexDeclaration;
    }
}