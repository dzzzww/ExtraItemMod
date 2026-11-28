using Microsoft.Xna.Framework;
using ExtraItemMod.Projectiles;
using ExtraItemMod.Projectiles.yuanban;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace ExtraItemMod.Common.GlobalItems
{
    internal class GladiusN : GlobalItem
    {
        private int swingCount = 0;   // 挥砍次数 → 奇偶来源
        public override bool InstancePerEntity => true;
        public override void SetDefaults(Item item)
        {
            if (item.type == ItemID.Gladius)
            {
                item.shoot = ModContent.ProjectileType<GladiusStabP>();  // ← 你的新弹幕
                item.shootSpeed = 0f;
                // 隐藏罗马短剑本体，近战伤害交给弹幕
                item.noUseGraphic = true;
                item.noMelee = true;
                item.useStyle = ItemUseStyleID.Shoot;
            }
        }
        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source,
          Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type != ItemID.Gladius)
                return true;
            int projType = ModContent.ProjectileType<GladiusStabP>();
            if (player.ownedProjectileCounts[projType] > 0)
                return false;
            // ai[0] = 0 → 刺(偶数次), 1 → 挥180°(奇数次)
            Projectile.NewProjectile(source, position, velocity, projType,
                damage, knockback, player.whoAmI, ai0: swingCount % 2);
            swingCount++;
            return false;
        }
    }
}
