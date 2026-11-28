using Terraria;
using Terraria.ModLoader;
using Terraria.Audio;
using Terraria.ID;
using ExtraItemMod.Buffs;   // 引用 Buff

namespace ExtraItemMod.ModPlayers
{
    public class ShieldPlayer : ModPlayer
    {
        public bool hasShieldItem = false;
        private bool shieldAvailable = true;
        private int shieldCooldownTimer = 0;

        public override void ResetEffects()
        {
            hasShieldItem = false;
        }

        public override void PostUpdate()
        {
            if (!shieldAvailable)
            {
                if (shieldCooldownTimer > 0)
                {
                    shieldCooldownTimer--;
                    if (shieldCooldownTimer == 0)
                    {
                        shieldAvailable = true;
                        // 冷却结束音效
                        SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);
                    }
                }
            }
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (hasShieldItem && shieldAvailable)
            {
                // 触发护盾效果
                modifiers.FinalDamage *= 0.83f;
                modifiers.Knockback *= 0.15f;

                // 消耗护盾，进入冷却
                shieldAvailable = false;
                shieldCooldownTimer = 240; // 3秒

                // 【新增】添加冷却 Buff，持续 180 帧
                Player.AddBuff(ModContent.BuffType<hdCD>(), 240);

                // 可增加触发特效（如 Dust），此处略
            }
        }
    }
}