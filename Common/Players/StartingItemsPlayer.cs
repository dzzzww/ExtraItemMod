using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.Content.Items.Accessories;

namespace ExtraItemMod.Common.Players
{
    public class StartingItemsPlayer : ModPlayer
    {
        public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
        {
            // 中核死亡复活时不给，只在全新创建角色时给
            if (mediumCoreDeath)
                return base.AddStartingItems(mediumCoreDeath);

            return new List<Item>
            {
                new Item(ModContent.ItemType<sc>())
            };
        }
        //波涌之刃
        public int lastMeleeHitNPC = -1;
        public int lastMeleeHitTime = -100;
        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (item.type == ItemID.InfluxWaver)
            {
                lastMeleeHitNPC = target.whoAmI;
                lastMeleeHitTime = (int)Main.GameUpdateCount;
            }
        }
    }
}