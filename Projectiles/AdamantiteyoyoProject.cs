using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ExtraItemMod.ModPlayers;


namespace ExtraItemMod.Projectiles
{
    internal class AdamantiteyoyoProject : ModProjectile
    {
        // 基础存在时间倍率（每层增加0.5秒）
        private const float TIME_PER_STACK = 90f; // 60帧 = 1秒
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Projectile.type] = 10f;
            // 原版值范围从 3f（木悠悠球）到 16f（奇克悠悠球），默认为 -1f。保留 -1 将使时间无限。
            // 原版值范围从 130f（木悠悠球）到 400f（泰拉悠悠球），默认为 200f。
            ProjectileID.Sets.YoyosMaximumRange[Projectile.type] = 280f;
            // YoyosTopSpeed 是悠悠球弹幕的最高速度。
            // 原版值范围从 9f（木悠悠球）到 17.5f（泰拉悠悠球），默认为 10f。
            ProjectileID.Sets.YoyosTopSpeed[Projectile.type] = 15f;
        }
        public override void AI()
        {
    
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;//无限穿透
            Projectile.scale = 1f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            AdamantitePlayer modPlayer = player.GetModPlayer<AdamantitePlayer>();

            // 增加暴击层数（上限15层）
            modPlayer.AddCritStack();

            // 增加弹幕存在时间：每层 +30帧（0.5秒）
            float extraTime = modPlayer.critStack * TIME_PER_STACK;
            // 延长弹幕存在时间（保留基础时间）
            Projectile.timeLeft = (int)(120 + extraTime); // 基础120帧（2秒）+ 加成
        }

        // 弹幕被击杀时（收回悠悠球）清除暴击加成
        public override void OnKill(int timeLeft)
        {
          
        }
    }
}
