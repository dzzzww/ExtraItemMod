using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System.Security;

namespace ExtraItemMod.Common.GlobalNPCs
{
    public class BossStatTweaks : GlobalNPC
    {
        public override void SetDefaults(NPC npc)
        {
            if (npc.type == NPCID.EyeofCthulhu)
            {
                npc.lifeMax += 400;      
                npc.damage = +6;         
                npc.defense = +5;        
                npc.scale = 1f;        
            }
            if (npc.type == NPCID.KingSlime)
            {
                npc.lifeMax += 200;
                npc.damage = 46;
            }
            if (npc.type == NPCID.EaterofWorldsHead)
            {
                npc.lifeMax += 50;
                npc.defense += 2;
            }
            if (npc.type == NPCID.EaterofWorldsBody)
            {
                npc.lifeMax += 50;
                npc.defense += 2;
            }
            if (npc.type == NPCID.EaterofWorldsTail)
            {
                npc.lifeMax += 50;
                npc.defense += 2;
            }
            if (npc.type == NPCID.BrainofCthulhu)
            {
                npc.lifeMax += 100;
                npc.defense += 2;
                npc.knockBackResist = 0f;
            }
            if (npc.type == NPCID.QueenBee)
            {
                npc.lifeMax += 300;
                npc.damage += 5;
            }
            if (npc.type == NPCID.SkeletronHead)
            {
                npc.lifeMax += 300;
                npc.damage += 5;
            }
            if (npc.type == NPCID.SkeletronHand)
            {
                npc.lifeMax += 150;
                npc.damage += 5;
                npc.defense += 8;
            }
            if (npc.type == NPCID.QueenSlimeBoss)
            {
                npc.lifeMax += 500;
                npc.damage += 6;
                npc.defense += 4;
            }
            if (npc.type == NPCID.Retinazer)
            {
                npc.lifeMax += 250;
                npc.damage += 6;
                npc.defense += 4;
            }
            if (npc.type == NPCID.Spazmatism)
            {
                npc.lifeMax += 250;
                npc.damage += 6;
                npc.defense += 4;
            }
            if (npc.type == NPCID.SkeletronPrime)
            {
                npc.lifeMax += 500;
                npc.damage += 8;
                npc.defense += 12;
            }
            if (npc.type == NPCID.TheDestroyerBody)
            {
                npc.damage += 16;
            }
            if (npc.type == NPCID.MartianSaucer)
            {
                npc.lifeMax += 800;
                npc.damage += 8;
                npc.defense += 12;
            }
            if (npc.type == NPCID.PirateShipCannon)
            {
                npc.lifeMax += 400;
            }
            if (npc.type == NPCID.MoonLordHand)
            {
                npc.lifeMax += 1200;
                npc.damage += 12;
            }
            if (npc.type == NPCID.MoonLordHead)
            {
                npc.lifeMax += 400;
                npc.damage += 12;
            }
        }
        public override void PostAI(NPC npc)
        {

        }
    }
}