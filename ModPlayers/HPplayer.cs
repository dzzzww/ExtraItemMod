using Terraria;
using Terraria.ModLoader;

namespace ExtraItemMod.ModPlayers
{
    public class HPplayer : ModPlayer
    {
        public bool lifeMax75;
        public bool cursedBloodSkull;
        public override void ResetEffects()
        {
            lifeMax75 = false;
            cursedBloodSkull = false;
        }
        public override void PostUpdateEquips()
        {
            if (lifeMax75)
            {
                Player.statLifeMax2 = (int)(Player.statLifeMax2 * 0.75f);
                if (Player.statLife > Player.statLifeMax2)
                    Player.statLife = Player.statLifeMax2;
            }
            if (cursedBloodSkull)
            {
                Player.GetDamage(DamageClass.Generic) += 0.18f;

                float healthPercent = (float)Player.statLife / Player.statLifeMax2;
                if (healthPercent > 0.5f)
                    Player.GetCritChance(DamageClass.Generic) += 7f;
                else
                    Player.GetCritChance(DamageClass.Generic) += 15f;
            }
        }
    }
}