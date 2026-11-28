using Microsoft.Xna.Framework;
using ExtraItemMod.Projectiles;
using System.Linq;
using System.Threading.Channels;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Content.Items.Weapons
{
    public class FlyingStartChart:ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 17;
            Item.DamageType = DamageClass.Melee;
            Item.width = 30;
            Item.height = 30;
            Item.useTime = 25;          // 使用间隔
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 6f;
            Item.value = Item.sellPrice(silver: 80);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;      // 按住可连续投掷
            Item.noMelee = true;        // 没有挥击近战判定
            Item.noUseGraphic = true;   // 投掷时隐藏手持武器
            Item.shootSpeed = 12f;      // 投掷初速度
            Item.shoot = ModContent.ProjectileType<FlyingStartChartP>();
        }
        public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // 统计当前属于该玩家且类型为 FlyingStartChartP 的活动弹幕数量
            int count = 0;
            foreach (Projectile proj in Main.ActiveProjectiles)
            {
                if (proj.active && proj.owner == player.whoAmI && proj.type == ModContent.ProjectileType<FlyingStartChartP>())
                {
                    count++;
                }
            }
            // 如果已经有两个或以上，阻止发射
            if (count >= 3)
                return false;
            return true; // 或直接 base.Shoot(...)
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.MeteoriteBar, 14);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
