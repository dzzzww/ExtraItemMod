using Microsoft.Xna.Framework;
using ExtraItemMod.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace ExtraItemMod.Content.Items.Weapons
{
    internal class MythrilStaff : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 68;
            Item.knockBack = 3f;
            Item.DamageType = DamageClass.Magic;
            Item.width = 64;
            Item.height = 64;
            Item.crit = 5;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 48;
            Item.useTime = 48;
            Item.UseSound = SoundID.Item20;
            Item.shootSpeed = 7f;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.shoot = ModContent.ProjectileType<dianhu>();
            Item.autoReuse = true;
            Item.mana = 8;
            Item.rare = 5;
            Item.value = Item.sellPrice(45000);
            Item.value = Item.buyPrice(gold: 6);
            Item.staff[Type] = true; // 这会让使用动画表现为法杖，而不是枪械。
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.MythrilBar, 13);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
