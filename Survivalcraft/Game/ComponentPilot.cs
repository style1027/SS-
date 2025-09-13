using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200024F RID: 591
	public class ComponentPilot : Component, IUpdateable
	{
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x000C7449 File Offset: 0x000C5649
		// (set) Token: 0x060014C6 RID: 5318 RVA: 0x000C7451 File Offset: 0x000C5651
		public Vector3? Destination { get; set; }

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x000C745A File Offset: 0x000C565A
		// (set) Token: 0x060014C8 RID: 5320 RVA: 0x000C7462 File Offset: 0x000C5662
		public float Speed { get; set; }

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x000C746B File Offset: 0x000C566B
		// (set) Token: 0x060014CA RID: 5322 RVA: 0x000C7473 File Offset: 0x000C5673
		public float Range { get; set; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x000C747C File Offset: 0x000C567C
		// (set) Token: 0x060014CC RID: 5324 RVA: 0x000C7484 File Offset: 0x000C5684
		public bool IgnoreHeightDifference { get; set; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x000C748D File Offset: 0x000C568D
		// (set) Token: 0x060014CE RID: 5326 RVA: 0x000C7495 File Offset: 0x000C5695
		public bool RaycastDestination { get; set; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x000C749E File Offset: 0x000C569E
		// (set) Token: 0x060014D0 RID: 5328 RVA: 0x000C74A6 File Offset: 0x000C56A6
		public bool TakeRisks { get; set; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060014D1 RID: 5329 RVA: 0x000C74AF File Offset: 0x000C56AF
		// (set) Token: 0x060014D2 RID: 5330 RVA: 0x000C74B7 File Offset: 0x000C56B7
		public ComponentBody DoNotAvoidBody { get; set; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060014D3 RID: 5331 RVA: 0x000C74C0 File Offset: 0x000C56C0
		// (set) Token: 0x060014D4 RID: 5332 RVA: 0x000C74C8 File Offset: 0x000C56C8
		public bool IsStuck { get; set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060014D5 RID: 5333 RVA: 0x000C74D1 File Offset: 0x000C56D1
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x000C74D4 File Offset: 0x000C56D4
		public void SetDestination(Vector3? destination, float speed, float range, bool ignoreHeightDifference, bool raycastDestination, bool takeRisks, ComponentBody doNotAvoidBody)
		{
			bool flag = true;
			if (this.Destination != null && destination != null)
			{
				Vector3 v = Vector3.Normalize(this.Destination.Value - this.m_componentCreature.ComponentBody.Position);
				if (Vector3.Dot(Vector3.Normalize(destination.Value - this.m_componentCreature.ComponentBody.Position), v) > 0.5f)
				{
					flag = false;
				}
			}
			if (flag)
			{
				this.IsStuck = false;
				this.m_lastStuckCheckPosition = null;
				this.m_aboveBelowTime = null;
			}
			this.Destination = destination;
			this.Speed = speed;
			this.Range = range;
			this.IgnoreHeightDifference = ignoreHeightDifference;
			this.RaycastDestination = raycastDestination;
			this.TakeRisks = takeRisks;
			this.DoNotAvoidBody = doNotAvoidBody;
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x000C75AC File Offset: 0x000C57AC
		public void Stop()
		{
			this.SetDestination(null, 0f, 0f, false, false, false, null);
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x000C75D8 File Offset: 0x000C57D8
		public void Update(float dt)
		{
			if (this.m_subsystemTime.GameTime >= this.m_nextUpdateTime)
			{
				this.m_nextUpdateTime = this.m_subsystemTime.GameTime + (double)this.m_random.Float(0.09f, 0.11f);
				this.m_walkOrder = null;
				this.m_flyOrder = null;
				this.m_swimOrder = null;
				this.m_turnOrder = Vector2.Zero;
				this.m_jumpOrder = 0f;
				if (this.Destination != null)
				{
					Vector3 position = this.m_componentCreature.ComponentBody.Position;
					Vector3 forward = this.m_componentCreature.ComponentBody.Matrix.Forward;
					Vector3 v = this.AvoidNearestBody(position, this.Destination.Value);
					Vector3 vector = v - position;
					float num = vector.LengthSquared();
					Vector2 vector2 = new Vector2(v.X, v.Z) - new Vector2(position.X, position.Z);
					float num2 = vector2.LengthSquared();
					float x = Vector2.Angle(forward.XZ, vector.XZ);
					float num3 = ((this.m_componentCreature.ComponentBody.CollisionVelocityChange * new Vector3(1f, 0f, 1f)).LengthSquared() > 0f && this.m_componentCreature.ComponentBody.StandingOnValue != null) ? 0.15f : 0.4f;
					if (this.m_subsystemTime.GameTime >= this.m_lastStuckCheckTime + (double)num3 || this.m_lastStuckCheckPosition == null)
					{
						this.m_lastStuckCheckTime = this.m_subsystemTime.GameTime;
						if (MathUtils.Abs(x) > MathUtils.DegToRad(20f) || this.m_lastStuckCheckPosition == null || Vector3.Dot(position - this.m_lastStuckCheckPosition.Value, Vector3.Normalize(vector)) > 0.2f)
						{
							this.m_lastStuckCheckPosition = new Vector3?(position);
							this.m_stuckCount = 0;
						}
						else
						{
							this.m_stuckCount++;
						}
						this.IsStuck = (this.m_stuckCount >= 4);
					}
					if (this.m_componentCreature.ComponentLocomotion.FlySpeed > 0f && (num > 9f || vector.Y > 0.5f || vector.Y < -1.5f || (this.m_componentCreature.ComponentBody.StandingOnValue == null && this.m_componentCreature.ComponentBody.ImmersionFactor == 0f)) && this.m_componentCreature.ComponentBody.ImmersionFactor < 1f)
					{
						float y = MathUtils.Min(0.08f * vector2.LengthSquared(), 12f);
						Vector3 v2 = v + new Vector3(0f, y, 0f);
						Vector3 value2 = this.Speed * Vector3.Normalize(v2 - position);
						value2.Y = MathUtils.Max(value2.Y, -0.5f);
						this.m_flyOrder = new Vector3?(value2);
						this.m_turnOrder = new Vector2(MathUtils.Clamp(x, -1f, 1f), 0f);
					}
					else if (this.m_componentCreature.ComponentLocomotion.SwimSpeed > 0f && this.m_componentCreature.ComponentBody.ImmersionFactor > 0.5f)
					{
						Vector3 value3 = this.Speed * Vector3.Normalize(v - position);
						value3.Y = MathUtils.Clamp(value3.Y, -0.5f, 0.5f);
						this.m_swimOrder = new Vector3?(value3);
						this.m_turnOrder = new Vector2(MathUtils.Clamp(x, -1f, 1f), 0f);
					}
					else if (this.m_componentCreature.ComponentLocomotion.WalkSpeed > 0f)
					{
						if (this.IsTerrainSafeToGo(position, vector))
						{
							this.m_turnOrder = new Vector2(MathUtils.Clamp(x, -1f, 1f), 0f);
							if (num2 > 1f)
							{
								this.m_walkOrder = new Vector2?(new Vector2(0f, MathUtils.Lerp(this.Speed, 0f, MathUtils.Saturate((MathUtils.Abs(x) - 0.33f) / 0.66f))));
								if (this.Speed >= 1f && this.m_componentCreature.ComponentLocomotion.InAirWalkFactor >= 1f && num > 1f && this.m_random.Float(0f, 1f) < 0.05f)
								{
									this.m_jumpOrder = 1f;
								}
							}
							else
							{
								float x2 = this.Speed * MathUtils.Min(1f * MathUtils.Sqrt(num2), 1f);
								this.m_walkOrder = new Vector2?(new Vector2(0f, MathUtils.Lerp(x2, 0f, MathUtils.Saturate(2f * MathUtils.Abs(x)))));
							}
						}
						else
						{
							this.IsStuck = true;
						}
						this.m_componentCreature.ComponentBody.IsSmoothRiseEnabled = (num2 >= 1f || vector.Y >= -0.1f);
						if (num2 < 1f && (vector.Y < -0.5f || vector.Y > 1f))
						{
							if (vector.Y > 0f && this.m_random.Float(0f, 1f) < 0.05f)
							{
								this.m_jumpOrder = 1f;
							}
							if (this.m_aboveBelowTime == null)
							{
								this.m_aboveBelowTime = new double?(this.m_subsystemTime.GameTime);
							}
							else if (this.m_subsystemTime.GameTime - this.m_aboveBelowTime.Value > 2.0 && this.m_componentCreature.ComponentBody.StandingOnValue != null)
							{
								this.IsStuck = true;
							}
						}
						else
						{
							this.m_aboveBelowTime = null;
						}
					}
					if ((!this.IgnoreHeightDifference) ? (num <= this.Range * this.Range) : (num2 <= this.Range * this.Range))
					{
						if (this.RaycastDestination)
						{
							if (this.m_subsystemTerrain.Raycast(position + new Vector3(0f, 0.5f, 0f), v + new Vector3(0f, 0.5f, 0f), false, true, (int value, float distance) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable) == null)
							{
								this.Destination = null;
							}
						}
						else
						{
							this.Destination = null;
						}
					}
				}
				if (this.Destination == null && this.m_componentCreature.ComponentLocomotion.FlySpeed > 0f && this.m_componentCreature.ComponentBody.StandingOnValue == null && this.m_componentCreature.ComponentBody.ImmersionFactor == 0f)
				{
					this.m_turnOrder = Vector2.Zero;
					this.m_walkOrder = null;
					this.m_swimOrder = null;
					this.m_flyOrder = new Vector3?(new Vector3(0f, -0.5f, 0f));
				}
			}
			this.m_componentCreature.ComponentLocomotion.WalkOrder = ComponentPilot.CombineNullables(this.m_componentCreature.ComponentLocomotion.WalkOrder, this.m_walkOrder);
			this.m_componentCreature.ComponentLocomotion.SwimOrder = ComponentPilot.CombineNullables(this.m_componentCreature.ComponentLocomotion.SwimOrder, this.m_swimOrder);
			this.m_componentCreature.ComponentLocomotion.TurnOrder += this.m_turnOrder;
			this.m_componentCreature.ComponentLocomotion.FlyOrder = ComponentPilot.CombineNullables(this.m_componentCreature.ComponentLocomotion.FlyOrder, this.m_flyOrder);
			this.m_componentCreature.ComponentLocomotion.JumpOrder = MathUtils.Max(this.m_jumpOrder, this.m_componentCreature.ComponentLocomotion.JumpOrder);
			this.m_jumpOrder = 0f;
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x000C7E74 File Offset: 0x000C6074
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x000C7ECC File Offset: 0x000C60CC
		public bool IsTerrainSafeToGo(Vector3 position, Vector3 direction)
		{
			Vector3 vector = position + new Vector3(0f, 0.1f, 0f) + ((direction.LengthSquared() < 1.2f) ? new Vector3(direction.X, 0f, direction.Z) : (1.2f * Vector3.Normalize(new Vector3(direction.X, 0f, direction.Z))));
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					if (Vector3.Dot(direction, new Vector3((float)i, 0f, (float)j)) > 0f)
					{
						for (int num = 0; num >= -2; num--)
						{
							int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(Terrain.ToCell(vector.X) + i, Terrain.ToCell(vector.Y) + num, Terrain.ToCell(vector.Z) + j);
							Block block = BlocksManager.Blocks[Terrain.ExtractContents(cellValue)];
							if (block.ShouldAvoid(cellValue))
							{
								return false;
							}
							if (block.IsCollidable)
							{
								break;
							}
						}
					}
				}
			}
			Vector3 vector2 = position + new Vector3(0f, 0.1f, 0f) + ((direction.LengthSquared() < 1f) ? new Vector3(direction.X, 0f, direction.Z) : (1f * Vector3.Normalize(new Vector3(direction.X, 0f, direction.Z))));
			bool flag = true;
			int num2 = this.TakeRisks ? 7 : 5;
			for (int num3 = 0; num3 >= -num2; num3--)
			{
				int cellValue2 = this.m_subsystemTerrain.Terrain.GetCellValue(Terrain.ToCell(vector2.X), Terrain.ToCell(vector2.Y) + num3, Terrain.ToCell(vector2.Z));
				Block block2 = BlocksManager.Blocks[Terrain.ExtractContents(cellValue2)];
				if ((block2.IsCollidable || block2.BlockIndex == 18) && !block2.ShouldAvoid(cellValue2))
				{
					flag = false;
					break;
				}
			}
			return !flag;
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x000C80F8 File Offset: 0x000C62F8
		public ComponentBody FindNearestBodyInFront(Vector3 position, Vector2 direction)
		{
			if (this.m_subsystemTime.GameTime >= this.m_nextBodiesUpdateTime)
			{
				this.m_nextBodiesUpdateTime = this.m_subsystemTime.GameTime + 0.5;
				this.m_nearbyBodies.Clear();
				this.m_subsystemBodies.FindBodiesAroundPoint(this.m_componentCreature.ComponentBody.Position.XZ, 4f, this.m_nearbyBodies);
			}
			ComponentBody result = null;
			float num = float.MaxValue;
			foreach (ComponentBody nearbyBody in this.m_nearbyBodies)
			{
				if (nearbyBody != this.m_componentCreature.ComponentBody && MathUtils.Abs(nearbyBody.Position.Y - this.m_componentCreature.ComponentBody.Position.Y) <= 1.1f && Vector2.Dot(nearbyBody.Position.XZ - position.XZ, direction) > 0f)
				{
					float num2 = Vector2.DistanceSquared(nearbyBody.Position.XZ, position.XZ);
					if (num2 < num)
					{
						num = num2;
						result = nearbyBody;
					}
				}
			}
			return result;
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x000C8248 File Offset: 0x000C6448
		public Vector3 AvoidNearestBody(Vector3 position, Vector3 destination)
		{
			Vector2 v = destination.XZ - position.XZ;
			ComponentBody componentBody = this.FindNearestBodyInFront(position, Vector2.Normalize(v));
			if (componentBody != null && componentBody != this.DoNotAvoidBody)
			{
				float num = 0.72f * (componentBody.BoxSize.X + this.m_componentCreature.ComponentBody.BoxSize.X) + 0.5f;
				Vector2 xZ = componentBody.Position.XZ;
				Vector2 v2 = Segment2.NearestPoint(new Segment2(position.XZ, destination.XZ), xZ) - xZ;
				if (v2.LengthSquared() < num * num)
				{
					float num2 = v.Length();
					Vector2 v3 = Vector2.Normalize(xZ + Vector2.Normalize(v2) * num - position.XZ);
					if (Vector2.Dot(v / num2, v3) > 0.5f)
					{
						return new Vector3(position.X + v3.X * num2, destination.Y, position.Z + v3.Y * num2);
					}
				}
			}
			return destination;
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x000C8368 File Offset: 0x000C6568
		public static Vector2? CombineNullables(Vector2? v1, Vector2? v2)
		{
			if (v1 == null)
			{
				return v2;
			}
			if (v2 == null)
			{
				return v1;
			}
			return new Vector2?(v1.Value + v2.Value);
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x000C8398 File Offset: 0x000C6598
		public static Vector3? CombineNullables(Vector3? v1, Vector3? v2)
		{
			if (v1 == null)
			{
				return v2;
			}
			if (v2 == null)
			{
				return v1;
			}
			return new Vector3?(v1.Value + v2.Value);
		}

		// Token: 0x04000D78 RID: 3448
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000D79 RID: 3449
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x04000D7A RID: 3450
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000D7B RID: 3451
		public ComponentCreature m_componentCreature;

		// Token: 0x04000D7C RID: 3452
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000D7D RID: 3453
		public Vector2? m_walkOrder;

		// Token: 0x04000D7E RID: 3454
		public Vector3? m_flyOrder;

		// Token: 0x04000D7F RID: 3455
		public Vector3? m_swimOrder;

		// Token: 0x04000D80 RID: 3456
		public Vector2 m_turnOrder;

		// Token: 0x04000D81 RID: 3457
		public float m_jumpOrder;

		// Token: 0x04000D82 RID: 3458
		public double m_nextUpdateTime;

		// Token: 0x04000D83 RID: 3459
		public double m_lastStuckCheckTime;

		// Token: 0x04000D84 RID: 3460
		public int m_stuckCount;

		// Token: 0x04000D85 RID: 3461
		public double? m_aboveBelowTime;

		// Token: 0x04000D86 RID: 3462
		public Vector3? m_lastStuckCheckPosition;

		// Token: 0x04000D87 RID: 3463
		public DynamicArray<ComponentBody> m_nearbyBodies = new DynamicArray<ComponentBody>();

		// Token: 0x04000D88 RID: 3464
		public double m_nextBodiesUpdateTime;

		// Token: 0x04000D89 RID: 3465
		public static bool DrawPilotDestination;
	}
}
