using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    internal class AshWindU : ModProjectile
    {
        private const int CastLength = 38;
        private const int ReleaseFrame = 30;   // 释放帧（略早于结束，避免同帧被 Kill）

        // 贴图默认朝"右上角"(-45°)，瞄准角补 +π/4 让它对准鼠标
        private const float SpriteAngleOffset = MathHelper.PiOver4;
        // 握把相对图片中心的偏移（想让握点更靠左下就加大绝对值）
        private const float GripOffsetX = -24f;
        private const float GripOffsetY = 20f;

        public override void SetDefaults()
        {
            Projectile.width = 72;
            Projectile.height = 72;
            Projectile.friendly = false;     
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Magic;
            base.SetDefaults();
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }
            player.heldProj = Projectile.whoAmI;
            if (Projectile.owner == Main.myPlayer)
                player.itemTime = player.itemAnimation = 2;
            float aimAngle = player.itemRotation;
            if (player.direction < 0)
                aimAngle += MathHelper.Pi;
            Vector2 aimDir = aimAngle.ToRotationVector2();
            Projectile.rotation = aimAngle + SpriteAngleOffset;
            Vector2 handPos = player.RotatedRelativePoint(player.MountedCenter, true);
            Vector2 gripOffset = new Vector2(GripOffsetX + 8f, GripOffsetY - 8f);
            Vector2 rotatedGrip = gripOffset.RotatedBy(Projectile.rotation);
            Projectile.Center = handPos - rotatedGrip;
            Projectile.velocity = Vector2.Zero;   // 位置完全由代码决定

            // ===== 计时 =====
            Projectile.ai[0] += 1f;

            // 只有拥有者端生成伤害弹幕（NewProjectile 会自动同步给其他玩家）
            if (Projectile.owner == Main.myPlayer && (int)Projectile.ai[0] == ReleaseFrame)
                FireBolt(player, aimDir);

            if (Projectile.ai[0] >= CastLength)
                Projectile.Kill();
        }
        private void FireBolt(Player player, Vector2 aimDir)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<AshWindP>()] > 0)
                return;

            Vector2 tip = Projectile.Center + aimDir * 28f;
            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                tip,
                aimDir * 12f,
                ModContent.ProjectileType<AshWindP>(),
                Projectile.damage,
                Projectile.knockBack,
                Projectile.owner);
        }
    }
}