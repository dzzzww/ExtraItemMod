using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace ExtraItemMod.Common.GlobalItems
{
    internal class RepeaterN : GlobalItem
    {
        private static readonly HashSet<int> CrossbowIDs = new HashSet<int>
        {
            ItemID.AdamantiteRepeater,
            ItemID.CobaltRepeater,
            ItemID.PalladiumRepeater,
            ItemID.MythrilRepeater,
            ItemID.OrichalcumRepeater,
            ItemID.TitaniumRepeater,
            ItemID. HallowedRepeater,
            ItemID. ChlorophyteShotbow
        };
        public override void SetDefaults(Item item)
        {
            // 只处理弩
            if (!CrossbowIDs.Contains(item.type))
                return;

            // 1. 射速变慢：使用时间增加 40%（数值可自行调整）
            item.useTime = (int)(item.useTime * 1.6f);
            // 同步 useAnimation，避免动画卡顿
            item.useAnimation = item.useTime;

            // 2. 箭矢飞行速度提高 40%
            item.shootSpeed *= 5f;
            item.knockBack *= 1.1f;
            item.damage += 24; 
            item.crit += 14;

            if (item.type == ItemID.TitaniumRepeater)
            {
                item.shootSpeed += 1f;
                item.damage += 6;
            }
                if (item.type == ItemID.HallowedRepeater)
            {
                item.shootSpeed += 2f;
                item.damage += 6;
                item.crit += 4;
            }
            if (item.type == ItemID.ChlorophyteShotbow)
            {
                item.shootSpeed += 5f;
                item.useTime += 2;
                item.damage += 6;
            }
        }
    }
}
