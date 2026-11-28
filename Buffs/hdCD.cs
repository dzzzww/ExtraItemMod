using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using System;

namespace ExtraItemMod.Buffs
{
    public class hdCD : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;               // 显示为减益（红色背景）
            Main.buffNoSave[Type] = true;           // 退出游戏时不保存
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true; // 护士无法移除
        }
    }
}