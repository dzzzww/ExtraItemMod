using ExtraItemMod.Content.Items.Weapons;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Projectiles
{
    internal class JavelinP : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 16; 
            Projectile.height = 16; 
            Projectile.aiStyle = 0; 
            Projectile.friendly = true; 
            Projectile.hostile = false; 
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.light = 0f; // 投射物周围发出多少光
            Projectile.ignoreWater = true; 
            Projectile.tileCollide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }
        public int GravityDelayTimer
        {
            get => (int)Projectile.ai[2];
            set => Projectile.ai[2] = value;
        }
        public float StickTimer
        {
            get => Projectile.localAI[0];
            set => Projectile.localAI[0] = value;
        }
        private const int GravityDelay = 17;
        private void NormalAI()
        {
            GravityDelayTimer++;
            if (GravityDelayTimer >= GravityDelay)
            {
                GravityDelayTimer = GravityDelay;
                Projectile.velocity.X *= 0.98f;
                Projectile.velocity.Y += 0.35f;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(90f);
        }
        public override void AI()
        {
                NormalAI();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.NPCHit15, Projectile.position);
            for (int i = 0; i < 8; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Main.rand.Next(-2, 3), Main.rand.Next(-2, 3));
            if (Projectile.penetrate == 1)
            {
                Projectile.velocity = Vector2.Zero;
                Projectile.tileCollide = false;
                Projectile.timeLeft = 60;
                Projectile.ai[1] = target.whoAmI;
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Dirt,
                    Main.rand.Next(-3, 4), Main.rand.Next(-3, 4));
            }

            Projectile.alpha = 255;
            Projectile.velocity = Vector2.Zero;
            Projectile.tileCollide = false;
            Projectile.Kill();
            return false;
        }
    }
}
