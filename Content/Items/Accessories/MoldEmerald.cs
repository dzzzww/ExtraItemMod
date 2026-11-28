using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ExtraItemMod.Content.Items.Materials;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Audio;
using Terraria.ModLoader;
namespace ExtraItemMod.Content.Items.Accessories
{
    public class MoldEmerald : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 64;
            Item.accessory = true;          // 标记为饰品
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = 4;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // 增加移动速度（例如 15%）
            player.moveSpeed *= 1.1f;
            player.maxRunSpeed *= 1.1f;// 最大跑速 +1（单位：mph）
            // 增加跳跃速度（影响跳跃初速度，值越大跳得越高越快）
            player.jumpSpeedBoost += 1.3f;
            if (player.velocity.Length() > 3f && player.velocity.Y == 0f)
            {
                // 将固定间隔改为随机间隔，让排布更自然
                if (Main.rand.NextBool(3)) // 每帧有 12.5% 的概率生成一个粒子100/n
                {
                    // 位置：玩家脚底横向随机
                    Vector2 spawnPos = player.BottomLeft + new Vector2(
                        Main.rand.NextFloat(player.width),
                        0f
                    );

                    // 速度：Y 分量在 -1.5 到 -3.0 之间随机 → 决定了粒子浮起的高度
                    Vector2 velocity = new Vector2(
                        Main.rand.NextFloat(-0.5f, 0.5f),  // 轻微的水平漂移，更自然
                        Main.rand.NextFloat(-3.0f, -1.5f)  // 向上飘的速度随机
                    );

                    // 大小：0.8 ~ 1.5 倍随机 → 排布感更丰富
                    float scale = Main.rand.NextFloat(0.8f, 1.5f);

                    Dust.NewDustPerfect(
                        spawnPos,
                        DustID.Clentaminator_Green,
                        velocity,
                        0, default, scale
                    );
                }
                if (player.miscCounter % 12 == 0) // 每12帧播放一次
                {
                    SoundEngine.PlaySound(SoundID.Run, player.BottomLeft);
                }
              }
          }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<Mold>(), 1);
            recipe.AddIngredient(ItemID.Emerald, 3);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
