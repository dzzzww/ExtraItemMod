using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using System;

namespace ExtraItemMod.Buffs
{
    public class zijingzhichu : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;           // false表示是增益
            Main.buffNoTimeDisplay[Type] = false; // true表示无限时长
            Main.pvpBuff[Type] = true;            // PVP中生效
            Main.buffNoSave[Type] = false;        // 退出世界时是否保存
            BuffID.Sets.LongerExpertDebuff[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            // 增加鞭子攻击速度 20%（使用 SummonMeleeSpeed 伤害类的攻速加成）
            player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.20f;

            // 增加鞭子攻击范围 50%（原版范围倍率累加）
            player.whipRangeMultiplier += 0.3f;
        }
    }
}