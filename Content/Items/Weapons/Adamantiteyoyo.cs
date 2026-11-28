using ExtraItemMod.Projectiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Content.Items.Weapons
{
    internal class Adamantiteyoyo : ModItem
    {
        public override void SetDefaults()
        {
            Item.height = 24;
            Item.width = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 25; // 所有原版悠悠球的使用时间都是25。
            Item.useAnimation = 25; // 所有原版悠悠球的使用动画时间都是25。
            Item.noMelee = true;
            Item.noUseGraphic = true; // 使用时使物品不可见（弹幕是可见部分）。
            Item.UseSound = SoundID.Item1; // 使用物品时播放的音效
            Item.damage = 58;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.knockBack = 2.5f;//击退
            Item.crit = 4; // 武器造成暴击的百分比几率。默认为4。
            Item.channel = true; // 对于需要按住攻击按钮的物品（例如悠悠球和魔法导弹武器）设置为 true。
            Item.rare = 1;
            Item.value = Item.buyPrice(gold: 6, silver: 15);
            Item.shootSpeed = 26f; // 发射弹幕的速度。		
            Item.shoot = ModContent.ProjectileType<AdamantiteyoyoProject>();
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.AdamantiteBar, 7);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
