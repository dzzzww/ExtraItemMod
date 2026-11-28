using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common.GlobalItems
{
    public class BossBag : GlobalItem
    {
        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (item.type == ItemID.QueenSlimeBossBag)
            {
                itemLoot.Add(ItemDropRule.ByCondition(new AlwaysTrue(),
                    ModContent.ItemType<Content.Items.Weapons.nhzl>(),
                    chanceNumerator: 3,
                    chanceDenominator: 10));
                itemLoot.Add(ItemDropRule.ByCondition(new AlwaysTrue(),
                   ModContent.ItemType<Content.Items.Accessories.RoyalWings>(),
                   chanceNumerator: 2,
                   chanceDenominator: 10));
            }
            if (item.type == ItemID.WallOfFleshBossBag)
            {
                itemLoot.Add(ItemDropRule.ByCondition(new AlwaysTrue(),
                    ModContent.ItemType<Content.Items.Accessories.CursedBloodSkull>(),
                    chanceNumerator: 2,
                    chanceDenominator: 10));
            }
        }
        private class AlwaysTrue : IItemDropRuleCondition
        {
            public bool CanDrop(DropAttemptInfo info) => true;
            public bool CanShowItemDropInUI() => true;
            public string GetConditionDescription() => "";
        }
    }
}
