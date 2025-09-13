using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200024E RID: 590
	public class ComponentPathfinding : Component, IUpdateable
	{
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060014A1 RID: 5281 RVA: 0x000C6A62 File Offset: 0x000C4C62
		// (set) Token: 0x060014A2 RID: 5282 RVA: 0x000C6A6A File Offset: 0x000C4C6A
		public Vector3? Destination { get; set; }

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060014A3 RID: 5283 RVA: 0x000C6A73 File Offset: 0x000C4C73
		// (set) Token: 0x060014A4 RID: 5284 RVA: 0x000C6A7B File Offset: 0x000C4C7B
		public float Range { get; set; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060014A5 RID: 5285 RVA: 0x000C6A84 File Offset: 0x000C4C84
		// (set) Token: 0x060014A6 RID: 5286 RVA: 0x000C6A8C File Offset: 0x000C4C8C
		public float Speed { get; set; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060014A7 RID: 5287 RVA: 0x000C6A95 File Offset: 0x000C4C95
		// (set) Token: 0x060014A8 RID: 5288 RVA: 0x000C6A9D File Offset: 0x000C4C9D
		public int MaxPathfindingPositions { get; set; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060014A9 RID: 5289 RVA: 0x000C6AA6 File Offset: 0x000C4CA6
		// (set) Token: 0x060014AA RID: 5290 RVA: 0x000C6AAE File Offset: 0x000C4CAE
		public bool UseRandomMovements { get; set; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x000C6AB7 File Offset: 0x000C4CB7
		// (set) Token: 0x060014AC RID: 5292 RVA: 0x000C6ABF File Offset: 0x000C4CBF
		public bool IgnoreHeightDifference { get; set; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x000C6AC8 File Offset: 0x000C4CC8
		// (set) Token: 0x060014AE RID: 5294 RVA: 0x000C6AD0 File Offset: 0x000C4CD0
		public bool RaycastDestination { get; set; }

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x000C6AD9 File Offset: 0x000C4CD9
		// (set) Token: 0x060014B0 RID: 5296 RVA: 0x000C6AE1 File Offset: 0x000C4CE1
		public ComponentBody DoNotAvoidBody { get; set; }

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x000C6AEA File Offset: 0x000C4CEA
		// (set) Token: 0x060014B2 RID: 5298 RVA: 0x000C6AF2 File Offset: 0x000C4CF2
		public bool IsStuck { get; set; }

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060014B3 RID: 5299 RVA: 0x000C6AFB File Offset: 0x000C4CFB
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x000C6B00 File Offset: 0x000C4D00
		public void SetDestination(Vector3? destination, float speed, float range, int maxPathfindingPositions, bool useRandomMovements, bool ignoreHeightDifference, bool raycastDestination, ComponentBody doNotAvoidBody)
		{
			this.Destination = destination;
			this.Speed = speed;
			this.Range = range;
			this.MaxPathfindingPositions = maxPathfindingPositions;
			this.UseRandomMovements = useRandomMovements;
			this.IgnoreHeightDifference = ignoreHeightDifference;
			this.RaycastDestination = raycastDestination;
			this.DoNotAvoidBody = doNotAvoidBody;
			this.m_destinationChanged = true;
			this.m_nextUpdateTime = 0.0;
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x000C6B60 File Offset: 0x000C4D60
		public void Stop()
		{
			this.SetDestination(null, 0f, 0f, 0, false, false, false, null);
			this.m_componentPilot.Stop();
			this.IsStuck = false;
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x000C6BA0 File Offset: 0x000C4DA0
		public void Update(float dt)
		{
			if (this.m_subsystemTime.GameTime >= this.m_nextUpdateTime)
			{
				float num = this.m_random.Float(0.08f, 0.12f);
				this.m_nextUpdateTime = this.m_subsystemTime.GameTime + (double)num;
				this.m_pathfindingCongestion = MathUtils.Max(this.m_pathfindingCongestion - 20f * num, 0f);
				this.m_stateMachine.Update();
			}
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x000C6C14 File Offset: 0x000C4E14
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemPathfinding = base.Project.FindSubsystem<SubsystemPathfinding>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPilot = base.Entity.FindComponent<ComponentPilot>(true);
			this.m_stateMachine.AddState("Stopped", delegate
			{
				this.Stop();
				this.m_randomMoveCount = 0;
			}, delegate
			{
				if (this.Destination != null)
				{
					this.m_stateMachine.TransitionTo("MovingDirect");
				}
			}, null);
			this.m_stateMachine.AddState("MovingDirect", delegate
			{
				this.IsStuck = false;
				this.m_destinationChanged = true;
			}, delegate
			{
				if (this.Destination == null)
				{
					this.m_stateMachine.TransitionTo("Stopped");
					return;
				}
				if (this.m_destinationChanged)
				{
					this.m_componentPilot.SetDestination(this.Destination, this.Speed, this.Range, this.IgnoreHeightDifference, this.RaycastDestination, this.Speed >= 1f, this.DoNotAvoidBody);
					this.m_destinationChanged = false;
					return;
				}
				if (this.m_componentPilot.Destination == null)
				{
					this.m_stateMachine.TransitionTo("Stopped");
					return;
				}
				if (this.m_componentPilot.IsStuck)
				{
					if (this.MaxPathfindingPositions > 0 && this.m_componentCreature.ComponentLocomotion.WalkSpeed > 0f)
					{
						this.m_stateMachine.TransitionTo("SearchingForPath");
						return;
					}
					if (this.UseRandomMovements)
					{
						this.m_stateMachine.TransitionTo("MovingRandomly");
						return;
					}
					this.m_stateMachine.TransitionTo("Stuck");
				}
			}, null);
			this.m_stateMachine.AddState("SearchingForPath", delegate
			{
				this.m_pathfindingResult.IsCompleted = false;
				this.m_pathfindingResult.IsInProgress = false;
			}, delegate
			{
				if (this.Destination == null)
				{
					this.m_stateMachine.TransitionTo("Stopped");
				}
				else
				{
					if (!this.m_pathfindingResult.IsInProgress)
					{
						if (this.m_lastPathfindingTime != null)
						{
							double? num = this.m_subsystemTime.GameTime - this.m_lastPathfindingTime;
							double num2 = 8.0;
							if (!(num.GetValueOrDefault() > num2 & num != null))
							{
								goto IL_196;
							}
						}
						if (this.m_pathfindingCongestion < 500f)
						{
							this.m_lastPathfindingDestination = new Vector3?(this.Destination.Value);
							this.m_lastPathfindingTime = new double?(this.m_subsystemTime.GameTime);
							Vector3 start = this.m_componentCreature.ComponentBody.Position + new Vector3(0f, 0.01f, 0f);
							Vector3 end = this.Destination.Value + new Vector3(0f, 0.01f, 0f);
							ComponentMiner componentMiner = base.Entity.FindComponent<ComponentMiner>();
							bool ignoreDoors = componentMiner != null && componentMiner.AutoInteractRate > 0f && this.m_random.Bool(0.5f);
							this.m_subsystemPathfinding.QueuePathSearch(start, end, 1f, this.m_componentCreature.ComponentBody.BoxSize, ignoreDoors, this.MaxPathfindingPositions, this.m_pathfindingResult);
							goto IL_1AE;
						}
					}
					IL_196:
					if (this.UseRandomMovements)
					{
						this.m_stateMachine.TransitionTo("MovingRandomly");
					}
				}
				IL_1AE:
				if (this.m_pathfindingResult.IsCompleted)
				{
					this.m_pathfindingCongestion = MathUtils.Min(this.m_pathfindingCongestion + (float)this.m_pathfindingResult.PositionsChecked, 1000f);
					if (this.m_pathfindingResult.Path.Count > 0)
					{
						this.m_stateMachine.TransitionTo("MovingWithPath");
						return;
					}
					if (this.UseRandomMovements)
					{
						this.m_stateMachine.TransitionTo("MovingRandomly");
						return;
					}
					this.m_stateMachine.TransitionTo("Stuck");
				}
			}, null);
			this.m_stateMachine.AddState("MovingWithPath", delegate
			{
				this.m_componentPilot.Stop();
				this.m_randomMoveCount = 0;
			}, delegate
			{
				if (this.Destination == null)
				{
					this.m_stateMachine.TransitionTo("Stopped");
					return;
				}
				if (this.m_componentPilot.Destination == null)
				{
					if (this.m_pathfindingResult.Path.Count > 0)
					{
						Vector3 value = this.m_pathfindingResult.Path.Array[this.m_pathfindingResult.Path.Count - 1];
						this.m_componentPilot.SetDestination(new Vector3?(value), MathUtils.Min(this.Speed, 0.75f), 0.75f, false, false, this.Speed >= 1f, this.DoNotAvoidBody);
						this.m_pathfindingResult.Path.RemoveAt(this.m_pathfindingResult.Path.Count - 1);
						return;
					}
					this.m_stateMachine.TransitionTo("MovingDirect");
					return;
				}
				else
				{
					if (!this.m_componentPilot.IsStuck)
					{
						float num = Vector3.DistanceSquared(this.m_componentCreature.ComponentBody.Position, this.Destination.Value);
						if (Vector3.DistanceSquared(this.m_lastPathfindingDestination.Value, this.Destination.Value) > num)
						{
							this.m_stateMachine.TransitionTo("MovingDirect");
						}
						return;
					}
					if (this.UseRandomMovements)
					{
						this.m_stateMachine.TransitionTo("MovingRandomly");
						return;
					}
					this.m_stateMachine.TransitionTo("Stuck");
					return;
				}
			}, null);
			this.m_stateMachine.AddState("MovingRandomly", delegate
			{
				this.m_componentPilot.SetDestination(new Vector3?(this.m_componentCreature.ComponentBody.Position + new Vector3(5f * this.m_random.Float(-1f, 1f), 0f, 5f * this.m_random.Float(-1f, 1f))), 1f, 1f, true, false, false, this.DoNotAvoidBody);
				this.m_randomMoveCount++;
			}, delegate
			{
				if (this.Destination == null)
				{
					this.m_stateMachine.TransitionTo("Stopped");
					return;
				}
				if (this.m_randomMoveCount > 3)
				{
					this.m_stateMachine.TransitionTo("Stuck");
					return;
				}
				if (this.m_componentPilot.IsStuck || this.m_componentPilot.Destination == null)
				{
					this.m_stateMachine.TransitionTo("MovingDirect");
				}
			}, null);
			this.m_stateMachine.AddState("Stuck", delegate
			{
				this.IsStuck = true;
			}, delegate
			{
				if (this.Destination == null)
				{
					this.m_stateMachine.TransitionTo("Stopped");
					return;
				}
				if (this.m_destinationChanged)
				{
					this.m_destinationChanged = false;
					this.m_stateMachine.TransitionTo("MovingDirect");
				}
			}, null);
			this.m_stateMachine.TransitionTo("Stopped");
		}

		// Token: 0x04000D5D RID: 3421
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000D5E RID: 3422
		public SubsystemPathfinding m_subsystemPathfinding;

		// Token: 0x04000D5F RID: 3423
		public ComponentCreature m_componentCreature;

		// Token: 0x04000D60 RID: 3424
		public ComponentPilot m_componentPilot;

		// Token: 0x04000D61 RID: 3425
		public StateMachine m_stateMachine = new StateMachine();

		// Token: 0x04000D62 RID: 3426
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000D63 RID: 3427
		public Vector3? m_lastPathfindingDestination;

		// Token: 0x04000D64 RID: 3428
		public double? m_lastPathfindingTime;

		// Token: 0x04000D65 RID: 3429
		public float m_pathfindingCongestion;

		// Token: 0x04000D66 RID: 3430
		public PathfindingResult m_pathfindingResult = new PathfindingResult();

		// Token: 0x04000D67 RID: 3431
		public double m_nextUpdateTime;

		// Token: 0x04000D68 RID: 3432
		public int m_randomMoveCount;

		// Token: 0x04000D69 RID: 3433
		public bool m_destinationChanged;

		// Token: 0x04000D6A RID: 3434
		public const float m_minPathfindingPeriod = 6f;

		// Token: 0x04000D6B RID: 3435
		public const float m_pathfindingCongestionCapacity = 500f;

		// Token: 0x04000D6C RID: 3436
		public const float m_pathfindingCongestionCapacityLimit = 1000f;

		// Token: 0x04000D6D RID: 3437
		public const float m_pathfindingCongestionDecayRate = 20f;

		// Token: 0x04000D6E RID: 3438
		public static bool DrawPathfinding;
	}
}
