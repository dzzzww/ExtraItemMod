using Terraria;
using Terraria.ModLoader;

namespace ExtraItemMod.ModPlayers
{
    public class AdamantitePlayer : ModPlayer
    {
        public int critStack = 0;          // 当前暴击层数
        public bool hasAdamantiteYoyo = false; // 是否在挥舞精金悠悠球
        private int decayTimer = 0;

        public override void ResetEffects()
        {
            // 每帧重置标志，由弹幕重新设置
            hasAdamantiteYoyo = false;
        }

        // 增加暴击层数（最多15层）
        public void AddCritStack()
        {
            if (critStack < 12)
                critStack++;
        }

        // 清除暴击加成（收回悠悠球时调用）
        public void ClearCritStack()
        {

        }

        // 获取当前暴击加成数值（每层+1%暴击率）
        public int GetCritBonus()
        {
            return critStack; // 0~15
        }

        // ---- 新增：应用暴击加成 ----
        public override void PostUpdate()
        {
            // ---- 衰减逻辑：每秒减少 3 层（每 20 帧减少 1 层） ----
            if (critStack > 0)
            {
                decayTimer++;
                if (decayTimer >= 20) // 20帧 = 1/3秒，即每秒减少3层
                {
                    decayTimer = 0;
                    critStack--;
                    if (critStack < 0) critStack = 0;
                }
            }

            // ---- 应用加成（只要层数 > 0） ----
            if (critStack > 0)
            {
                // 每层 +1% 近战暴击率
                Player.GetCritChance(DamageClass.Melee) += critStack;
                // 每层 +1% 近战伤害
                Player.GetDamage(DamageClass.Melee) += critStack * 0.01f;
            }
        }
    }
}