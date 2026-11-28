using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Projectiles
{
    public class Shedan : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            int v = 5;
            Main.projFrames[Projectile.type] = v;
            //ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
            //Type 这个弹幕在手持时，不要应用玩家的垂直偏移。
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.width = 120;
            Projectile.height = 80;
            Projectile.scale = 1f;
            Projectile.friendly = true;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;//穿墙选择
            Projectile.light = 1f;
            Main.projFrames[Projectile.type] = 5;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1.0f, 0.2f, 0.85f);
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
            if (Projectile.ai[0] > 120f)
            {
                Projectile.Kill();
            }
            if (Projectile.ai[0] >= 77f)
            {
                Projectile.velocity *= 0.89f; 
            }
            SpawnShadowFlameParticles();
            int animationSpeed = 8;//每帧停留的更新次数（数值越大动画越慢）
            Projectile.frameCounter++;

            // 3. 当计时器达到设定的动画速度时，切换帧
            if (Projectile.frameCounter >= animationSpeed)
            {
                Projectile.frameCounter = 0;      // 重置计时器
                Projectile.frame++;               // 切换到下一帧

                // 4. 如果已经是最后一帧了，则让剑气消失
                if (Projectile.frame >= Main.projFrames[Projectile.type])
                {
                    Projectile.frame = 0;      // xunhuan
                }
            }
        }
        private void SpawnShadowFlameParticles()//附魔
        {
            if (Main.rand.NextBool(2))
            {
                Dust shadowFlameDust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Shadowflame,
                    0f, 0f, 100, default, 1.5f);
                shadowFlameDust.noGravity = true;
                shadowFlameDust.velocity *= 0.5f;
                shadowFlameDust.velocity += Projectile.velocity * 0.1f;
                shadowFlameDust.fadeIn = 1.2f;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            // （60帧=1秒）
            target.AddBuff(BuffID.ShadowFlame, 300);
            if (target.life<=0)
            {
                SoundEngine.PlaySound(SoundID.DD2_GoblinBomb, Projectile.Center);
            }
            else
            {
                SoundEngine.PlaySound(SoundID.Item70, Projectile.Center);
            }
                for (int i = 0; i < 20; i++)
                {
                    Dust hitDust = Dust.NewDustDirect(
                        target.position,
                        target.width,
                        target.height,
                        DustID.Shadowflame,
                        0f, 0f, 100, default, 2f);

                    hitDust.velocity = Vector2.UnitY.RotatedByRandom(MathHelper.TwoPi) * Main.rand.NextFloat(3f, 6f);
                    hitDust.noGravity = true;
                }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            base.OnTileCollide(oldVelocity);
            SpawnShadowFlameParticles();
            SoundEngine.PlaySound(SoundID.Item70, Projectile.Center);
            for (int i = 0; i < 10; i++)
            {
                Dust LightDust = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2. Zero, 100, Color.Orange, 1.5f);
                LightDust.noGravity = true;
                LightDust.fadeIn = 1.4f;
            }
        Projectile.Kill();
            return false;
        }
    }
}
