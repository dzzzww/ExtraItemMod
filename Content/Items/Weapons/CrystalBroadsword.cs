using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Content.Items.Weapons
{
    internal class CrystalBroadsword:ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 55;
            Item.DamageType = DamageClass.Melee;
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 25;
            Item.crit = 5;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6;
            Item.value = Item.buyPrice(gold: 5);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<Projectiles.CrystalBroadswordP>();
            Item.shootSpeed = 22f;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(4f, -4f); 
        }
        private int swingCounter = 0;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
          Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            swingCounter++;
            if (swingCounter % 2 == 0)
            {
                return base.Shoot(player, source, position, velocity, type, damage, knockback);
            }
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.PearlstoneBlock, 20)
                .AddIngredient(ItemID.CrystalShard, 25)
                .AddIngredient(ItemID.SoulofLight, 5)
                .AddTile(TileID.Anvils)         
                .Register();
        }
    }
}
