using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Common
{
    public class HeatRayTweaks : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
        {
            return entity.type == ProjectileID.HeatRay;
        }
        public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
        {
            // ai[1] 作为反弹计数器，初始为 0
            if (projectile.ai[1] == 0f)
            {
                // 标记已反弹一次，防止后续再次触发
                projectile.ai[1] = 1f;

                // 反转速度，实现反弹效果
                if (projectile.velocity.X != oldVelocity.X)
                    projectile.velocity.X = -oldVelocity.X;
                if (projectile.velocity.Y != oldVelocity.Y)
                    projectile.velocity.Y = -oldVelocity.Y;

                // 返回 false，阻止原版碰墙销毁逻辑
                return false;
            }
            return true;
        }
    }
    public class BoulderTweaks : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
        {
            return entity.type == ProjectileID.Boulder;
        }

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            projectile.velocity *= 2.2f; // 初速度提升 50%
        }

        public override void PostAI(Projectile projectile)
        {
            // 减少重力影响：下落速度往回拉一点
            if (projectile.velocity.Y > 0f)
                projectile.velocity.Y -= 0.12f;
        }
    }
    public class InfluxWaverBeamDraw : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
        {
            return entity.type == ProjectileID.InfluxWaver;
        }
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            projectile.damage = (int)(projectile.damage * 0.4f);
        }
    }
    public class FlowerPowPetal: GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
        {
            return entity.type == ProjectileID.FlowerPowPetal;
        }
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            projectile.damage = (int)(projectile.damage * 1.3f);
        }
    }
}