using ExtraItemMod.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Content.Items.Weapons
{
    internal class OrichalcumStaff : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 28;
            Item.knockBack = 3f;
            Item.DamageType = DamageClass.Magic;
            Item.width = 64;
            Item.height = 64;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 10;
            Item.useTime = 10;
            Item.crit = 7;
            Item.UseSound = SoundID.Item20;
            Item.shootSpeed = 20f;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.shoot = ModContent.ProjectileType<OrichalcumStaffP>();
            Item.autoReuse = true;
            Item.mana = 3;
            Item.rare = 5;
            Item.value = Item.sellPrice(45000);
            Item.value = Item.buyPrice(gold: 6);
            Item.staff[Type] = true; // 这会让使用动画表现为法杖，而不是枪械。
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.OrichalcumBar, 13);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
