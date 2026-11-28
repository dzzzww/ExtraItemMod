using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using System;

namespace ExtraItemMod.Buffs
{
    public class firstbuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;           
            Main.buffNoTimeDisplay[Type] = false; // true表示无限时长
            Main.pvpBuff[Type] = true;            // PVP中生效
            Main.buffNoSave[Type] = false;        // 退出世界时是否保存
            BuffID.Sets.LongerExpertDebuff[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
              player.moveSpeed += 0.12f;
            // 增加15%移动速度（原版移动速度加成是加法计算）
            // 同时增加最大速度上限（可选）
            //player.maxRunSpeed += 0.12f;
            // 或使用更简单的方式：直接修改加速度相关属性
            // player.accRunSpeed += 0.15f;  // 奔跑速度
        }
    }
}