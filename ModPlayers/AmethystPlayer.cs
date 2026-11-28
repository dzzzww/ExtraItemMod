using Terraria;
using Terraria.ModLoader;
using ExtraItemMod.Buffs;   // 引用自定义Buff的命名空间

namespace ExtraItemMod.ModPlayers
{
    // 这个类用于管理玩家与“紫晶饰品”相关的状态，特别是鞭子命中时的冷却和Buff触发
    public class AmethystPlayer : ModPlayer
    {
        // 标记玩家是否装备了紫晶饰品（由饰品在 UpdateAccessory 中设为 true）
        public bool hasAmethyst = false;

        // 记录上一次成功添加 Buff 时的游戏总帧数（初始为负数，保证第一次触发）
        public int lastWhipBuffTick = -300;

        // 每帧自动调用，重置标志位（因为饰品可能已被卸下）
        public override void ResetEffects()
        {
            hasAmethyst = false;   // 假设未装备，后续若装备则由饰品再次设为 true
        }

        // 尝试添加 Buff，返回 true 表示成功添加，false 表示冷却未到或未装备饰品
        public bool TryApplyBuff()
        {
            // 如果没装备紫晶饰品，直接返回 false
            if (!hasAmethyst) return false;

            // 获取游戏运行至今的总帧数（每帧增加 1，60帧 = 1秒）
            int currentTick = (int)Main.GameUpdateCount;

            // 冷却时间：480 帧 = 8 秒（因为 60帧 * 8 = 480）
            int coolDown = 360;

            // 如果当前帧与上次触发帧的差值 ≥ 冷却帧数，说明冷却已过，可以再次触发
            if (currentTick - lastWhipBuffTick >= coolDown)
            {
                // 更新上次触发帧为当前帧，以便下一次冷却计算
                lastWhipBuffTick = currentTick;

                // 给玩家添加自定义 Buff "zijingzhichu"，持续 180 帧 = 3 秒
                Player.AddBuff(ModContent.BuffType<zijingzhichu>(), 180);

                // 返回 true 表示成功添加 Buff
                return true;
            }

            // 冷却尚未结束，无法添加 Buff
            return false;
        }
    }
}