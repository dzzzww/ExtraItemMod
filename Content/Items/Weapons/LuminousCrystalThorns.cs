using ExtraItemMod.Common.Players;
using ExtraItemMod.Projectiles;
using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Content.Items.Weapons
{
    internal class LuminousCrystalThorns : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 30;
            Item.DamageType = DamageClass.Melee;
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 6;
            Item.value = Item.buyPrice(gold: 5);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.crit = 5;
            Item.shoot = ModContent.ProjectileType<LuminousCrystalThornsP>();
            Item.shootSpeed = 3f;
        }
        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                var dp = player.GetModPlayer<DashPlayer>();
                if (dp.Cooldown > 0) return false;   // 冷却中禁右键
            }
            return base.CanUseItem(player);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                int dir = Math.Sign(velocity.X);
                if (dir == 0) dir = player.direction;   // 鼠标贴脸时的兜底

                player.GetModPlayer<DashPlayer>()
                      .StartDash(dir, duration: 12, speed: 14f, cooldown: 20);

                SoundEngine.PlaySound(
                    SoundID.Item1 with { Pitch = 0.2f, Volume = 0.7f },
                    player.Center);

                return false;
            }
            // 左键：走原版 shoot 发射 LuminousCrystalThornsP
            return true;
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
