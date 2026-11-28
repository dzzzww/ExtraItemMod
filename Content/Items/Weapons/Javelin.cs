using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Content.Items.Weapons
{
    internal class Javelin : ModItem
    {
        public override void SetDefaults()
        {
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(silver: 5);
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 25;
            Item.useTime = 25;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.damage = 12;
            Item.knockBack = 2f;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.DamageType = DamageClass.Ranged;
            Item.shootSpeed = 18f;
            Item.shoot = ModContent.ProjectileType<Projectiles.JavelinP>();
        }
        public override void AddRecipes()
        {
            Recipe recipe1 = CreateRecipe();
            recipe1.AddIngredient(ItemID.Wood, 8);
            recipe1.AddIngredient(ItemID.IronBar, 7);
            recipe1.AddTile(TileID.Anvils);
            recipe1.Register();
            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(ItemID.Wood, 8);
            recipe2.AddIngredient(ItemID.LeadBar, 7);
            recipe2.AddTile(TileID.Anvils);
            recipe2.Register();
        }
    }
}
