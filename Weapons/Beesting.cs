using ExtraItemMod.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Content.Items.Weapons
{
    public class Beesting : ModItem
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
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(gold: 1, silver: 50);
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 32;
            Item.useTime = 32;
            Item.UseSound = SoundID.Item1;
            Item.DamageType = DamageClass.Melee;
            Item.damage = 26;
            Item.knockBack = 6.5f;
            Item.crit = 8;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.shootSpeed = 3.95f;
            Item.shoot = ModContent.ProjectileType<BeestingP>();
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
            recipe.AddIngredient(ItemID.BeeWax, 12);   
            recipe.AddIngredient(ItemID.Stinger, 6);    
            recipe.AddTile(TileID.Anvils);              
            recipe.Register();
        }
    }
}
