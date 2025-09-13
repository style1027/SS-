using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000252 RID: 594
	public class ComponentRandomPeckBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06001520 RID: 5408 RVA: 0x000CA268 File Offset: 0x000C8468
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x000CA26B File Offset: 0x000C846B
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06001522 RID: 5410 RVA: 0x000CA273 File Offset: 0x000C8473
		// (set) Token: 0x06001523 RID: 5411 RVA: 0x000CA27B File Offset: 0x000C847B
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

		// Token: 0x06001524 RID: 5412 RVA: 0x000CA2AC File Offset: 0x000C84AC
		public void Update(float dt)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				this.m_componentCreature.ComponentCreatureModel.FeedOrder = this.IsFeed;
				return;
			}
			if (string.IsNullOrEmpty(this.m_stateMachine.CurrentState))
			{
				this.m_stateMachine.TransitionTo("Move");
			}
			if (this.m_random.Float(0f, 1f) < 0.033f * dt)
			{
				this.m_importanceLevel = this.m_random.Float(1f, 2.5f);
			}
			this.m_dt = dt;
			if (this.IsActive)
			{
				this.m_stateMachine.Update();
				return;
			}
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x000CA360 File Offset: 0x000C8560
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentBirdModel = base.Entity.FindComponent<ComponentBirdModel>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_stateMachine.AddState("Inactive", null, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Move");
				}
			}, null);
			this.m_stateMachine.AddState("Stuck", delegate
			{
				this.m_stateMachine.TransitionTo("Move");
			}, null, null);
			this.m_stateMachine.AddState("Move", delegate
			{
				Vector3 position = this.m_componentCreature.ComponentBody.Position;
				float num = (this.m_random.Float(0f, 1f) < 0.2f) ? 8f : 3f;
				Vector3 value = position + new Vector3(num * this.m_random.Float(-1f, 1f), 0f, num * this.m_random.Float(-1f, 1f));
				value.Y = (float)(this.m_subsystemTerrain.Terrain.GetTopHeight(Terrain.ToCell(value.X), Terrain.ToCell(value.Z)) + 1);
				this.m_componentPathfinding.SetDestination(new Vector3?(value), this.m_random.Float(0.5f, 0.7f), 1f, 0, false, true, false, null);
			}, delegate
			{
				if (this.m_componentPathfinding.Destination != null)
				{
					if (this.m_componentPathfinding.IsStuck)
					{
						this.m_stateMachine.TransitionTo("Stuck");
					}
					return;
				}
				if (this.m_random.Float(0f, 1f) < 0.33f)
				{
					this.m_stateMachine.TransitionTo("Wait");
					return;
				}
				this.m_stateMachine.TransitionTo("Peck");
			}, null);
			this.m_stateMachine.AddState("Wait", delegate
			{
				this.m_waitTime = this.m_random.Float(0.75f, 1f);
			}, delegate
			{
				this.m_waitTime -= this.m_dt;
				if (this.m_waitTime <= 0f)
				{
					if (this.m_random.Float(0f, 1f) < 0.25f)
					{
						this.m_stateMachine.TransitionTo("Move");
						if (this.m_random.Float(0f, 1f) < 0.33f)
						{
							this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(false);
							return;
						}
					}
					else
					{
						this.m_stateMachine.TransitionTo("Peck");
					}
				}
			}, null);
			this.m_stateMachine.AddState("Peck", delegate
			{
				this.m_peckTime = this.m_random.Float(2f, 6f);
			}, delegate
			{
				this.m_peckTime -= this.m_dt;
				if (this.m_componentCreature.ComponentBody.StandingOnValue != null)
				{
					this.m_componentBirdModel.FeedOrder = true;
					this.IsFeed = true;
				}
				else
				{
					this.IsFeed = false;
				}
				if (this.m_peckTime <= 0f)
				{
					if (this.m_random.Float(0f, 1f) < 0.25f)
					{
						this.m_stateMachine.TransitionTo("Move");
						return;
					}
					this.m_stateMachine.TransitionTo("Wait");
				}
			}, delegate
			{
				this.IsFeed = false;
			});
		}

		// Token: 0x04000DC4 RID: 3524
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000DC5 RID: 3525
		public ComponentCreature m_componentCreature;

		// Token: 0x04000DC6 RID: 3526
		public ComponentBirdModel m_componentBirdModel;

		// Token: 0x04000DC7 RID: 3527
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000DC8 RID: 3528
		public float m_importanceLevel = 1f;

		// Token: 0x04000DC9 RID: 3529
		public float m_dt;

		// Token: 0x04000DCA RID: 3530
		public float m_peckTime;

		// Token: 0x04000DCB RID: 3531
		public float m_waitTime;

		// Token: 0x04000DCC RID: 3532
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000DCD RID: 3533
		private bool m_isFeed;
	}
}
