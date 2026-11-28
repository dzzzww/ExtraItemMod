using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.Projectiles.yuanban;

namespace ExtraItemMod.Common.GlobalItems
{
    public class sanchaji : GlobalItem
    {
        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == ItemID.Trident)
            {
                type = ModContent.ProjectileType<hl>();
                velocity *= 1.3f;
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            return true;
            }
            return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
        }

    }
}
