using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ExtraItemMod.Projectiles;

namespace ExtraItemMod.Content.Items.Weapons
{
    public class nhzl:ModItem
    {
        public override void SetDefaults()
        {
            Item.height=64; 
            Item.width=64;
            Item.scale = 1f;
            Item.damage = 49;
            Item.knockBack = 2;
            Item.shootSpeed = 4;
            Item.useTime = 36;
            Item.useAnimation = 36;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.rare = ItemRarityID.Yellow;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item152;
            Item.shoot = ModContent.ProjectileType<nhzlP>();
            Item.DamageType = DamageClass.SummonMeleeSpeed;
            Item.value = Item.buyPrice(gold: 15);
        }
        public override bool MeleePrefix()
        {
            return true;// 允许近战前缀，传奇
        }
    }
}
