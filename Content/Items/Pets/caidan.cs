using ExtraItemMod.Buffs.Pets;
using ExtraItemMod.Projectiles.Pets;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Content.Items.Pets
{
    // 宠物召唤物品，使用后会给玩家添加对应的宠物 Buff
    public class caidan : ModItem
    {
        public override void SetDefaults()
        {
            // 复制原版“飞鱼”物品的基础属性（使用时间、稀有度等）
            Item.CloneDefaults(ItemID.ZephyrFish);

            // 设置召唤时生成的弹幕（即宠物本体）
            Item.shoot = ModContent.ProjectileType<caidandanmu>();
            // 设置使用物品时给玩家添加的 Buff
            Item.buffType = ModContent.BuffType<caidanbuff>();
        }

        // 当玩家使用该物品时触发
        public override bool? UseItem(Player player)
        {
            // 仅对本地玩家生效（避免联机时重复添加）
            if (player.whoAmI == Main.myPlayer)
            {
                // 添加宠物 Buff，持续 3600 帧（60秒）
                player.AddBuff(Item.buffType, 3600);
            }
            return true;
        }
    }
}
