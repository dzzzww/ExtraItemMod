using Terraria;
using Terraria.ModLoader;

namespace ExtraItemMod.Content.Dusts
{
    public class slzdF: ModDust
    {
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.noLight = false;
            dust.scale = 2f;
        }
        public override bool Update(Dust dust)
        {
            dust.position += dust.velocity;
            dust.rotation += dust.velocity.X;
            dust.scale -= 0.1f;
            if (dust.scale < 0.5f)
            {
                dust.active = false;
            }
            else
            {
                float strength = dust.scale / 2f;
                // 暗红光：红多、绿少、蓝极少
                Lighting.AddLight(dust.position, 0.6f * strength, 0.1f * strength, 0.05f * strength);
            }
            return false;
        }
    }
}
