using ExtraItemMod.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Content.Items.Weapons
{
    public class szcq : ModItem
    {
        public override void SetStaticDefaults()
        {
            // 跳过初始使用动画关联的音效播放，以便我们能在 UseItem 钩子中将其与使用时间绑定。
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            // 让游戏识别我们的新物品为长矛。
            ItemID.Sets.Spears[Item.type] = true;
        }
        public override void SetDefaults()
        {
            Item.rare = ItemRarityID.Green; // 为物品分配粉红色稀有度
            Item.value = Item.sellPrice(silver: 10); // 物品卖给 NPC 时可获得的钱币数量
            Item.useStyle = ItemUseStyleID.Shoot; // 使用方式（挥动、持握等）
            Item.useAnimation = 36; // 物品使用动画的时长（单位：帧，60帧 = 1秒）
            Item.useTime = 36; // 物品实际使用间隔（单位：帧）
            Item.UseSound = SoundID.Item1; // 使用时播放的音效
            Item.autoReuse = true; // 允许玩家按住鼠标左键自动重复使用物品
                // 武器属性
            Item.damage = 7;
            Item.knockBack = 6.5f;
            Item.crit = 4;
            Item.noUseGraphic = true; // 为 true 时，物品在使用时不会显示物品本身的贴图。这对长矛来说是必要的，因为显示的是长矛弹幕，我们不希望同时显示物品本身的贴图。
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true; // 允许物品的动画造成伤害。这很重要，因为长矛实际上是一个弹幕而非物品本身。此设置会禁止此物品的近战命中判定。
            Item.shootSpeed = 3.9f; // 弹幕的速度，单位：像素/帧
            Item.shoot = ModContent.ProjectileType<szcq1>();
        }
        public override bool CanUseItem(Player player)
        {
            // 确保同时最多只能存在一个长矛弹幕，使用 autoReuse 时建议加上此限制
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
        public override bool? UseItem(Player player)
        {
            // 因为我们在使用动画开始时跳过了音效播放，所以必须在物品实际使用时手动播放音效
            if (!Main.dedServ && Item.UseSound.HasValue)
            {
                SoundEngine.PlaySound(Item.UseSound.Value, player.Center);
            }
            return null;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.StoneBlock, 5);
            recipe.AddIngredient(ItemID.Wood, 15);
            recipe.Register();
        }
    }
}
