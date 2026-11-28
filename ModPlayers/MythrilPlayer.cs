using Terraria;
using Terraria.ModLoader;

namespace ExtraItemMod.ModPlayers
{
    public class MythrilPlayer : ModPlayer
    {
        // 记录上次触发Buff的帧数（初始设为很小的值，让第一次攻击可用）
        public int lastBuffTick = -9999;

        // 检查冷却是否结束：距离上次触发至少过去 12 秒（720帧）
        // Buff持续8秒（480帧）+ 冷却4秒（240帧）= 12秒
        public bool CanTriggerBuff()
        {
            int currentTick = (int)Main.GameUpdateCount;
            return currentTick - lastBuffTick >= 720; // 720帧 = 12秒
        }

        // 更新触发时间
        public void TriggerBuff()
        {
            lastBuffTick = (int)Main.GameUpdateCount;
        }
    }
}