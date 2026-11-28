
using Terraria;
using Terraria.ModLoader;
using ExtraItemMod.Projectiles.Pets;

namespace ExtraItemMod.Buffs.Pets
{
    // 宠物 Buff，用于维持宠物的存在
    public class caidanbuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            // 不显示持续时间（无限时间）
            Main.buffNoTimeDisplay[Type] = true;
            // 标记为装饰性宠物（不影响玩家属性）
            Main.vanityPet[Type] = true;
        }

        // 每帧当 Buff 激活时调用
        public override void Update(Player player, ref int buffIndex)
        {
            // 该辅助方法会自动检查玩家是否已有对应的宠物弹幕，若无则生成一个
            // 第二个参数（unused）在最新版中已过时，但保留写法不影响功能
            bool unused = false;
            player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref unused, ModContent.ProjectileType<caidandanmu>());
        }
    }
}
