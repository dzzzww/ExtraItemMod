using Microsoft.Xna.Framework;
using ExtraItemMod.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Content.Items.Weapons
{
    internal class AshWind : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 23;
            Item.knockBack = 3f;
            Item.DamageType = DamageClass.Magic;
            Item.width = 64;
            Item.height = 64;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 38;
            Item.useTime = 38;
            Item.UseSound = SoundID.Item20;
            Item.shootSpeed = 26f;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.shoot = ModContent.ProjectileType<AshWindU>();
            Item.autoReuse = true;
            Item.mana = 4;
            Item.rare = 5;
            Item.value = Item.buyPrice(silver: 75);
            Item.staff[Type] = true;
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[ModContent.ProjectileType<AshWindU>()] == 0;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.LavaBucket, 1);
            recipe.AddIngredient(ItemID.Fireblossom, 2);
            recipe.AddIngredient(ItemID.AshWood, 15);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}