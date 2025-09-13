using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200022A RID: 554
	public class ComponentEatPickableBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x000B19F8 File Offset: 0x000AFBF8
		public float Satiation
		{
			get
			{
				return this.m_satiation;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x000B1A00 File Offset: 0x000AFC00
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x000B1A03 File Offset: 0x000AFC03
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x000B1A0B File Offset: 0x000AFC0B
		// (set) Token: 0x0600124A RID: 4682 RVA: 0x000B1A13 File Offset: 0x000AFC13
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

		// Token: 0x0600124B RID: 4683 RVA: 0x000B1A44 File Offset: 0x000AFC44
		public void Update(float dt)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				this.m_componentCreature.ComponentCreatureModel.FeedOrder = this.IsFeed;
				return;
			}
			if (this.m_satiation > 0f)
			{
				this.m_satiation = MathUtils.Max(this.m_satiation - 0.01f * this.m_subsystemTime.GameTimeDelta, 0f);
			}
			this.m_stateMachine.Update();
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x000B1AB0 File Offset: 0x000AFCB0
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemPickables = base.Project.FindSubsystem<SubsystemPickables>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_foodFactors = new float[EnumUtils.GetEnumValues(typeof(FoodType)).Max() + 1];
			foreach (KeyValuePair<string, object> item in valuesDictionary.GetValue<ValuesDictionary>("FoodFactors"))
			{
				FoodType foodType = (FoodType)Enum.Parse(typeof(FoodType), item.Key, false);
				this.m_foodFactors[(int)foodType] = (float)item.Value;
			}
			this.m_subsystemPickables.PickableAdded += delegate(Pickable pickable)
			{
				if (this.TryAddPickable(pickable) && this.m_pickable == null)
				{
					this.m_pickable = pickable;
				}
			};
			this.m_subsystemPickables.PickableRemoved += delegate(Pickable pickable)
			{
				this.m_pickables.Remove(pickable);
				if (this.m_pickable == pickable)
				{
					this.m_pickable = null;
				}
			};
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = 0f;
				this.m_pickable = null;
			}, delegate
			{
				if (this.m_satiation < 1f)
				{
					if (this.m_pickable == null)
					{
						if (this.m_subsystemTime.GameTime > this.m_nextFindPickableTime)
						{
							this.m_nextFindPickableTime = this.m_subsystemTime.GameTime + (double)this.m_random.Float(2f, 4f);
							this.m_pickable = this.FindPickable(this.m_componentCreature.ComponentBody.Position);
						}
					}
					else
					{
						this.m_importanceLevel = this.m_random.Float(5f, 10f);
					}
				}
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Move");
					this.m_blockedCount = 0;
				}
			}, null);
			this.m_stateMachine.AddState("Move", delegate
			{
				if (this.m_pickable != null)
				{
					float speed = (this.m_satiation == 0f) ? this.m_random.Float(0.5f, 0.7f) : 0.5f;
					int maxPathfindingPositions = (this.m_satiation == 0f) ? 1000 : 500;
					float num2 = Vector3.Distance(this.m_componentCreature.ComponentCreatureModel.EyePosition, this.m_componentCreature.ComponentBody.Position);
					this.m_componentPathfinding.SetDestination(new Vector3?(this.m_pickable.Position), speed, 1f + num2, maxPathfindingPositions, true, false, true, null);
					if (this.m_random.Float(0f, 1f) < 0.66f)
					{
						this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(true);
					}
				}
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				else if (this.m_pickable == null)
				{
					this.m_importanceLevel = 0f;
				}
				else if (this.m_componentPathfinding.IsStuck)
				{
					this.m_importanceLevel = 0f;
					this.m_satiation += 0.75f;
				}
				else if (this.m_componentPathfinding.Destination == null)
				{
					this.m_stateMachine.TransitionTo("Eat");
				}
				else if (Vector3.DistanceSquared(this.m_componentPathfinding.Destination.Value, this.m_pickable.Position) > 0.0625f)
				{
					this.m_stateMachine.TransitionTo("PickableMoved");
				}
				if (this.m_random.Float(0f, 1f) < 0.1f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(true);
				}
				if (this.m_pickable != null)
				{
					this.m_componentCreature.ComponentCreatureModel.LookAtOrder = new Vector3?(this.m_pickable.Position);
					return;
				}
				this.m_componentCreature.ComponentCreatureModel.LookRandomOrder = true;
			}, null);
			this.m_stateMachine.AddState("PickableMoved", null, delegate
			{
				if (this.m_pickable != null)
				{
					this.m_componentCreature.ComponentCreatureModel.LookAtOrder = new Vector3?(this.m_pickable.Position);
				}
				if (this.m_subsystemTime.PeriodicGameTimeEvent(0.25, (double)(this.GetHashCode() % 100) * 0.01))
				{
					this.m_stateMachine.TransitionTo("Move");
				}
			}, null);
			this.m_stateMachine.AddState("Eat", delegate
			{
				this.IsFeed = true;
				this.m_eatTime = (double)this.m_random.Float(4f, 5f);
				this.m_blockedTime = 0f;
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				if (this.m_pickable == null)
				{
					this.m_importanceLevel = 0f;
				}
				if (this.m_pickable != null)
				{
					if (Vector3.DistanceSquared(new Vector3(this.m_componentCreature.ComponentCreatureModel.EyePosition.X, this.m_componentCreature.ComponentBody.Position.Y, this.m_componentCreature.ComponentCreatureModel.EyePosition.Z), this.m_pickable.Position) < 0.64000005f)
					{
						this.m_eatTime -= (double)this.m_subsystemTime.GameTimeDelta;
						this.m_blockedTime = 0f;
						if (this.m_eatTime <= 0.0)
						{
							this.m_satiation += 1f;
							this.m_pickable.Count = MathUtils.Max(this.m_pickable.Count - 1, 0);
							if (this.m_pickable.Count == 0)
							{
								this.m_pickable.ToRemove = true;
								this.m_importanceLevel = 0f;
							}
							else if (this.m_random.Float(0f, 1f) < 0.5f)
							{
								this.m_importanceLevel = 0f;
							}
							ModsManager.HookAction("OnEatPickable", delegate(ModLoader modLoader)
							{
								bool Dealed;
								modLoader.OnEatPickable(this, this.m_pickable, out Dealed);
								return Dealed;
							});
						}
					}
					else
					{
						float num = Vector3.Distance(this.m_componentCreature.ComponentCreatureModel.EyePosition, this.m_componentCreature.ComponentBody.Position);
						this.m_componentPathfinding.SetDestination(new Vector3?(this.m_pickable.Position), 0.3f, 0.5f + num, 0, false, true, false, null);
						this.m_blockedTime += this.m_subsystemTime.GameTimeDelta;
					}
					if (this.m_blockedTime > 3f)
					{
						this.m_blockedCount++;
						if (this.m_blockedCount >= 3)
						{
							this.m_importanceLevel = 0f;
							this.m_satiation += 0.75f;
						}
						else
						{
							this.m_stateMachine.TransitionTo("Move");
						}
					}
				}
				this.m_componentCreature.ComponentCreatureModel.FeedOrder = true;
				if (this.m_random.Float(0f, 1f) < 0.1f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(true);
				}
				if (this.m_random.Float(0f, 1f) < 1.5f * this.m_subsystemTime.GameTimeDelta)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayFootstepSound(2f);
				}
			}, delegate
			{
				this.IsFeed = false;
			});
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x000B1C78 File Offset: 0x000AFE78
		public float GetFoodFactor(FoodType foodType)
		{
			return this.m_foodFactors[(int)foodType];
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x000B1C84 File Offset: 0x000AFE84
		public Pickable FindPickable(Vector3 position)
		{
			if (this.m_subsystemTime.GameTime > this.m_nextPickablesUpdateTime)
			{
				this.m_nextPickablesUpdateTime = this.m_subsystemTime.GameTime + (double)this.m_random.Float(2f, 4f);
				this.m_pickables.Clear();
				foreach (Pickable pickable in this.m_subsystemPickables.Pickables)
				{
					this.TryAddPickable(pickable);
				}
				if (this.m_pickable != null && !this.m_pickables.ContainsKey(this.m_pickable))
				{
					this.m_pickable = null;
				}
			}
			foreach (Pickable key in this.m_pickables.Keys)
			{
				float num = Vector3.DistanceSquared(position, key.Position);
				if (this.m_random.Float(0f, 1f) > num / 256f)
				{
					return key;
				}
			}
			return null;
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x000B1DC4 File Offset: 0x000AFFC4
		public bool TryAddPickable(Pickable pickable)
		{
			Block block = BlocksManager.Blocks[Terrain.ExtractContents(pickable.Value)];
			if (this.m_foodFactors[(int)block.FoodType] > 0f && Vector3.DistanceSquared(pickable.Position, this.m_componentCreature.ComponentBody.Position) < 256f)
			{
				this.m_pickables.Add(pickable, true);
				return true;
			}
			return false;
		}

		// Token: 0x04000B4A RID: 2890
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000B4B RID: 2891
		public SubsystemPickables m_subsystemPickables;

		// Token: 0x04000B4C RID: 2892
		public ComponentCreature m_componentCreature;

		// Token: 0x04000B4D RID: 2893
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000B4E RID: 2894
		public Dictionary<Pickable, bool> m_pickables = new Dictionary<Pickable, bool>();

		// Token: 0x04000B4F RID: 2895
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000B50 RID: 2896
		public float[] m_foodFactors;

		// Token: 0x04000B51 RID: 2897
		public float m_importanceLevel;

		// Token: 0x04000B52 RID: 2898
		public double m_nextFindPickableTime;

		// Token: 0x04000B53 RID: 2899
		public double m_nextPickablesUpdateTime;

		// Token: 0x04000B54 RID: 2900
		public Pickable m_pickable;

		// Token: 0x04000B55 RID: 2901
		public double m_eatTime;

		// Token: 0x04000B56 RID: 2902
		public float m_satiation;

		// Token: 0x04000B57 RID: 2903
		public float m_blockedTime;

		// Token: 0x04000B58 RID: 2904
		public int m_blockedCount;

		// Token: 0x04000B59 RID: 2905
		public const float m_range = 16f;

		// Token: 0x04000B5A RID: 2906
		private bool m_isFeed;
	}
}
