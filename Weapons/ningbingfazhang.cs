using Microsoft.Xna.Framework;
using ExtraItemMod.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace ExtraItemMod.Content.Items.Weapons
{
    public class ningbingfazhang : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 10;
            Item.knockBack = 3f;
            Item.DamageType = DamageClass.Magic;
            Item.width = 64;
            Item.height = 64;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.UseSound = SoundID.Item20;
            Item.shootSpeed = 18f;
            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.shoot = ModContent.ProjectileType<bingzhui>();
            Item.autoReuse = true;
            Item.mana = 4;
            Item.rare = 5;
            Item.value = Item.sellPrice(45000);
            Item.staff[Type] = true; // 这会让使用动画表现为法杖，而不是枪械。
        }
        // 允许右键触发
        public override bool AltFunctionUse(Player player) => true;

        // 根据按键发射不同弹幕
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2) // 右键
            {
                type = ModContent.ProjectileType<xuehua>(); // 右键弹幕
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            }
            else // 左键：发射 3~5 个弹幕，呈随机扇形
            {
                int count = Main.rand.Next(3, 5);          // 3~5 个随机
                float spread = MathHelper.ToRadians(10f);  // 扇形半角 30 度，可调
                float baseAngle = velocity.ToRotation();   // 鼠标方向
                float speed = velocity.Length();

                for (int i = 0; i < count; i++)
                {
                    float randomAngle = Main.rand.NextFloat(-spread, spread);
                    Vector2 newVelocity = speed * Vector2.UnitX.RotatedBy(baseAngle + randomAngle);
                    Vector2 spawnPos = position + Main.rand.NextVector2Circular(4f, 4f); // 轻微随机位置，避免完全重叠

                    Projectile.NewProjectile(source, spawnPos, newVelocity, type, damage, knockback, player.whoAmI);
                }
            }
            return false;
        }
        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (player.altFunctionUse == 2)
                mult *= 1.75f; // 右键耗蓝提高到7
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Shiverthorn, 2);
            recipe.AddIngredient(ItemID.BorealWood, 15);
            recipe.AddIngredient(ItemID.SnowBlock, 8);
            recipe.AddIngredient(ItemID.IceBlock, 8);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}