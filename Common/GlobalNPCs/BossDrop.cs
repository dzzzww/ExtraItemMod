using ExtraItemMod.Content.Items.Accessories;
using ExtraItemMod.Content.Items.Weapons;
using System.Linq;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common.GlobalNPCs
{   //非专家掉落
    public class BossDrop : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if(npc.type == NPCID.QueenSlimeBoss)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new AlwaysTrue(),
                    ModContent.ItemType<nhzl>(),
                    chanceNumerator: 3,
                    chanceDenominator: 10));
            }
            if (npc.type == NPCID.WallofFlesh)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new AlwaysTrue(),
                     ModContent.ItemType<CursedBloodSkull>(),
                     chanceNumerator: 3,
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
