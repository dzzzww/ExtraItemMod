using ExtraItemMod.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Content.Items.Weapons
{
    internal class CopperSpear : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            ItemID.Sets.Spears[Item.type] = true;
        }
        public override void SetDefaults()
        {
            Item.rare = ItemRarityID.Green; // 为物品分配粉红色稀有度
            Item.value = Item.sellPrice(silver: 10); // 物品卖给 NPC 时可获得的钱币数量
            Item.useStyle = ItemUseStyleID.Shoot; // 使用方式（挥动、持握等）
            Item.useAnimation = 32; // 物品使用动画的时长（单位：帧，60帧 = 1秒）
            Item.useTime = 32; // 物品实际使用间隔（单位：帧）
            Item.UseSound = SoundID.Item1; // 使用时播放的音效
            Item.autoReuse = true;
            Item.damage = 9;
            Item.knockBack = 4f;
            Item.crit = 2;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;
            Item.shootSpeed = 2.6f; 
            Item.shoot = ModContent.ProjectileType<CopperSpearP>();
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.CopperBar, 13);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
