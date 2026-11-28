using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    public class jq : ModProjectile
    {
        //停顿帧（下标 0 起算）
        private const int FRAME_4TH = 3;
        private const int FRAME_8TH = 7;
        //音效：前四帧一次，后四帧一次，如此循环 
        //伤害帧：第一帧、第五帧 
        private const int DAMAGE_FRAME_A = 1;
        private const int DAMAGE_FRAME_B = 5;
        //每帧停留时长 
        private const int HOLD_NORMAL = 5;   // 普通帧：停 5 tick
        private const int HOLD_4TH = 8;      // 第四帧：停更久
        private const int HOLD_8TH = 12;     // 第八帧：停最久
        //收尾补帧参数 
        private const int FINISH_SPEED = 2;      // 收尾时每帧只停 2 tick（比平时快）
        private const int FINISH_TAIL_HOLD = 4;  // 补到目标帧后，再显示 4 tick 才销毁
        // 收尾状态（纯视觉阶段）
        private bool finishing;
        private int finishTargetFrame;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 8;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.width = 44;
            Projectile.height = 44;
            Projectile.scale = 4f;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.light = 1f;
            Projectile.timeLeft = 0;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;

            DrawOriginOffsetX = 18;
            DrawOriginOffsetY = 18;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Player player = Main.player[Projectile.owner];
            Vector2 mouseDir = Main.MouseWorld - player.Center;
            if (mouseDir != Vector2.Zero)
                mouseDir.Normalize();
            float visualOffset = 8f;
            drawPos += mouseDir * visualOffset;
            int frameHeight = texture.Height / Main.projFrames[Type];
            Rectangle sourceRect = new Rectangle(0, Projectile.frame * frameHeight, texture.Width, frameHeight);
            Vector2 origin = sourceRect.Size() / 2f;
            SpriteEffects effects = player.direction == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.spriteBatch.Draw(texture, drawPos, sourceRect, lightColor, Projectile.rotation, origin, Projectile.scale, effects, 0f);
            return false;
        }

        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            hitbox.X += 10;
            hitbox.Y += 10;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 6;
            Vector2 mouseDir = Main.MouseWorld - player.Center;
            if (mouseDir != Vector2.Zero)
                mouseDir.Normalize();

            float distance = 40f;
            Projectile.Center = player.Center + mouseDir * distance;

            Projectile.rotation = mouseDir.ToRotation();
            if (player.direction == -1) Projectile.rotation += MathHelper.Pi;

            Projectile.spriteDirection = player.direction;
            Projectile.velocity = mouseDir * 0.01f;

            //  判断是否仍在使用 
            bool channeling = player.channel && !player.CCed && !player.noItems;

            if (!finishing && !channeling)
                BeginFinish();          // 使用时结束 → 不销毁，转入收尾补帧

            if (finishing)
                StepFinish();           // 收尾：快速补到 4 或 8
            else
                StepLoop();             // 正常：8 帧循环
        }

        private void BeginFinish()
        {
            finishing = true;
            Projectile.frameCounter = 0;
            // 没到第四帧 → 补到第四帧；已经到/过了第四帧 → 补到第八帧
            finishTargetFrame = Projectile.frame < FRAME_4TH ? FRAME_4TH : FRAME_8TH;
            // 收尾是纯视觉：关掉伤害，不再命中任何敌人
            Projectile.friendly = false;
            Projectile.netUpdate = true;
        }

        // ---------- 正常循环 ----------
        private void StepLoop()
        {
            int hold;
            if (Projectile.frame == FRAME_4TH) hold = HOLD_4TH;
            else if (Projectile.frame == FRAME_8TH) hold = HOLD_8TH;
            else hold = HOLD_NORMAL;

            Projectile.frameCounter++;
            if (Projectile.frameCounter < hold)
                return;

            Projectile.frameCounter = 0;
            Projectile.frame++;
            if (Projectile.frame >= Main.projFrames[Type])
                Projectile.frame = 0;   // 循环
        }
        private void StepFinish()
        {
            bool atTarget = Projectile.frame >= finishTargetFrame;

            int hold = atTarget ? FINISH_TAIL_HOLD : FINISH_SPEED;

            Projectile.frameCounter++;
            if (Projectile.frameCounter < hold)
                return;

            Projectile.frameCounter = 0;

            if (atTarget)
            {
                Projectile.Kill();
                return;
            }
            Projectile.frame++;
        }

        private static bool IsDamageFrame(int frame)
            => frame == DAMAGE_FRAME_A || frame == DAMAGE_FRAME_B;
        public override bool? CanDamage()
        {
            if (finishing)
                return false;
            return IsDamageFrame(Projectile.frame) ? null : false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
        }
    }
}