using ExtraItemMod.Projectiles.yuanban;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common.GlobalItems
{
    internal class StaffofEarth:GlobalItem
    {
        public override void SetDefaults(Item item)
        {
            if (item.type == ItemID.StaffofEarth)
            {
                item.damage = 135;
                item.mana = 14;
            }
        }
    }
}
