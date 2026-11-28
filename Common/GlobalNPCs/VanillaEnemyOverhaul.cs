using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common.GlobalNPCs
{
    // 这个类挂在“所有原版 NPC”上，用来改原版敌怪的数值 / AI / 生成。
    // 用法和你在 Common\GlobalItems\SwordScale.cs 里的 GlobalItem 完全一致。
    internal class VanillaEnemyOverhaul : GlobalNPC
    {
        public override void SetDefaults(NPC npc)
        {
            switch (npc.type)
            {
                case NPCID.Zombie:
                    npc.lifeMax += 10;          
                    npc.damage += 1;            
                    npc.defense += 1;            
                    break;

                case NPCID.DemonEye:
                    npc.lifeMax += 15;
                    npc.damage += 2;
                    npc.velocity *= 1.5f; // 让恶魔之眼移动更快
                    break;
            }
        }
        public override void AI(NPC npc)
        {
            // 示例：让僵尸血量低于 30% 时发狂（加速、变红）
            if (npc.type == NPCID.Zombie)
            {
                float hpRatio = (float)npc.life / (float)npc.lifeMax;
                if (hpRatio < 0.3f)
                {
                    npc.velocity *= 1.01f;
                    npc.damage += 3;
                }
            }
        }

    }
}
