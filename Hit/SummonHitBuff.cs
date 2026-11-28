using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.ModPlayers;

namespace ExtraItemMod.Hit
{
    public class AmethystHitHook : GlobalProjectile
    {
        // 当弹幕击中 NPC 时调用
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (ProjectileID.Sets.IsAWhip[projectile.type])// 检查该弹幕是否是鞭子类型的武器
            {
                Player owner = Main.player[projectile.owner];
                if (owner != null && owner.active)
                {
                    owner.GetModPlayer<AmethystPlayer>().TryApplyBuff();
                }
            }
            base.OnHitNPC(projectile, target, hit, damageDone);
        }
    }
}
