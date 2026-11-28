using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ExtraItemMod.Projectiles;
using ExtraItemMod.ModPlayers;

namespace ExtraItemMod.Content.Items.Accessories
{
    internal class CursedBloodSkull:ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 6,silver: 50);
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var modPlayer = player.GetModPlayer<HPplayer>();
            modPlayer.lifeMax75 = true;
            modPlayer.cursedBloodSkull = true;
        }
    }
}
