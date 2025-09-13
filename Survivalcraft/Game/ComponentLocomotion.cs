using System;
using System.Linq;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000244 RID: 580
	public class ComponentLocomotion : Component, IUpdateable
	{
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060013E4 RID: 5092 RVA: 0x000C1777 File Offset: 0x000BF977
		// (set) Token: 0x060013E5 RID: 5093 RVA: 0x000C177F File Offset: 0x000BF97F
		public float AccelerationFactor { get; set; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060013E6 RID: 5094 RVA: 0x000C1788 File Offset: 0x000BF988
		// (set) Token: 0x060013E7 RID: 5095 RVA: 0x000C1795 File Offset: 0x000BF995
		public float WalkSpeed
		{
			get
			{
				return this.m_speed.Get();
			}
			set
			{
				this.m_speed.Set(value);
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060013E8 RID: 5096 RVA: 0x000C17A3 File Offset: 0x000BF9A3
		// (set) Token: 0x060013E9 RID: 5097 RVA: 0x000C17AB File Offset: 0x000BF9AB
		public float LadderSpeed { get; set; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x000C17B4 File Offset: 0x000BF9B4
		// (set) Token: 0x060013EB RID: 5099 RVA: 0x000C17BC File Offset: 0x000BF9BC
		public float JumpSpeed { get; set; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060013EC RID: 5100 RVA: 0x000C17C5 File Offset: 0x000BF9C5
		// (set) Token: 0x060013ED RID: 5101 RVA: 0x000C17CD File Offset: 0x000BF9CD
		public float FlySpeed { get; set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060013EE RID: 5102 RVA: 0x000C17D6 File Offset: 0x000BF9D6
		// (set) Token: 0x060013EF RID: 5103 RVA: 0x000C17DE File Offset: 0x000BF9DE
		public float CreativeFlySpeed { get; set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060013F0 RID: 5104 RVA: 0x000C17E7 File Offset: 0x000BF9E7
		// (set) Token: 0x060013F1 RID: 5105 RVA: 0x000C17EF File Offset: 0x000BF9EF
		public float SwimSpeed { get; set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060013F2 RID: 5106 RVA: 0x000C17F8 File Offset: 0x000BF9F8
		// (set) Token: 0x060013F3 RID: 5107 RVA: 0x000C1800 File Offset: 0x000BFA00
		public float TurnSpeed { get; set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x000C1809 File Offset: 0x000BFA09
		// (set) Token: 0x060013F5 RID: 5109 RVA: 0x000C1811 File Offset: 0x000BFA11
		public float LookSpeed { get; set; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x000C181A File Offset: 0x000BFA1A
		// (set) Token: 0x060013F7 RID: 5111 RVA: 0x000C1822 File Offset: 0x000BFA22
		public float InAirWalkFactor { get; set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x000C182B File Offset: 0x000BFA2B
		// (set) Token: 0x060013F9 RID: 5113 RVA: 0x000C1833 File Offset: 0x000BFA33
		public float? SlipSpeed { get; set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x000C183C File Offset: 0x000BFA3C
		// (set) Token: 0x060013FB RID: 5115 RVA: 0x000C1844 File Offset: 0x000BFA44
		public Vector2 LookAngles
		{
			get
			{
				return this.m_lookAngles;
			}
			set
			{
				value.X = MathUtils.Clamp(value.X, 0f - MathUtils.DegToRad(140f), MathUtils.DegToRad(140f));
				value.Y = MathUtils.Clamp(value.Y, 0f - MathUtils.DegToRad(82f), MathUtils.DegToRad(82f));
				if (this.m_lookAngles != value)
				{
					this.SendLookAngles = new Vector2?(value);
				}
				this.m_lookAngles = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x000C18CA File Offset: 0x000BFACA
		// (set) Token: 0x060013FD RID: 5117 RVA: 0x000C18D2 File Offset: 0x000BFAD2
		public int? LadderValue { get; set; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060013FE RID: 5118 RVA: 0x000C18DB File Offset: 0x000BFADB
		// (set) Token: 0x060013FF RID: 5119 RVA: 0x000C18E4 File Offset: 0x000BFAE4
		public Vector2? WalkOrder
		{
			get
			{
				return this.m_walkOrder;
			}
			set
			{
				this.m_walkOrder = value;
				if (this.m_walkOrder != null)
				{
					float num = this.m_walkOrder.Value.LengthSquared();
					if (num > 1f)
					{
						this.m_walkOrder = new Vector2?(this.m_walkOrder.Value / MathUtils.Sqrt(num));
					}
				}
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06001400 RID: 5120 RVA: 0x000C1942 File Offset: 0x000BFB42
		// (set) Token: 0x06001401 RID: 5121 RVA: 0x000C194C File Offset: 0x000BFB4C
		public Vector3? FlyOrder
		{
			get
			{
				return this.m_flyOrder;
			}
			set
			{
				if (this.m_flyOrder != value)
				{
					this.FlyOrderChange = true;
				}
				this.m_flyOrder = value;
				if (this.m_flyOrder != null)
				{
					float num = this.m_flyOrder.Value.LengthSquared();
					if (num > 1f)
					{
						this.m_flyOrder = new Vector3?(this.m_flyOrder.Value / MathUtils.Sqrt(num));
					}
				}
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06001402 RID: 5122 RVA: 0x000C19EE File Offset: 0x000BFBEE
		// (set) Token: 0x06001403 RID: 5123 RVA: 0x000C19F8 File Offset: 0x000BFBF8
		public Vector3? SwimOrder
		{
			get
			{
				return this.m_swimOrder;
			}
			set
			{
				this.m_swimOrder = value;
				if (this.m_swimOrder != null)
				{
					float num = this.m_swimOrder.Value.LengthSquared();
					if (num > 1f)
					{
						this.m_swimOrder = new Vector3?(this.m_swimOrder.Value / MathUtils.Sqrt(num));
					}
				}
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06001404 RID: 5124 RVA: 0x000C1A56 File Offset: 0x000BFC56
		// (set) Token: 0x06001405 RID: 5125 RVA: 0x000C1A5E File Offset: 0x000BFC5E
		public Vector2 TurnOrder
		{
			get
			{
				return this.m_turnOrder;
			}
			set
			{
				this.m_turnOrder = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x000C1A67 File Offset: 0x000BFC67
		// (set) Token: 0x06001407 RID: 5127 RVA: 0x000C1A6F File Offset: 0x000BFC6F
		public Vector2 LookOrder
		{
			get
			{
				return this.m_lookOrder;
			}
			set
			{
				this.m_lookOrder = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x000C1A78 File Offset: 0x000BFC78
		// (set) Token: 0x06001409 RID: 5129 RVA: 0x000C1A85 File Offset: 0x000BFC85
		public float JumpOrder
		{
			get
			{
				return this.m_jumpOrder.Get();
			}
			set
			{
				this.m_jumpOrder.Set(MathUtils.Saturate(value));
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x000C1A98 File Offset: 0x000BFC98
		// (set) Token: 0x0600140B RID: 5131 RVA: 0x000C1AA0 File Offset: 0x000BFCA0
		public float StunTime { get; set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x000C1AA9 File Offset: 0x000BFCA9
		// (set) Token: 0x0600140D RID: 5133 RVA: 0x000C1AB1 File Offset: 0x000BFCB1
		public Vector2? LastWalkOrder { get; set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x000C1ABA File Offset: 0x000BFCBA
		// (set) Token: 0x0600140F RID: 5135 RVA: 0x000C1AC2 File Offset: 0x000BFCC2
		public float LastJumpOrder { get; set; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x000C1ACB File Offset: 0x000BFCCB
		// (set) Token: 0x06001411 RID: 5137 RVA: 0x000C1AD3 File Offset: 0x000BFCD3
		public Vector3? LastFlyOrder { get; set; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x000C1ADC File Offset: 0x000BFCDC
		// (set) Token: 0x06001413 RID: 5139 RVA: 0x000C1AE4 File Offset: 0x000BFCE4
		public Vector3? LastSwimOrder { get; set; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06001414 RID: 5140 RVA: 0x000C1AED File Offset: 0x000BFCED
		// (set) Token: 0x06001415 RID: 5141 RVA: 0x000C1AF5 File Offset: 0x000BFCF5
		public Vector2 LastTurnOrder { get; set; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06001416 RID: 5142 RVA: 0x000C1AFE File Offset: 0x000BFCFE
		// (set) Token: 0x06001417 RID: 5143 RVA: 0x000C1B06 File Offset: 0x000BFD06
		public bool IsCreativeFlyEnabled { get; set; }

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06001418 RID: 5144 RVA: 0x000C1B0F File Offset: 0x000BFD0F
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Locomotion;
			}
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x000C1B14 File Offset: 0x000BFD14
		public virtual void Update(float dt)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				if (this.componentPlayer == null)
				{
					if (this.m_componentCreature.ComponentBody.ChildBodies.Count == 0)
					{
						this.LookAngles = this.NetLookAngles.Get(dt);
						return;
					}
					ComponentBody pb = this.m_componentCreature.ComponentBody.ChildBodies[0];
					if (pb.Player != null && !pb.Player.PlayerData.IsMainPlayer)
					{
						this.LookAngles = this.NetLookAngles.Get(dt);
						return;
					}
				}
				if (this.componentPlayer != null && !this.componentPlayer.PlayerData.IsMainPlayer)
				{
					this.LookAngles = this.NetLookAngles.Get(dt);
					this.NormalMovement(dt);
					return;
				}
			}
			else if (CommonLib.WorkType == WorkType.Server)
			{
				if (this.componentPlayer == null && this.m_componentCreature.ComponentBody.ChildBodies.Count > 0)
				{
					ComponentBody pb2 = this.m_componentCreature.ComponentBody.ChildBodies[0];
					if (pb2.Player != null && !pb2.Player.PlayerData.IsMainPlayer)
					{
						this.LookAngles = this.NetLookAngles.Get(dt);
						return;
					}
				}
				if (this.componentPlayer != null && !this.componentPlayer.PlayerData.IsMainPlayer)
				{
					this.LookAngles = this.NetLookAngles.Get(dt);
					this.NormalMovement(dt);
					return;
				}
			}
			this.SlipSpeed = null;
			if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative)
			{
				this.IsCreativeFlyEnabled = false;
			}
			this.StunTime = MathUtils.Max(this.StunTime - dt, 0f);
			if (this.m_componentCreature.ComponentHealth.Health > 0f && this.StunTime <= 0f)
			{
				Vector3 position = this.m_componentCreature.ComponentBody.Position;
				PlayerStats playerStats = this.m_componentCreature.PlayerStats;
				if (playerStats != null)
				{
					float x = (this.m_lastPosition != null) ? Vector3.Distance(position, this.m_lastPosition.Value) : 0f;
					x = MathUtils.Min(x, 25f * this.m_subsystemTime.PreviousGameTimeDelta);
					playerStats.DistanceTravelled += (double)x;
					if (this.m_componentRider != null && this.m_componentRider.Mount != null)
					{
						playerStats.DistanceRidden += (double)x;
					}
					else
					{
						if (this.m_walking)
						{
							playerStats.DistanceWalked += (double)x;
							this.m_walking = false;
						}
						if (this.m_falling)
						{
							playerStats.DistanceFallen += (double)x;
							this.m_falling = false;
						}
						if (this.m_climbing)
						{
							playerStats.DistanceClimbed += (double)x;
							this.m_climbing = false;
						}
						if (this.m_jumping)
						{
							playerStats.Jumps += 1L;
							this.m_jumping = false;
						}
						if (this.m_swimming)
						{
							playerStats.DistanceSwam += (double)x;
							this.m_swimming = false;
						}
						if (this.m_flying)
						{
							playerStats.DistanceFlown += (double)x;
							this.m_flying = false;
						}
					}
					playerStats.DeepestDive = MathUtils.Max(playerStats.DeepestDive, (double)this.m_componentCreature.ComponentBody.ImmersionDepth);
					playerStats.LowestAltitude = MathUtils.Min(playerStats.LowestAltitude, (double)position.Y);
					playerStats.HighestAltitude = MathUtils.Max(playerStats.HighestAltitude, (double)position.Y);
					playerStats.EasiestModeUsed = (GameMode)MathUtils.Min((int)this.m_subsystemGameInfo.WorldSettings.GameMode, (int)playerStats.EasiestModeUsed);
				}
				this.m_lastPosition = new Vector3?(position);
				this.m_swimBurstRemaining = MathUtils.Saturate(0.1f * this.m_swimBurstRemaining + dt);
				int x2 = Terrain.ToCell(position.X);
				int y = Terrain.ToCell(position.Y + 0.2f);
				int z = Terrain.ToCell(position.Z);
				int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(x2, y, z);
				int num = Terrain.ExtractContents(cellValue);
				Block block = BlocksManager.Blocks[num];
				if (this.LadderSpeed > 0f && this.LadderValue == null && block is LadderBlock && this.m_subsystemTime.GameTime >= this.m_ladderActivationTime && !this.IsCreativeFlyEnabled && this.m_componentCreature.ComponentBody.ParentBody == null)
				{
					int face = LadderBlock.GetFace(Terrain.ExtractData(cellValue));
					if ((face == 0 && this.m_componentCreature.ComponentBody.CollisionVelocityChange.Z > 0f) || (face == 1 && this.m_componentCreature.ComponentBody.CollisionVelocityChange.X > 0f) || (face == 2 && this.m_componentCreature.ComponentBody.CollisionVelocityChange.Z < 0f) || (face == 3 && this.m_componentCreature.ComponentBody.CollisionVelocityChange.X < 0f) || this.m_componentCreature.ComponentBody.StandingOnValue == null)
					{
						this.LadderValue = new int?(cellValue);
						this.m_ladderActivationTime = this.m_subsystemTime.GameTime + 0.20000000298023224;
						this.m_componentCreature.ComponentCreatureSounds.PlayFootstepSound(1f);
					}
				}
				Quaternion rotation = this.m_componentCreature.ComponentBody.Rotation;
				float num2 = MathUtils.Atan2(2f * rotation.Y * rotation.W - 2f * rotation.X * rotation.Z, 1f - 2f * rotation.Y * rotation.Y - 2f * rotation.Z * rotation.Z);
				num2 += (0f - this.TurnSpeed) * this.TurnOrder.X * dt;
				this.m_componentCreature.ComponentBody.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, num2);
				this.LookAngles += this.LookSpeed * this.LookOrder * dt;
				if (this.LadderValue != null)
				{
					this.LadderMovement(dt, cellValue);
				}
				else
				{
					this.NormalMovement(dt);
				}
			}
			else
			{
				this.m_componentCreature.ComponentBody.IsGravityEnabled = true;
				this.m_componentCreature.ComponentBody.IsGroundDragEnabled = true;
				this.m_componentCreature.ComponentBody.IsWaterDragEnabled = true;
			}
			this.LastWalkOrder = this.WalkOrder;
			this.LastFlyOrder = this.FlyOrder;
			this.LastSwimOrder = this.SwimOrder;
			this.LastTurnOrder = this.TurnOrder;
			this.LastJumpOrder = this.JumpOrder;
			this.WalkOrder = null;
			this.FlyOrder = null;
			this.SwimOrder = null;
			this.TurnOrder = Vector2.Zero;
			this.JumpOrder = 0f;
			this.LookOrder = new Vector2(this.m_lookAutoLevelX ? (-10f * this.LookAngles.X / this.LookSpeed) : 0f, this.m_lookAutoLevelY ? (-10f * this.LookAngles.Y / this.LookSpeed) : 0f);
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x000C22B4 File Offset: 0x000C04B4
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemNoise = base.Project.FindSubsystem<SubsystemNoise>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>();
			this.m_componentLevel = base.Entity.FindComponent<ComponentLevel>();
			this.m_componentMount = base.Entity.FindComponent<ComponentMount>();
			this.m_componentRider = base.Entity.FindComponent<ComponentRider>();
			this.IsCreativeFlyEnabled = valuesDictionary.GetValue<bool>("IsCreativeFlyEnabled");
			this.AccelerationFactor = valuesDictionary.GetValue<float>("AccelerationFactor");
			this.WalkSpeed = valuesDictionary.GetValue<float>("WalkSpeed");
			this.LadderSpeed = valuesDictionary.GetValue<float>("LadderSpeed");
			this.JumpSpeed = valuesDictionary.GetValue<float>("JumpSpeed");
			this.CreativeFlySpeed = valuesDictionary.GetValue<float>("CreativeFlySpeed");
			this.FlySpeed = valuesDictionary.GetValue<float>("FlySpeed");
			this.SwimSpeed = valuesDictionary.GetValue<float>("SwimSpeed");
			this.TurnSpeed = valuesDictionary.GetValue<float>("TurnSpeed");
			this.LookSpeed = valuesDictionary.GetValue<float>("LookSpeed");
			this.InAirWalkFactor = valuesDictionary.GetValue<float>("InAirWalkFactor");
			this.m_walkSpeedWhenTurning = valuesDictionary.GetValue<float>("WalkSpeedWhenTurning");
			this.m_minFrictionFactor = valuesDictionary.GetValue<float>("MinFrictionFactor");
			this.m_lookAutoLevelX = valuesDictionary.GetValue<bool>("LookAutoLevelX");
			this.m_lookAutoLevelY = valuesDictionary.GetValue<bool>("LookAutoLevelY");
			if ((this.componentPlayer = base.Entity.FindComponent<ComponentPlayer>()) == null)
			{
				this.WalkSpeed *= this.m_random.Float(0.85f, 1f);
				this.FlySpeed *= this.m_random.Float(0.85f, 1f);
				this.SwimSpeed *= this.m_random.Float(0.85f, 1f);
			}
			this.NetLookAngles = new NetVector2(this.LookAngles);
			if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative && this.IsCreativeFlyEnabled)
			{
				this.IsCreativeFlyEnabled = false;
			}
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x000C250C File Offset: 0x000C070C
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<bool>("IsCreativeFlyEnabled", this.IsCreativeFlyEnabled);
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x000C2520 File Offset: 0x000C0720
		private void NormalMovement(float dt)
		{
			this.m_componentCreature.ComponentBody.IsGravityEnabled = true;
			this.m_componentCreature.ComponentBody.IsGroundDragEnabled = true;
			this.m_componentCreature.ComponentBody.IsWaterDragEnabled = true;
			Vector3 velocity = this.m_componentCreature.ComponentBody.Velocity;
			Vector3 right = this.m_componentCreature.ComponentBody.Matrix.Right;
			Vector3 vector = Vector3.Transform(this.m_componentCreature.ComponentBody.Matrix.Forward, Quaternion.CreateFromAxisAngle(right, this.LookAngles.Y));
			if (this.WalkSpeed > 0f && this.WalkOrder != null)
			{
				if (this.IsCreativeFlyEnabled)
				{
					Vector3 v = new Vector3(this.WalkOrder.Value.X, 0f, this.WalkOrder.Value.Y);
					if (this.FlyOrder != null)
					{
						v += this.FlyOrder.Value;
					}
					Vector3 v2 = (!SettingsManager.HorizontalCreativeFlight || this.m_componentPlayer == null || this.m_componentPlayer.ComponentInput.IsControlledByTouch) ? Vector3.Normalize(vector + 0.1f * Vector3.UnitY) : Vector3.Normalize(vector * new Vector3(1f, 0f, 1f));
					Vector3 v3 = this.CreativeFlySpeed * (right * v.X + Vector3.UnitY * v.Y + v2 * v.Z);
					float num = (v == Vector3.Zero) ? 5f : 3f;
					velocity += MathUtils.Saturate(num * dt) * (v3 - velocity);
					this.m_componentCreature.ComponentBody.IsGravityEnabled = false;
					this.m_componentCreature.ComponentBody.IsGroundDragEnabled = false;
					this.m_flying = true;
				}
				else
				{
					Vector2 value = this.WalkOrder.Value;
					if (this.m_walkSpeedWhenTurning > 0f && MathUtils.Abs(this.TurnOrder.X) > 0.02f)
					{
						value.Y = MathUtils.Max(value.Y, MathUtils.Lerp(0f, this.m_walkSpeedWhenTurning, MathUtils.Saturate(2f * MathUtils.Abs(this.TurnOrder.X))));
					}
					float num2 = this.WalkSpeed;
					if (this.m_componentCreature.ComponentBody.ImmersionFactor > 0.2f)
					{
						num2 *= 0.66f;
					}
					if (value.Y < 0f)
					{
						num2 *= 0.6f;
					}
					if (this.m_componentLevel != null)
					{
						num2 *= this.m_componentLevel.SpeedFactor;
					}
					if (this.m_componentMount != null)
					{
						ComponentRider rider = this.m_componentMount.Rider;
						if (rider != null)
						{
							ComponentClothing componentClothing = rider.Entity.FindComponent<ComponentClothing>();
							if (componentClothing != null)
							{
								num2 *= componentClothing.SteedMovementSpeedFactor;
							}
						}
					}
					Vector3 v4 = value.X * Vector3.Normalize(new Vector3(right.X, 0f, right.Z)) + value.Y * Vector3.Normalize(new Vector3(vector.X, 0f, vector.Z));
					Vector3 vector2 = num2 * v4 + this.m_componentCreature.ComponentBody.StandingOnVelocity;
					float num4;
					if (this.m_componentCreature.ComponentBody.StandingOnValue != null)
					{
						float num3 = MathUtils.Max(BlocksManager.Blocks[Terrain.ExtractContents(this.m_componentCreature.ComponentBody.StandingOnValue.Value)].FrictionFactor, this.m_minFrictionFactor);
						num4 = MathUtils.Saturate(dt * 6f * this.AccelerationFactor * num3);
						if (num3 < 0.25f)
						{
							this.SlipSpeed = new float?(num2 * value.Length());
						}
						this.m_walking = true;
					}
					else
					{
						num4 = MathUtils.Saturate(dt * 6f * this.AccelerationFactor * this.InAirWalkFactor);
						if (this.m_componentCreature.ComponentBody.ImmersionFactor > 0f)
						{
							this.m_swimming = true;
						}
						else
						{
							this.m_falling = true;
						}
					}
					velocity.X += num4 * (vector2.X - velocity.X);
					velocity.Z += num4 * (vector2.Z - velocity.Z);
					Vector3 vector3 = value.X * right + value.Y * vector;
					if (this.m_componentLevel != null)
					{
						vector3 *= this.m_componentLevel.SpeedFactor;
					}
					velocity.Y += 10f * this.AccelerationFactor * vector3.Y * this.m_componentCreature.ComponentBody.ImmersionFactor * dt;
					this.m_componentCreature.ComponentBody.IsGroundDragEnabled = false;
					if (this.m_componentPlayer != null && Time.PeriodicEvent(10.0, 0.0) && (this.m_shoesWarningTime == 0.0 || Time.FrameStartTime - this.m_shoesWarningTime > 300.0) && this.m_componentCreature.ComponentBody.StandingOnValue != null && this.m_componentCreature.ComponentBody.ImmersionFactor < 0.1f)
					{
						bool flag = false;
						int value2 = this.m_componentPlayer.ComponentClothing.GetClothes(ClothingSlot.Feet).LastOrDefault<int>();
						if (Terrain.ExtractContents(value2) == 203)
						{
							flag = (BlocksManager.Blocks[Terrain.ExtractContents(value2)].GetClothingData(Terrain.ExtractData(value2)).MovementSpeedFactor > 1f);
						}
						if (!flag && vector2.LengthSquared() / velocity.LengthSquared() > 0.99f && this.WalkOrder.Value.LengthSquared() > 0.99f)
						{
							this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(base.GetType().Name, 0), Color.White, true, true);
							this.m_shoesWarningTime = Time.FrameStartTime;
						}
					}
				}
			}
			if (this.FlySpeed > 0f && this.FlyOrder != null)
			{
				Vector3 value3 = this.FlyOrder.Value;
				Vector3 v5 = this.FlySpeed * value3;
				velocity += MathUtils.Saturate(2f * this.AccelerationFactor * dt) * (v5 - velocity);
				this.m_componentCreature.ComponentBody.IsGravityEnabled = false;
				this.m_flying = true;
			}
			if (this.SwimSpeed > 0f && this.SwimOrder != null && this.m_componentCreature.ComponentBody.ImmersionFactor > 0.5f)
			{
				Vector3 value4 = this.SwimOrder.Value;
				Vector3 v6 = this.SwimSpeed * value4;
				float num5 = 2f;
				if (value4.LengthSquared() >= 0.99f)
				{
					v6 *= MathUtils.Lerp(1f, 2f, this.m_swimBurstRemaining);
					num5 *= MathUtils.Lerp(1f, 4f, this.m_swimBurstRemaining);
					this.m_swimBurstRemaining -= dt;
				}
				velocity += MathUtils.Saturate(num5 * this.AccelerationFactor * dt) * (v6 - velocity);
				this.m_componentCreature.ComponentBody.IsGravityEnabled = (MathUtils.Abs(value4.Y) <= 0.07f);
				this.m_componentCreature.ComponentBody.IsWaterDragEnabled = false;
				this.m_componentCreature.ComponentBody.IsGroundDragEnabled = false;
				this.m_swimming = true;
			}
			if (this.JumpOrder > 0f && (this.m_componentCreature.ComponentBody.StandingOnValue != null || this.m_componentCreature.ComponentBody.ImmersionFactor > 0.5f) && !this.m_componentCreature.ComponentBody.IsSneaking)
			{
				float num6 = this.JumpSpeed;
				if (this.m_componentLevel != null)
				{
					num6 *= 0.25f * (this.m_componentLevel.SpeedFactor - 1f) + 1f;
				}
				velocity.Y = MathUtils.Min(velocity.Y + MathUtils.Saturate(this.JumpOrder) * num6, num6);
				this.m_jumping = true;
				this.m_componentCreature.ComponentCreatureSounds.PlayFootstepSound(2f);
				this.m_subsystemNoise.MakeNoise(this.m_componentCreature.ComponentBody, 0.25f, 10f);
			}
			if (MathUtils.Abs(this.m_componentCreature.ComponentBody.CollisionVelocityChange.Y) > 3f)
			{
				this.m_componentCreature.ComponentCreatureSounds.PlayFootstepSound(2f);
				this.m_subsystemNoise.MakeNoise(this.m_componentCreature.ComponentBody, 0.25f, 10f);
			}
			this.m_componentCreature.ComponentBody.Velocity = velocity;
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x000C2E98 File Offset: 0x000C1098
		private void LadderMovement(float dt, int value)
		{
			this.m_componentCreature.ComponentBody.IsGravityEnabled = false;
			Vector3 position = this.m_componentCreature.ComponentBody.Position;
			Vector3 velocity = this.m_componentCreature.ComponentBody.Velocity;
			int num = Terrain.ExtractContents(value);
			if (BlocksManager.Blocks[num] is LadderBlock)
			{
				this.LadderValue = new int?(value);
				if (this.WalkOrder != null)
				{
					Vector2 value2 = this.WalkOrder.Value;
					float num2 = this.LadderSpeed * value2.Y;
					velocity.X = 5f * (MathUtils.Floor(position.X) + 0.5f - position.X);
					velocity.Z = 5f * (MathUtils.Floor(position.Z) + 0.5f - position.Z);
					velocity.Y += MathUtils.Saturate(20f * dt) * (num2 - velocity.Y);
					this.m_climbing = true;
				}
				if (this.m_componentCreature.ComponentBody.StandingOnValue != null && this.m_subsystemTime.GameTime >= this.m_ladderActivationTime)
				{
					this.LadderValue = null;
					this.m_ladderActivationTime = this.m_subsystemTime.GameTime + 0.20000000298023224;
				}
			}
			else
			{
				this.LadderValue = null;
				this.m_ladderActivationTime = this.m_subsystemTime.GameTime + 0.20000000298023224;
			}
			if (this.JumpOrder > 0f)
			{
				this.m_componentCreature.ComponentCreatureSounds.PlayFootstepSound(2f);
				velocity += this.JumpSpeed * this.m_componentCreature.ComponentBody.Matrix.Forward;
				this.m_ladderActivationTime = this.m_subsystemTime.GameTime + 0.33000001311302185;
				this.LadderValue = null;
				this.m_jumping = true;
			}
			if (this.IsCreativeFlyEnabled)
			{
				this.m_componentCreature.ComponentCreatureSounds.PlayFootstepSound(1f);
				this.LadderValue = null;
			}
			if (this.m_componentCreature.ComponentBody.ParentBody != null)
			{
				this.LadderValue = null;
			}
			this.m_componentCreature.ComponentBody.Velocity = velocity;
		}

		// Token: 0x04000CD7 RID: 3287
		private SubsystemTime m_subsystemTime;

		// Token: 0x04000CD8 RID: 3288
		private SubsystemNoise m_subsystemNoise;

		// Token: 0x04000CD9 RID: 3289
		private SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000CDA RID: 3290
		private SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000CDB RID: 3291
		private ComponentCreature m_componentCreature;

		// Token: 0x04000CDC RID: 3292
		private ComponentPlayer m_componentPlayer;

		// Token: 0x04000CDD RID: 3293
		private ComponentLevel m_componentLevel;

		// Token: 0x04000CDE RID: 3294
		private ComponentMount m_componentMount;

		// Token: 0x04000CDF RID: 3295
		private ComponentRider m_componentRider;

		// Token: 0x04000CE0 RID: 3296
		private Game.Random m_random = new Game.Random();

		// Token: 0x04000CE1 RID: 3297
		private Vector2? m_walkOrder;

		// Token: 0x04000CE2 RID: 3298
		private Vector3? m_flyOrder;

		// Token: 0x04000CE3 RID: 3299
		private Vector3? m_swimOrder;

		// Token: 0x04000CE4 RID: 3300
		private Vector2 m_turnOrder;

		// Token: 0x04000CE5 RID: 3301
		private Vector2 m_lookOrder;

		// Token: 0x04000CE6 RID: 3302
		private SafeFloat m_jumpOrder = new SafeFloat();

		// Token: 0x04000CE7 RID: 3303
		private bool m_lookAutoLevelX;

		// Token: 0x04000CE8 RID: 3304
		private bool m_lookAutoLevelY;

		// Token: 0x04000CE9 RID: 3305
		private double m_shoesWarningTime;

		// Token: 0x04000CEA RID: 3306
		private float m_walkSpeedWhenTurning;

		// Token: 0x04000CEB RID: 3307
		private float m_minFrictionFactor;

		// Token: 0x04000CEC RID: 3308
		private double m_ladderActivationTime;

		// Token: 0x04000CED RID: 3309
		private float m_swimBurstRemaining;

		// Token: 0x04000CEE RID: 3310
		public Vector2 m_lookAngles;

		// Token: 0x04000CEF RID: 3311
		private Vector3? m_lastPosition;

		// Token: 0x04000CF0 RID: 3312
		private bool m_walking;

		// Token: 0x04000CF1 RID: 3313
		private bool m_falling;

		// Token: 0x04000CF2 RID: 3314
		private bool m_climbing;

		// Token: 0x04000CF3 RID: 3315
		private bool m_jumping;

		// Token: 0x04000CF4 RID: 3316
		private bool m_swimming;

		// Token: 0x04000CF5 RID: 3317
		private bool m_flying;

		// Token: 0x04000CF7 RID: 3319
		private SafeFloat m_speed = new SafeFloat();

		// Token: 0x04000D01 RID: 3329
		public Vector2? SendLookAngles;

		// Token: 0x04000D03 RID: 3331
		public bool FlyOrderChange;

		// Token: 0x04000D0B RID: 3339
		public ComponentPlayer componentPlayer;

		// Token: 0x04000D0C RID: 3340
		public NetVector2 NetLookAngles;
	}
}
