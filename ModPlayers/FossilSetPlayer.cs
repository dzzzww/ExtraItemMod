using Terraria;
using Terraria.ModLoader;
using Terraria.ID;

namespace ExtraItemMod.ModPlayers
{
    public class FossilSetPlayer : ModPlayer
    {
        public bool hasFossilSet = false;
        public bool hasAccessory = false;
        public int lastSpawnTick = -900;   // 记录上次生成弹幕的帧数（初始负值保证第一次可用）

        public override void ResetEffects()
        {
            hasFossilSet = false;
            hasAccessory = false;
        }

        public void UpdateFossilSet()
        {
            bool helmet = Player.armor[0].type == ItemID.FossilHelm;
            bool body = Player.armor[1].type == ItemID.FossilShirt;
            bool legs = Player.armor[2].type == ItemID.FossilPants;
            hasFossilSet = helmet && body && legs;
        }

        // 判断是否满足生成条件（套装+饰品+冷却）
        public bool CanSpawnProjectile
        {
            get
            {
                if (!hasFossilSet || !hasAccessory) return false;
                int currentTick = (int)Main.GameUpdateCount;
                int cooldownFrames = 50;   // 1.5秒 = 90帧（60帧 * 1.5）
                return (currentTick - lastSpawnTick) >= cooldownFrames;
            }
        }

        // 更新冷却时间（生成弹幕后调用）
        public void UpdateSpawnTick()
        {
            lastSpawnTick = (int)Main.GameUpdateCount;
        }
    }
}