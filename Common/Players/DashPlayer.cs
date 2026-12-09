using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common.Players
{
    public class DashPlayer : ModPlayer
    {
        public int DashTimer;
        public int DashDirection;   // 1 或 -1
        public float DashSpeed;
        public int Cooldown;
        public bool DashActive => DashTimer > 0;

        public void StartDash(int direction, int duration, float speed, int cooldown = 15)
        {
            DashTimer = duration;
            DashDirection = direction;
            DashSpeed = speed;
            Cooldown = duration + cooldown;
        }
        public override void PostUpdate()
        {
            if (Cooldown > 0) Cooldown--;

            if (!DashActive) return;

            // ── 只动 X 轴，Y 轴保持玩家自控 ──
            Player.velocity.X = DashDirection * DashSpeed;
            // ── 无敌帧：每帧刷短时间，dash 结束后自然消退 ──
            Player.immune = true;
            Player.immuneTime = Math.Max(Player.immuneTime, 2);
            Player.immuneNoBlink = true;   // 免闪烁
            // ── 拖尾粒子 ──
            if (Player.whoAmI == Main.myPlayer)
                SpawnDashDust();

            DashTimer--;
        }

        private void SpawnDashDust()
        {
            Vector2 backDir = new Vector2(-DashDirection, 0f);

            // ── 身后主粒子：粉白为主，紫为辅 ──
            for (int i = 0; i < 2; i++)
            {
                Vector2 pos = Player.Center
                    + backDir * Player.width * 0.5f
                    + Main.rand.NextVector2Circular(Player.width * 0.4f, Player.height * 0.4f);

                // 权重：粉 45% / 白 30% / 紫 25%
                int roll = Main.rand.Next(100);
                int dustType;
                float scale;

                if (roll < 45)
                {
                    dustType = DustID.PinkTorch;
                    scale = Main.rand.NextFloat(1.1f, 1.6f);
                }
                else if (roll < 75)
                {
                    dustType = DustID.WhiteTorch;
                    scale = Main.rand.NextFloat(1.0f, 1.5f);
                }
                else
                {
                    dustType = DustID.PurpleTorch;
                    scale = Main.rand.NextFloat(0.8f, 1.2f);  // 辅色略小，退后景
                }

                Dust d = Dust.NewDustPerfect(
                    pos,
                    dustType,
                    backDir * Main.rand.NextFloat(1f, 3f)
                        + new Vector2(0f, Main.rand.NextFloat(-1f, 1f)),
                    100, default,
                    scale);
                d.noGravity = true;
                d.fadeIn = 0.2f;
            }
            // ── 前沿亮粒子：突出"冲刺"瞬间，粉白各半 ──
            if (Main.rand.NextBool())
            {
                Vector2 pos = Player.Center + backDir * Player.width * 0.61f;

                int tipType = Main.rand.NextBool()
                    ? DustID.WhiteTorch
                    : DustID.PinkTorch;

                Dust d = Dust.NewDustPerfect(
                    pos,
                    tipType,
                    backDir * Main.rand.NextFloat(3f, 5f),
                    0, default,
                    Main.rand.NextFloat(1.1f, 1.4f));
                d.noGravity = true;
            }
        }
    }
}