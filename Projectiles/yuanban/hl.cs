using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles.yuanban
{
    public class hl: ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.width = 6;
            Projectile.height = 16;
            Projectile.scale = 1.5f;
            Projectile.tileCollide = false;//穿墙选择
            Projectile.penetrate = 1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            DrawOriginOffsetY = -2;
        }
        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Projectile.timeLeft = 120;
            }
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.velocity *= 0.98f;
            if (Projectile.velocity.Length() < 0.4f)
            {
                Projectile.velocity = Vector2.Zero;
            }
            if (Projectile.ai[0] > 118f)
            {
                Projectile.Kill();
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // 不做任何事，取消默认命中音效
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item54, Projectile.Center);
            for (int i = 0; i < 5; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                    DustID.Water, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            }
        }
    }
    
}
