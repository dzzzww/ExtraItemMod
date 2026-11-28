using Microsoft.Xna.Framework;
using ExtraItemMod.Projectiles;
using ExtraItemMod.Projectiles.yuanban;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common.GlobalItems
{
    internal class FlowerPow:GlobalItem
    {
        public override void SetDefaults(Item item)
        {
            if (item.type == ItemID.FlowerPow)
            {
                item.useAnimation -= 6;
                item.useTime -= 6;
                item.shootSpeed += 4f;
            }
        }
    }
}
