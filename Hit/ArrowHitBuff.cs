using Terraria;
using Terraria.ModLoader;
using ExtraItemMod.Buffs;
using ExtraItemMod.Projectiles;
using Microsoft.Xna.Framework;

namespace ExtraItemMod.Hit
{
    public class ArrowHitBuff : GlobalProjectile
    {
        public bool fromFeiCuiGong = false;
        public bool fromChg = false;

        public override bool InstancePerEntity => true;

        public override void SetDefaults(Projectile projectile)
        {
            fromFeiCuiGong = false;
            fromChg = false;
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            // 定义 player 变量，放在所有 if 之前，确保全局可用
            Player player = Main.player[projectile.owner];
            if (player == null || !player.active) return;

            // 翡翠弓逻辑
            if (fromFeiCuiGong && projectile.owner == Main.myPlayer)
            {
                player.AddBuff(ModContent.BuffType<firstbuff>(), 300);
            }

            if (fromChg && projectile.owner == Main.myPlayer)
            {
                player.AddBuff(ModContent.BuffType<firstbuff>(), 420);
                var modPlayer = player.GetModPlayer<ChgCooldownPlayer>();
                if (modPlayer.CanSpawnChgP())
                {
                    int damage = 25;
                    if (damage < 1) damage = 1;

                    // ===== 修改点 =====
                    // 1. 生成位置：改为玩家手部位置（或玩家中心）
                    // player.itemLocation 是手部位置（握持物品的位置）
                    Vector2 spawnPos = player.Center + new Vector2(0, 5f);
                    // 或者使用玩家中心：player.Center

                    // 2. 速度方向：指向目标敌人
                    Vector2 direction = target.Center - spawnPos;
                    if (direction != Vector2.Zero)
                        direction.Normalize();

                    float initialSpeed = 14f;   // 初速度
                    Vector2 initialVelocity = direction * initialSpeed;

                    Projectile.NewProjectile(
                        projectile.GetSource_OnHit(target),
                        spawnPos,
                        initialVelocity,
                        ModContent.ProjectileType<chgP>(),
                        damage,
                        projectile.knockBack,
                        projectile.owner
                    );
                    modPlayer.UpdateLastSpawn();
                }
            }
        }
    }

    // 独立冷却管理类，方便其他类调用
    public class ChgCooldownPlayer : ModPlayer
    {
        private int lastSpawnTick = -9999;

        public bool CanSpawnChgP()
        {
            int currentTick = (int)Main.GameUpdateCount;
            int cooldown = 30;   // 30帧 = 0.5秒
            return currentTick - lastSpawnTick >= cooldown;
        }

        public void UpdateLastSpawn()
        {
            lastSpawnTick = (int)Main.GameUpdateCount;
        }
    }
}
