using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common.Players
{
    internal class PotionSicknessNotifier:ModPlayer
    {
        private bool hadPotionSickness;
        public override void PostUpdateBuffs()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            bool hasPotionSickness = Player.HasBuff(BuffID.PotionSickness);
            if (hadPotionSickness && !hasPotionSickness && !Player.dead)
            {
                SoundEngine.PlaySound(SoundID.Item29, Player.Center);
                CombatText.NewText(Player.getRect(), Color.Red, "药水疾病结束");
            }
            hadPotionSickness = hasPotionSickness;
        }
    }
}
