using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using System;

namespace ExtraItemMod.Buffs
{
    public class nhzl : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.buffNoTimeDisplay[Type] = false;
            Main.pvpBuff[Type] = false;
            Main.buffNoSave[Type] = false;
            BuffID.Sets.LongerExpertDebuff[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Summon) += 0.20f;
            player.GetArmorPenetration(DamageClass.Generic) += 1;
            player.moveSpeed += 0.15f;
            if (Main.rand.NextBool(3))
            {
                Vector2 spawnPos = player.Center + new Vector2
              (
                Main.rand.NextFloat(-20f, 20f),
                Main.rand.NextFloat(-20f, 20f)
              );
            int dustType = DustID.PurpleCrystalShard;
                Dust dust = Dust.NewDustDirect
                 (
                   spawnPos,                 // 位置
                   4, 4,                     // 生成区域大小（宽、高）
                   dustType,                 // 粒子类型
                   0f, 0f,                   // 初始速度（可后面再赋值）
                   100,                      // 透明度（0~255，0 不透明）
                   default,                  // 颜色（如果是 TintableDust 可指定颜色）
                   Main.rand.NextFloat(0.8f, 1.5f) // 缩放大小
                 );
             dust.noGravity = true;        // 不受重力影响
             dust.velocity = new Vector2
                (
                    Main.rand.NextFloat(-2f, 2f),
                    Main.rand.NextFloat(-2f, 0f)
                ); // 随机速度，向上为主
             dust.fadeIn = 0.2f;           // 淡入效果
            }
        }
    }
}
