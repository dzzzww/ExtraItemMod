using JetBrains.Annotations;
using Microsoft.Xna.Framework;
using ExtraItemMod.Projectiles;
using ExtraItemMod.Projectiles.yuanban;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common.GlobalItems
{
    internal class SwordScale :GlobalItem
    {
        public override void SetDefaults(Item item)
        {
            if (item.type == ItemID.BreakerBlade)
            {
                item.scale = 1.8f;
                item.useTime = 45;
                item.useAnimation = 45;
                item.damage = 85;
            }
            if (item.type == ItemID.CobaltSword)
            {
                item.scale = 1.5f;
                item.useTime = 24;
                item.useAnimation = 24;
            }
            if (item.type == ItemID.PalladiumSword)
            {
                item.scale = 1.5f;
                item.useTime = 28;
                item.useAnimation = 28;
            }
            if (item.type == ItemID.MythrilSword)
            {
                item.scale = 1.6f;
                item.useTime = 18;
                item.useAnimation = 18;
            }
            if (item.type == ItemID.OrichalcumSword)
            {
                item.scale = 1.7f;
            }
        }
    }
}
