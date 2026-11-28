using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Content.Items.Weapons
{
    internal class DoubleGun:ModItem
    {
        public override void SetDefaults()
        {
            // 基础属性
            Item.width = 24;                       
            Item.height = 24;                      
            Item.damage = 19;                      
            Item.knockBack = 1f;                   
            Item.crit = 4;                         
            Item.value = Item.buyPrice(gold: 5);   
            Item.rare = ItemRarityID.Blue;        
            Item.useStyle = ItemUseStyleID.Shoot;  
            Item.useTime = 10;                      
            Item.useAnimation = 10;
            Item.DamageType = DamageClass.Ranged;
            Item.autoReuse = false;               
            Item.noMelee = true;                   
            Item.UseSound = SoundID.Item41;        // 手枪音效
            Item.useAmmo = AmmoID.Bullet;          
            Item.shoot = ProjectileID.Bullet;      
            Item.shootSpeed = 7f;                  
        }
        private int shotCounter = 0;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
      Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float spread = MathHelper.ToRadians(3f);
            velocity = velocity.RotatedBy(Main.rand.NextFloat(-spread, spread));
            float offsetY = (shotCounter % 2 == 0) ? -12f : 4f;
            Vector2 forward = Vector2.Normalize(velocity) * 16f;
            Vector2 finalPos = position + new Vector2(0f, offsetY) + forward;
            Projectile.NewProjectile(source, finalPos, velocity, type, damage, knockback, player.whoAmI);
            shotCounter++;
            return false;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(0f, 0f);
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Handgun, 2);
            recipe.Register();
        }
    }
}
