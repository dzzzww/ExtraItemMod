using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExtraItemMod.Projectiles
{
    public class BeekeeperP : ModProjectile
    {
        private const string ChainTexturePath = "ExtraItemMod/Projectiles/BeekeeperChain"; // 链条纹理路径
        private static Asset<Texture2D> chainTexture;
        private enum AIState
        {
            Spinning,          // 旋转
            LaunchingForward,  // 向前发射
            Retracting,        // 收回
            UnusedState,       // 未使用状态
            ForcedRetracting,  // 强制收回
            Ricochet,          // 弹跳
            Dropping           // 下落
        }
        private AIState CurrentAIState
        {
            get => (AIState)Projectile.ai[0];
            set => Projectile.ai[0] = (float)value;
        }
        public ref float StateTimer => ref Projectile.ai[1];
        public ref float CollisionCounter => ref Projectile.localAI[0];
        public ref float SpinningStateTimer => ref Projectile.localAI[1];
        // 用于控制蜜蜂生成的计时器（每圈触发一次）
        private float lastBeeSpawnTimer = -12f; // 初始为 -12，保证第一圈生成
        public override void Load()
        {
            chainTexture = ModContent.Request<Texture2D>(ChainTexturePath);
        }

        public override void SetStaticDefaults()
        {
            // 这些设置便于绘制轨迹
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;

            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.scale = 2f;
            Projectile.netImportant = true;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = -1; // 无限穿透
            Projectile.DamageType = DamageClass.Melee;
            Projectile.scale = 1f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10; // 自定义命中冷却
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            bool hasHivePack = false;
            for (int i = 0; i < player.armor.Length; i++)
            {
                if (player.armor[i].type == ItemID.HiveBackpack)
                {
                    hasHivePack = true;
                    break;
                }
            }
            // 如果玩家死亡或被群体控制，则销毁弹幕
            if (!player.active || player.dead || player.noItems || player.CCed || Vector2.Distance(Projectile.Center, player.Center) > 900f)
            {
                Projectile.Kill();
                return;
            }
            if (Main.myPlayer == Projectile.owner && Main.mapFullscreen)
            {
                Projectile.Kill();
                return;
            }
            Vector2 mountedCenter = player.MountedCenter;
            bool doFastThrowDust = false;
            bool shouldOwnerHitCheck = false;
            int launchTimeLimit = 15;  // 弹幕在收回前可以飞行的时间（速度和 shootTimer 将决定链锤的射程）
            float launchSpeed = 14f; // 弹幕的移动速度
            float maxLaunchLength = 750f; // 发射状态下链条能拉伸的最大距离，超过则强制收回
            float retractAcceleration = 3f; // 收回时弹幕向玩家加速的速率
            float maxRetractSpeed = 10f; // 收回时弹幕的最大速度
            float forcedRetractAcceleration = 6f; // 强制收回时弹幕向玩家加速的速率
            float maxForcedRetractSpeed = 30f; // 强制收回时弹幕的最大速度
            float unusedRetractAcceleration = 1f;
            float unusedMaxRetractSpeed = 14f;
            int unusedChainLength = 60;
            int defaultHitCooldown = 10; // 链锤落在地面或收回时的命中间隔
            int spinHitCooldown = 20; // 旋转时的命中间隔
            int movingHitCooldown = 10; // 移动时的命中间隔
            int ricochetTimeLimit = launchTimeLimit + 5;

            // 根据玩家的近战速度缩放速度和加速度，使武器对玩家的速度加成更敏感
            float meleeSpeedMultiplier = player.GetTotalAttackSpeed(DamageClass.Melee);
            launchSpeed *= meleeSpeedMultiplier;
            unusedRetractAcceleration *= meleeSpeedMultiplier;
            unusedMaxRetractSpeed *= meleeSpeedMultiplier;
            retractAcceleration *= meleeSpeedMultiplier;
            maxRetractSpeed *= meleeSpeedMultiplier;
            forcedRetractAcceleration *= meleeSpeedMultiplier;
            maxForcedRetractSpeed *= meleeSpeedMultiplier;
            float launchRange = launchSpeed * launchTimeLimit;
            float maxDroppedRange = launchRange + 160f;
            Projectile.localNPCHitCooldown = defaultHitCooldown;
            switch (CurrentAIState)
            {
                case AIState.Spinning:
                    {
                        shouldOwnerHitCheck = true;
                        if (Projectile.owner == Main.myPlayer)
                        {
                            Vector2 unitVectorTowardsMouse = mountedCenter.DirectionTo(Main.MouseWorld).SafeNormalize(Vector2.UnitX * player.direction);
                            player.ChangeDir((unitVectorTowardsMouse.X > 0f).ToDirectionInt());
                            if (!player.channel) // 如果玩家松开按键，切换到向前发射模式
                            {
                                CurrentAIState = AIState.LaunchingForward;
                                StateTimer = 0f;
                                Projectile.velocity = unitVectorTowardsMouse * launchSpeed + player.velocity;
                                Projectile.Center = mountedCenter;
                                Projectile.netUpdate = true;
                                Projectile.ResetLocalNPCHitImmunity();
                                Projectile.localNPCHitCooldown = movingHitCooldown;
                                break;
                            }
                        }
                        SpinningStateTimer += 1f;
                        if (SpinningStateTimer - lastBeeSpawnTimer >= 12f)
                        {
                            lastBeeSpawnTimer = SpinningStateTimer;
                            // 检查当前蜜蜂数量，不超过6只
                            int beeCount = player.ownedProjectileCounts[ProjectileID.Bee];
                            if (beeCount < 4)
                            {
                                int spawnCount = Main.rand.Next(1, 3); // 1~3只
                                // 确保不超出上限
                                spawnCount = Math.Min(spawnCount, 6 - beeCount);
                                for (int i = 0; i < spawnCount; i++)
                                {
                                    // 蜜蜂生成位置：链球当前位置
                                    Vector2 spawnPos = Projectile.Center;
                                    Vector2 beeVelocity = new Vector2(
                                        Main.rand.NextFloat(-2f, 2f),
                                        Main.rand.NextFloat(-4f, -1f)
                                    );
                                    int bee = Projectile.NewProjectile(
                                        Projectile.GetSource_FromAI(),
                                        spawnPos,
                                        beeVelocity,
                                        ProjectileID.Bee,
                                        Projectile.damage / 4,     // 伤害为武器面板的 1/4
                                        1f,
                                        Projectile.owner,
                                        ai0: 0f
                                    );
                                    // 设置存活时间 3~4 秒（180~240帧）
                                    Main.projectile[bee].timeLeft = Main.rand.Next(180, 241);
                                    // 确保蜜蜂为友好
                                    Main.projectile[bee].friendly = true;
                                    Main.projectile[bee].hostile = false;
                                }
                            }
                            else
                            break;
                            if (hasHivePack)
                            {
                                int giantBeeCount = player.ownedProjectileCounts[ProjectileID.GiantBee];
                                if (giantBeeCount < 2) // 最多2只大蜜蜂
                                {
                                    Vector2 spawnPos = Projectile.Center;
                                    Vector2 giantVelocity = new Vector2(
                                        Main.rand.NextFloat(-2f, 2f),
                                        Main.rand.NextFloat(-4f, -1f)
                                    );
                                    int giantBee = Projectile.NewProjectile(
                                        Projectile.GetSource_FromAI(),
                                        spawnPos,
                                        giantVelocity,
                                        ProjectileID.GiantBee,
                                        Projectile.damage / 2, // 伤害为武器的一半
                                        1.5f,
                                        Projectile.owner
                                    );
                                    Main.projectile[giantBee].timeLeft = Main.rand.Next(240, 361); // 4~6秒
                                    Main.projectile[giantBee].friendly = true;
                                    Main.projectile[giantBee].hostile = false;
                                }
                            }
                        }
                            // 这行代码创建一个围绕玩家不断旋转的单位向量。10f 控制弹幕视觉上围绕玩家旋转的速度
                            Vector2 offsetFromPlayer = new Vector2(player.direction).RotatedBy((float)Math.PI * 10f * (SpinningStateTimer / 60f) * player.direction);

                        offsetFromPlayer.Y *= 0.8f;
                        if (offsetFromPlayer.Y * player.gravDir > 0f)
                        {
                            offsetFromPlayer.Y *= 0.5f;
                        }
                        Projectile.Center = mountedCenter + offsetFromPlayer * 30f + new Vector2(0, player.gfxOffY);
                        Projectile.velocity = Vector2.Zero;
                        Projectile.localNPCHitCooldown = spinHitCooldown; // 设置命中速度为旋转命中速度
                        break;
                    }
                case AIState.LaunchingForward:
                    {
                        if (StateTimer == 0f)
                        {
                            // 发射2~3枚毒刺
                            int Stinger = Main.rand.Next(1, 3);
                            for (int i = 0; i < Stinger; i++)
                            {
                                // 毒刺方向：当前链球速度方向（即发射方向），加上一点随机偏移
                                Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.Zero);
                                if (dir == Vector2.Zero) dir = Vector2.UnitX * player.direction;
                                // 随机偏移角度 ±15度
                                Vector2 spikeDir = dir.RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(-5f, 5f)));
                                float spikeSpeed = Main.rand.NextFloat(6f, 10f);
                                Vector2 spikeVel = spikeDir * spikeSpeed;

                                int spike = Projectile.NewProjectile(
                                    Projectile.GetSource_FromAI(),
                                    Projectile.Center,          // 从链球端发射
                                    spikeVel,
                                    ProjectileID.Stinger,    // 毒刺弹幕（原版）
                                    Projectile.damage / 3,      // 伤害为武器面板的一半
                                    2f,
                                    Projectile.owner
                                );
                                // 毒刺默认是友好的，但确保它不穿透太多
                                Main.projectile[spike].friendly = true;
                                Main.projectile[spike].hostile = false;
                                 Main.projectile[spike].penetrate = 1;
                            }
                        }
                        doFastThrowDust = true;
                        bool shouldSwitchToRetracting = StateTimer++ >= launchTimeLimit;
                        shouldSwitchToRetracting |= Projectile.Distance(mountedCenter) >= maxLaunchLength;
                        if (player.controlUseItem) // 如果玩家点击，切换到下落状态
                        {
                            CurrentAIState = AIState.Dropping;
                            StateTimer = 0f;
                            Projectile.netUpdate = true;
                            Projectile.velocity *= 0.2f;
                            // 这里是 Drippler Crippler 生成其弹幕的地方
                            /*
							if (Main.myPlayer == Projectile.owner)
								Projectile.NewProjectile(Projectile.GetProjectileSource_FromThis(), Projectile.Center, Projectile.velocity, 928, Projectile.damage, Projectile.knockBack, Main.myPlayer);
							*/
                            break;
                        }
                        if (shouldSwitchToRetracting)
                        {
                            CurrentAIState = AIState.Retracting;
                            StateTimer = 0f;
                            Projectile.netUpdate = true;
                            Projectile.velocity *= 0.3f;
                            // 这里也是 Drippler Crippler 生成其弹幕的地方，见上方代码。
                        }
                        player.ChangeDir((player.Center.X < Projectile.Center.X).ToDirectionInt());
                        Projectile.localNPCHitCooldown = movingHitCooldown;
                        break;
                    }
                case AIState.Retracting:
                    {
                        Vector2 unitVectorTowardsPlayer = Projectile.DirectionTo(mountedCenter).SafeNormalize(Vector2.Zero);
                        if (Projectile.Distance(mountedCenter) <= maxRetractSpeed)
                        {
                            Projectile.Kill(); // 当弹幕足够靠近玩家时销毁
                            return;
                        }
                        if (player.controlUseItem) // 如果玩家点击，切换到下落状态
                        {
                            CurrentAIState = AIState.Dropping;
                            StateTimer = 0f;
                            Projectile.netUpdate = true;
                            Projectile.velocity *= 0.2f;
                        }
                        else
                        {
                            Projectile.velocity *= 0.98f;
                            Projectile.velocity = Projectile.velocity.MoveTowards(unitVectorTowardsPlayer * maxRetractSpeed, retractAcceleration);
                            player.ChangeDir((player.Center.X < Projectile.Center.X).ToDirectionInt());
                        }
                        break;
                    }
                // Projectile.ai[0] == 3; 此状态实际未使用，但也许 Terraria 更新会重新加入，也可能无用，所以我保留在此。
                case AIState.UnusedState:
                    {
                        if (!player.controlUseItem)
                        {
                            CurrentAIState = AIState.ForcedRetracting; // 如果玩家轻按，切换到超级收回模式
                            StateTimer = 0f;
                            Projectile.netUpdate = true;
                            break;
                        }
                        float currentChainLength = Projectile.Distance(mountedCenter);
                        Projectile.tileCollide = StateTimer == 1f;
                        bool flag3 = currentChainLength <= launchRange;
                        if (flag3 != Projectile.tileCollide)
                        {
                            Projectile.tileCollide = flag3;
                            StateTimer = Projectile.tileCollide ? 1 : 0;
                            Projectile.netUpdate = true;
                        }
                        if (currentChainLength > unusedChainLength)
                        {

                            if (currentChainLength >= launchRange)
                            {
                                Projectile.velocity *= 0.5f;
                                Projectile.velocity = Projectile.velocity.MoveTowards(Projectile.DirectionTo(mountedCenter).SafeNormalize(Vector2.Zero) * unusedMaxRetractSpeed, unusedMaxRetractSpeed);
                            }
                            Projectile.velocity *= 0.98f;
                            Projectile.velocity = Projectile.velocity.MoveTowards(Projectile.DirectionTo(mountedCenter).SafeNormalize(Vector2.Zero) * unusedMaxRetractSpeed, unusedRetractAcceleration);
                        }
                        else
                        {
                            if (Projectile.velocity.Length() < 6f)
                            {
                                Projectile.velocity.X *= 0.96f;
                                Projectile.velocity.Y += 0.2f;
                            }
                            if (player.velocity.X == 0f)
                            {
                                Projectile.velocity.X *= 0.96f;
                            }
                        }
                        player.ChangeDir((player.Center.X < Projectile.Center.X).ToDirectionInt());
                        break;
                    }
                case AIState.ForcedRetracting:
                    {
                        Projectile.tileCollide = false;
                        Vector2 unitVectorTowardsPlayer = Projectile.DirectionTo(mountedCenter).SafeNormalize(Vector2.Zero);
                        if (Projectile.Distance(mountedCenter) <= maxForcedRetractSpeed)
                        {
                            Projectile.Kill(); // 当弹幕足够靠近玩家时销毁
                            return;
                        }
                        Projectile.velocity *= 0.98f;
                        Projectile.velocity = Projectile.velocity.MoveTowards(unitVectorTowardsPlayer * maxForcedRetractSpeed, forcedRetractAcceleration);
                        Vector2 target = Projectile.Center + Projectile.velocity;
                        Vector2 value = mountedCenter.DirectionFrom(target).SafeNormalize(Vector2.Zero);
                        if (Vector2.Dot(unitVectorTowardsPlayer, value) < 0f)
                        {
                            Projectile.Kill(); // 如果弹幕将越过玩家，则销毁
                            return;
                        }
                        player.ChangeDir((player.Center.X < Projectile.Center.X).ToDirectionInt());
                        break;
                    }
                case AIState.Ricochet:
                    if (StateTimer++ >= ricochetTimeLimit)
                    {
                        CurrentAIState = AIState.Dropping;
                        StateTimer = 0f;
                        Projectile.netUpdate = true;
                    }
                    else
                    {
                        Projectile.localNPCHitCooldown = movingHitCooldown;
                        Projectile.velocity.Y += 0.6f;
                        Projectile.velocity.X *= 0.95f;
                        player.ChangeDir((player.Center.X < Projectile.Center.X).ToDirectionInt());
                    }
                    break;
                case AIState.Dropping:
                    if (!player.controlUseItem || Projectile.Distance(mountedCenter) > maxDroppedRange)
                    {
                        CurrentAIState = AIState.ForcedRetracting;
                        StateTimer = 0f;
                        Projectile.netUpdate = true;
                    }
                    else
                    {
                        Projectile.velocity.Y += 0.8f;
                        Projectile.velocity.X *= 0.95f;
                        player.ChangeDir((player.Center.X < Projectile.Center.X).ToDirectionInt());
                    }
                    break;
            }
            Projectile.direction = (Projectile.velocity.X > 0f).ToDirectionInt();
            Projectile.spriteDirection = Projectile.direction;
            Projectile.ownerHitCheck = shouldOwnerHitCheck; // 防止在没有玩家视线的情况下试图伤害敌人。旋转状态下的自定义碰撞检测代码使此成为必要。

            // 此旋转代码对此链锤是独特的，因为精灵图不是旋转对称的且有尖端。
            bool freeRotation = CurrentAIState == AIState.Ricochet || CurrentAIState == AIState.Dropping;
            if (freeRotation)
            {
                if (Projectile.velocity.Length() > 1f)
                    Projectile.rotation = Projectile.velocity.ToRotation() + Projectile.velocity.X * 0.1f; // 滑行
                else
                    Projectile.rotation += Projectile.velocity.X * 0.1f; // 滚动
            }
            else
            {
                Vector2 vectorTowardsPlayer = Projectile.DirectionTo(mountedCenter).SafeNormalize(Vector2.Zero);
                Projectile.rotation = vectorTowardsPlayer.ToRotation() + MathHelper.PiOver2;
            }
            Projectile.timeLeft = 2; // 确保链锤不会死亡（当链锤落在地面时很有用）
            player.heldProj = Projectile.whoAmI;
            player.SetDummyItemTime(2); // 添加延迟，防止玩家连点链锤
            player.itemRotation = Projectile.DirectionFrom(mountedCenter).ToRotation();
            if (Projectile.Center.X < mountedCenter.X)
            {
                player.itemRotation += (float)Math.PI;
            }
            player.itemRotation = MathHelper.WrapAngle(player.itemRotation);
        }
        public override bool? CanDamage()
        {
            // 旋转模式下的链锤在前 12 帧不会伤害敌人。视觉上这会延迟第一次攻击，直到玩家将链锤完整旋转一圈后才造成伤害。
            if (CurrentAIState == AIState.Spinning && SpinningStateTimer <= 12f)
            {
                return false;
            }
            return base.CanDamage();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            int defaultLocalNPCHitCooldown = 10;
            int impactIntensity = 0;
            Vector2 velocity = Projectile.velocity;
            float bounceFactor = 0.2f;
            if (CurrentAIState == AIState.LaunchingForward || CurrentAIState == AIState.Ricochet)
            {
                bounceFactor = 0.4f;
            }

            if (CurrentAIState == AIState.Dropping)
            {
                bounceFactor = 0f;
            }

            if (oldVelocity.X != Projectile.velocity.X)
            {
                if (Math.Abs(oldVelocity.X) > 4f)
                {
                    impactIntensity = 1;
                }

                Projectile.velocity.X = (0f - oldVelocity.X) * bounceFactor;
                CollisionCounter += 1f;
            }

            if (oldVelocity.Y != Projectile.velocity.Y)
            {
                if (Math.Abs(oldVelocity.Y) > 4f)
                {
                    impactIntensity = 1;
                }

                Projectile.velocity.Y = (0f - oldVelocity.Y) * bounceFactor;
                CollisionCounter += 1f;
            }
            // 这里物块生成尘埃表示被击中
            if (impactIntensity > 0)
            {
                Projectile.netUpdate = true;
                for (int i = 0; i < impactIntensity; i++)
                {
                    Collision.HitTiles(Projectile.position, velocity, Projectile.width, Projectile.height);
                }

                SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            }

            // 如果在收回时卡在物块上则强制收回
            if (CurrentAIState != AIState.UnusedState && CurrentAIState != AIState.Spinning && CurrentAIState != AIState.Ricochet && CurrentAIState != AIState.Dropping && CollisionCounter >= 10f)
            {
                CurrentAIState = AIState.ForcedRetracting;
                Projectile.netUpdate = true;
            }
            return false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            // 链锤使用特殊的碰撞逻辑，当链锤围绕玩家旋转时，可以命中以玩家为中心的椭圆范围内的任何目标。
            // 例如，围绕玩家旋转的弹幕通常不会直接命中玩家身上的蜜蜂，但此代码确保蜜蜂被击中。
            // 此代码使旋转时的命中更加一致，而不依赖于链锤弹幕的实际位置。
            if (CurrentAIState == AIState.Spinning)
            {
                Vector2 mountedCenter = Main.player[Projectile.owner].MountedCenter;
                Vector2 shortestVectorFromPlayerToTarget = targetHitbox.ClosestPointInRect(mountedCenter) - mountedCenter;
                shortestVectorFromPlayerToTarget.Y /= 0.8f; // 使命中区域成为椭圆形。由于此数学计算，垂直命中距离更小。
                float hitRadius = 55f; // 椭圆半长轴的长度（长端）
                return shortestVectorFromPlayerToTarget.Length() <= hitRadius;
            }
            // 其他情况使用常规碰撞逻辑。
            return base.Colliding(projHitbox, targetHitbox);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            // 链锤有一些自定义行为，保留这些以获得与原版链锤相同的体验。

            // 旋转时链锤造成 20% 额外伤害
            if (CurrentAIState == AIState.Spinning)
            {
                modifiers.SourceDamage *= 1.2f;
            }
            // 发射或收回时链锤造成 100% 额外伤害。这是链锤物品提示旨在匹配的伤害，因为这是最常见的攻击模式。
            // 这就是为什么物品有 ItemID.Sets.ToolTipDamageMultiplier[Type] = 2f;
            else if (CurrentAIState == AIState.LaunchingForward || CurrentAIState == AIState.Retracting)
            {
                modifiers.SourceDamage *= 2f;
            }

            // 击退方向始终设置为远离玩家，即使链锤在返回时伤害 NPC
            modifiers.HitDirectionOverride = (Main.player[Projectile.owner].Center.X < target.Center.X).ToDirectionInt();

            // 旋转模式下击退只有 25% 强度
            if (CurrentAIState == AIState.Spinning)
            {
                modifiers.Knockback *= 0.25f;
            }
            // 下落模式下击退只有 50% 强度
            else if (CurrentAIState == AIState.Dropping)
            {
                modifiers.Knockback *= 0.5f;
            }
        }

        // PreDraw 用于在正常绘制弹幕之前绘制链条和轨迹。
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 playerArmPosition = Main.GetPlayerArmPosition(Projectile);

            // 这修复了原版 GetPlayerArmPosition 的一个错误，当走上斜坡时链条绘制不正确。链锤本身由于另一个类似错误仍然绘制不正确。一旦原版错误被修复，应移除这段代码。
            playerArmPosition.Y -= Main.player[Projectile.owner].gfxOffY;

            Rectangle? chainSourceRectangle = null;
            // Drippler Crippler 自定义 sourceRectangle 以循环通过精灵图帧：sourceRectangle = asset.Frame(1, 6);
            float chainHeightAdjustment = 0f; // 使用此值调整链条重叠。

            Vector2 chainOrigin = chainSourceRectangle.HasValue ? (chainSourceRectangle.Value.Size() / 2f) : (chainTexture.Size() / 2f);
            Vector2 chainDrawPosition = Projectile.Center;
            Vector2 vectorFromProjectileToPlayerArms = playerArmPosition.MoveTowards(chainDrawPosition, 4f) - chainDrawPosition;
            Vector2 unitVectorFromProjectileToPlayerArms = vectorFromProjectileToPlayerArms.SafeNormalize(Vector2.Zero);
            float chainSegmentLength = (chainSourceRectangle.HasValue ? chainSourceRectangle.Value.Height : chainTexture.Height()) + chainHeightAdjustment;
            if (chainSegmentLength == 0)
            {
                chainSegmentLength = 10; // 当链条纹理加载时，高度为0会导致无限循环。
            }
            float chainRotation = unitVectorFromProjectileToPlayerArms.ToRotation() + MathHelper.PiOver2;
            int chainCount = 0;
            float chainLengthRemainingToDraw = vectorFromProjectileToPlayerArms.Length() + chainSegmentLength / 2f;

            // 此 while 循环从弹幕到玩家绘制链条纹理，沿路径循环绘制链条纹理
            while (chainLengthRemainingToDraw > 0f)
            {
                // 此代码获取当前图块坐标处的光照
                Color chainDrawColor = Lighting.GetColor((int)chainDrawPosition.X / 16, (int)(chainDrawPosition.Y / 16f));

                // Flaming Mace 和 Drippler Crippler 使用此处的代码绘制自定义精灵图帧和自定义光照。
                // 循环帧：sourceRectangle = asset.Frame(1, 6, 0, chainCount % 6);
                // 此示例展示了 Flaming Mace 的工作原理。它检查 chainCount 并在不同值处更改 chainTexture 和绘制颜色。

                var chainTextureToDraw = chainTexture;
                if (chainCount >= 4)
                {
                    // 使用普通 chainTexture 和光照，无变化
                }
                else if (chainCount >= 2)
                {
                    // 靠近球体，我们绘制自定义链条纹理，并在未点亮时稍微使其发光。
                    chainTextureToDraw = chainTexture;
                    byte minValue = 140;
                    if (chainDrawColor.R < minValue)
                        chainDrawColor.R = minValue;

                    if (chainDrawColor.G < minValue)
                        chainDrawColor.G = minValue;

                    if (chainDrawColor.B < minValue)
                        chainDrawColor.B = minValue;
                }
                else
                {
                    // 非常靠近球体，我们绘制自定义链条纹理并以全亮度发光。
                    chainTextureToDraw = chainTexture;
                    chainDrawColor = Color.White;
                }

                // 此处，我们在坐标处绘制链条纹理
                Main.spriteBatch.Draw(chainTextureToDraw.Value, chainDrawPosition - Main.screenPosition, chainSourceRectangle, chainDrawColor, chainRotation, chainOrigin, 1f, SpriteEffects.None, 0f);

                // chainDrawPosition 沿向量向玩家推进 chainSegmentLength
                chainDrawPosition += unitVectorFromProjectileToPlayerArms * chainSegmentLength;
                chainCount++;
                chainLengthRemainingToDraw -= chainSegmentLength;
            }

            // 向前移动时添加运动轨迹，像大多数链锤那样（如果已经击中物块则不添加轨迹）
            if (CurrentAIState == AIState.LaunchingForward)
            {
                Texture2D projectileTexture = TextureAssets.Projectile[Type].Value;
                Vector2 drawOrigin = new Vector2(projectileTexture.Width * 0.5f, Projectile.height * 0.5f);
                SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                int afterimageCount = Math.Min(Projectile.oldPos.Length - 1, (int)StateTimer);
                for (int k = afterimageCount; k > 0; k--)
                {
                    Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                    Color color = Projectile.GetAlpha(lightColor) * ((float)(Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                    Main.spriteBatch.Draw(projectileTexture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale - k / (float)Projectile.oldPos.Length / 3, spriteEffects, 0f);
                }
            }
            // 在 PreDraw 方法的末尾（return true 之前）添加自定义球部绘制，覆盖默认绘制
            Texture2D ballTexture = TextureAssets.Projectile[Type].Value;
            Vector2 ballDrawPos = Projectile.Center - Main.screenPosition;
            Vector2 ballOrigin = new Vector2(ballTexture.Width / 2f, ballTexture.Height / 2f);
            // 如果你希望微调偏移，可以修改 ballOrigin
            // 例如：ballOrigin = new Vector2(ballTexture.Width / 2f + 4f, ballTexture.Height / 2f + 2f);
            Main.spriteBatch.Draw(ballTexture, ballDrawPos, null, lightColor, Projectile.rotation, ballOrigin, Projectile.scale, SpriteEffects.None, 0f);
            // 然后 return false 阻止默认绘制
            return false;
        }
    }
}
