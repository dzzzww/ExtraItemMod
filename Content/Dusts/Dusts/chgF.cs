using Terraria;
using Terraria.ModLoader;
namespace ExtraItemMod.Content.Dusts
{
    public class chgF : ModDust
    {
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.noLight = false;
            dust.scale = 4f;
        }
        public override void SetStaticDefaults()
        {
        }
    }
}
