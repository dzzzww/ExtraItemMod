using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Terraria.DataStructures;
using System;
using ExtraItemMod.Buffs;
using ExtraItemMod.Hit;
namespace ExtraItemMod.Content.Items.Weapons
{
    public class Feicuigong:ModItem
    {
        public override void SetDefaults()
        {
            Item.SetWeaponValues(13, 1.5f, 13);//伤害，击退，暴击
            Item.useStyle = 5;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Arrow;
            Item.DamageType = DamageClass.Ranged;
            Item.useAnimation = 26;
            Item.useTime = 26;
            Item.shootSpeed = 14f;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item5;
            Item.shoot = 1;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(gold: 1, silver: 20);
        }
         public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
           {
              // Projectile.NewProjectile(source, position, velocity,type, damage, knockback);
            //源,位置，速度，类型，伤害，击退
            int projectileIndex = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);

            // 获取刚生成的投射物实例
            Projectile proj = Main.projectile[projectileIndex];
            ArrowHitBuff arrowBuff = proj.GetGlobalProjectile<ArrowHitBuff>();
            arrowBuff.fromFeiCuiGong = true;
            return false;
           }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-3f,0f);
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.StoneBlock, 10);
            recipe.AddIngredient(ItemID.Emerald, 3);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
