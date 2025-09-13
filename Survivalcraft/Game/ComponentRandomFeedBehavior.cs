using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000251 RID: 593
	public class ComponentRandomFeedBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x000C9B76 File Offset: 0x000C7D76
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600150F RID: 5391 RVA: 0x000C9B79 File Offset: 0x000C7D79
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06001510 RID: 5392 RVA: 0x000C9B81 File Offset: 0x000C7D81
		// (set) Token: 0x06001511 RID: 5393 RVA: 0x000C9B89 File Offset: 0x000C7D89
		public bool IsFeed
		{
			get
			{
				return this.m_isFeed;
			}
			set
			{
				if (this.m_isFeed != value)
				{
					this.m_isFeed = value;
					if (CommonLib.WorkType == WorkType.Server)
					{
						CommonLib.Net.QueuePackage(new ComponentBehaviorPackage(this, this.m_isFeed));
					}
				}
			}
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x000C9BB9 File Offset: 0x000C7DB9
		public void Feed(Vector3 feedPosition)
		{
			this.m_importanceLevel = 5f;
			this.m_feedPosition = new Vector3?(feedPosition);
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x000C9BD2 File Offset: 0x000C7DD2
		public void Update(float dt)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				this.m_componentCreature.ComponentCreatureModel.FeedOrder = this.IsFeed;
				return;
			}
			this.m_stateMachine.Update();
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x000C9C00 File Offset: 0x000C7E00
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_autoFeed = valuesDictionary.GetValue<bool>("AutoFeed");
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = this.m_random.Float(0f, 1f);
			}, delegate
			{
				if (this.m_random.Float(0f, 1f) < 0.05f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_importanceLevel = this.m_random.Float(1f, 3f);
				}
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Move");
				}
			}, null);
			this.m_stateMachine.AddState("Move", delegate
			{
				Vector3 value;
				if (this.m_feedPosition != null)
				{
					value = this.m_feedPosition.Value;
				}
				else
				{
					Vector3 position = this.m_componentCreature.ComponentBody.Position;
					Vector3 forward = this.m_componentCreature.ComponentBody.Matrix.Forward;
					float num4 = (this.m_random.Float(0f, 1f) < 0.2f) ? 5f : 1.5f;
					value = position + num4 * forward + 0.5f * num4 * new Vector3(this.m_random.Float(-1f, 1f), 0f, this.m_random.Float(-1f, 1f));
				}
				value.Y = (float)(this.m_subsystemTerrain.Terrain.GetTopHeight(Terrain.ToCell(value.X), Terrain.ToCell(value.Z)) + 1);
				this.m_componentPathfinding.SetDestination(new Vector3?(value), this.m_random.Float(0.25f, 0.35f), 1f, 0, false, true, false, null);
			}, delegate
			{
				if (this.m_componentPathfinding.Destination != null)
				{
					if (!this.IsActive || this.m_componentPathfinding.IsStuck)
					{
						this.m_stateMachine.TransitionTo("Inactive");
					}
					return;
				}
				float num3 = this.m_random.Float(0f, 1f);
				if (num3 < 0.33f)
				{
					this.m_stateMachine.TransitionTo("Inactive");
					return;
				}
				if (num3 < 0.66f)
				{
					this.m_stateMachine.TransitionTo("LookAround");
					return;
				}
				this.m_stateMachine.TransitionTo("Feed");
			}, delegate
			{
				this.m_feedPosition = null;
			});
			this.m_stateMachine.AddState("LookAround", delegate
			{
				this.m_waitTime = this.m_random.Float(1f, 2f);
			}, delegate
			{
				this.m_componentCreature.ComponentCreatureModel.LookRandomOrder = true;
				this.m_waitTime -= this.m_subsystemTime.GameTimeDelta;
				if (this.m_waitTime <= 0f)
				{
					float num2 = this.m_random.Float(0f, 1f);
					if (num2 < 0.25f)
					{
						this.m_stateMachine.TransitionTo("Inactive");
					}
					if (num2 < 0.5f)
					{
						this.m_stateMachine.TransitionTo(null);
						this.m_stateMachine.TransitionTo("LookAround");
					}
					else if (num2 < 0.75f)
					{
						this.m_stateMachine.TransitionTo("Move");
						if (this.m_random.Float(0f, 1f) < 0.1f * this.m_subsystemTime.GameTimeDelta)
						{
							this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(false);
						}
					}
					else
					{
						this.m_stateMachine.TransitionTo("Feed");
					}
				}
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
			}, null);
			this.m_stateMachine.AddState("Feed", delegate
			{
				this.m_feedTime = this.m_random.Float(4f, 6f);
			}, delegate
			{
				this.m_feedTime -= this.m_subsystemTime.GameTimeDelta;
				if (this.m_componentCreature.ComponentBody.StandingOnValue != null)
				{
					this.m_componentCreature.ComponentCreatureModel.FeedOrder = true;
					this.IsFeed = true;
					if (this.m_random.Float(0f, 1f) < 0.1f * this.m_subsystemTime.GameTimeDelta)
					{
						this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(false);
					}
					if (this.m_random.Float(0f, 1f) < 1.5f * this.m_subsystemTime.GameTimeDelta)
					{
						this.m_componentCreature.ComponentCreatureSounds.PlayFootstepSound(2f);
					}
				}
				if (this.m_feedTime <= 0f)
				{
					if (this.m_autoFeed)
					{
						float num = this.m_random.Float(0f, 1f);
						if (num < 0.33f)
						{
							this.m_stateMachine.TransitionTo("Inactive");
						}
						if (num < 0.66f)
						{
							this.m_stateMachine.TransitionTo("Move");
						}
						else
						{
							this.m_stateMachine.TransitionTo("LookAround");
						}
					}
					else
					{
						this.m_importanceLevel = 0f;
					}
				}
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
			}, delegate
			{
				this.IsFeed = false;
			});
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x04000DB9 RID: 3513
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000DBA RID: 3514
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000DBB RID: 3515
		public ComponentCreature m_componentCreature;

		// Token: 0x04000DBC RID: 3516
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000DBD RID: 3517
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000DBE RID: 3518
		public float m_importanceLevel;

		// Token: 0x04000DBF RID: 3519
		public float m_feedTime;

		// Token: 0x04000DC0 RID: 3520
		public float m_waitTime;

		// Token: 0x04000DC1 RID: 3521
		public Vector3? m_feedPosition;

		// Token: 0x04000DC2 RID: 3522
		public bool m_autoFeed;

		// Token: 0x04000DC3 RID: 3523
		private bool m_isFeed;
	}
}
