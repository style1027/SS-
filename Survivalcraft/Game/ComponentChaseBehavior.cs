using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200021D RID: 541
	public class ComponentChaseBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x000ABBCE File Offset: 0x000A9DCE
		public ComponentCreature Target
		{
			get
			{
				return this.m_target;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06001159 RID: 4441 RVA: 0x000ABBD6 File Offset: 0x000A9DD6
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x000ABBD9 File Offset: 0x000A9DD9
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600115B RID: 4443 RVA: 0x000ABBE1 File Offset: 0x000A9DE1
		// (set) Token: 0x0600115C RID: 4444 RVA: 0x000ABBE9 File Offset: 0x000A9DE9
		public bool IsAttack
		{
			get
			{
				return this.m_isAttack;
			}
			set
			{
				if (this.m_isAttack != value)
				{
					this.m_isAttack = value;
					if (CommonLib.WorkType != WorkType.Client)
					{
						CommonLib.Net.QueuePackage(new ComponentBehaviorPackage(this, value));
					}
				}
			}
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x000ABC14 File Offset: 0x000A9E14
		public void Attack(ComponentCreature componentCreature, float maxRange, float maxChaseTime, bool isPersistent)
		{
			this.m_target = componentCreature;
			this.m_nextUpdateTime = 0.0;
			this.m_range = maxRange;
			this.m_chaseTime = maxChaseTime;
			this.m_isPersistent = isPersistent;
			this.m_importanceLevel = 200f;
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x000ABC50 File Offset: 0x000A9E50
		public void Update(float dt)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				this.m_componentCreatureModel.AttackOrder = this.IsAttack;
				return;
			}
			this.m_autoChaseSuppressionTime -= dt;
			if (this.IsActive && this.m_target != null)
			{
				this.m_chaseTime -= dt;
				this.m_componentCreature.ComponentCreatureModel.LookAtOrder = new Vector3?(this.m_target.ComponentCreatureModel.EyePosition);
				if (this.IsTargetInAttackRange(this.m_target.ComponentBody))
				{
					this.m_componentCreatureModel.AttackOrder = true;
					this.IsAttack = true;
				}
				else
				{
					this.IsAttack = false;
				}
				if (this.m_componentCreatureModel.IsAttackHitMoment)
				{
					Vector3 hitPoint;
					ComponentBody hitBody = this.GetHitBody(this.m_target.ComponentBody, out hitPoint);
					if (hitBody != null)
					{
						float x = this.m_isPersistent ? this.m_random.Float(8f, 10f) : 2f;
						this.m_chaseTime = MathUtils.Max(this.m_chaseTime, x);
						this.m_componentMiner.Hit(hitBody, hitPoint, this.m_componentCreature.ComponentBody.Matrix.Forward);
						this.m_componentCreature.ComponentCreatureSounds.PlayAttackSound();
					}
				}
			}
			if (this.m_subsystemTime.GameTime >= this.m_nextUpdateTime)
			{
				this.m_dt = this.m_random.Float(0.25f, 0.35f) + MathUtils.Min((float)(this.m_subsystemTime.GameTime - this.m_nextUpdateTime), 0.1f);
				this.m_nextUpdateTime = this.m_subsystemTime.GameTime + (double)this.m_dt;
				this.m_stateMachine.Update();
			}
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x000ABE00 File Offset: 0x000AA000
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemPlayers = base.Project.FindSubsystem<SubsystemPlayers>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemNoise = base.Project.FindSubsystem<SubsystemNoise>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_componentMiner = base.Entity.FindComponent<ComponentMiner>(true);
			this.m_componentFeedBehavior = base.Entity.FindComponent<ComponentRandomFeedBehavior>();
			this.m_componentCreatureModel = base.Entity.FindComponent<ComponentCreatureModel>(true);
			this.m_dayChaseRange = valuesDictionary.GetValue<float>("DayChaseRange");
			this.m_nightChaseRange = valuesDictionary.GetValue<float>("NightChaseRange");
			this.m_dayChaseTime = valuesDictionary.GetValue<float>("DayChaseTime");
			this.m_nightChaseTime = valuesDictionary.GetValue<float>("NightChaseTime");
			this.m_autoChaseMask = valuesDictionary.GetValue<CreatureCategory>("AutoChaseMask");
			this.m_chaseNonPlayerProbability = valuesDictionary.GetValue<float>("ChaseNonPlayerProbability");
			this.m_chaseWhenAttackedProbability = valuesDictionary.GetValue<float>("ChaseWhenAttackedProbability");
			this.m_chaseOnTouchProbability = valuesDictionary.GetValue<float>("ChaseOnTouchProbability");
			this.m_componentCreature.ComponentHealth.Attacked += delegate(ComponentCreature attacker)
			{
				if (this.m_random.Float(0f, 1f) < this.m_chaseWhenAttackedProbability)
				{
					if (this.m_chaseWhenAttackedProbability >= 1f)
					{
						this.Attack(attacker, 30f, 60f, true);
						return;
					}
					this.Attack(attacker, 7f, 7f, false);
				}
			};
			ComponentBody componentBody = this.m_componentCreature.ComponentBody;
			componentBody.CollidedWithBody = (Action<ComponentBody>)Delegate.Combine(componentBody.CollidedWithBody, new Action<ComponentBody>(delegate(ComponentBody body)
			{
				if (this.m_target == null && this.m_autoChaseSuppressionTime <= 0f && this.m_random.Float(0f, 1f) < this.m_chaseOnTouchProbability)
				{
					ComponentCreature componentCreature2 = body.Entity.FindComponent<ComponentCreature>();
					if (componentCreature2 != null)
					{
						bool flag2 = this.m_subsystemPlayers.IsPlayer(body.Entity);
						bool flag3 = (componentCreature2.Category & this.m_autoChaseMask) > (CreatureCategory)0;
						if ((flag2 && this.m_subsystemGameInfo.WorldSettings.GameMode > GameMode.Harmless) || (!flag2 && flag3))
						{
							this.Attack(componentCreature2, 7f, 7f, false);
						}
					}
				}
				if (this.m_target != null && body == this.m_target.ComponentBody && body.StandingOnBody == this.m_componentCreature.ComponentBody)
				{
					this.m_componentCreature.ComponentLocomotion.JumpOrder = 1f;
				}
			}));
			this.m_stateMachine.AddState("LookingForTarget", delegate
			{
				this.m_importanceLevel = 0f;
				this.m_target = null;
			}, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Chasing");
					return;
				}
				if (this.m_autoChaseSuppressionTime <= 0f && (this.m_target == null || this.ScoreTarget(this.m_target) <= 0f) && this.m_componentCreature.ComponentHealth.Health > 0.4f)
				{
					this.m_range = ((this.m_subsystemSky.SkyLightIntensity < 0.2f) ? this.m_nightChaseRange : this.m_dayChaseRange);
					ComponentCreature componentCreature = this.FindTarget();
					if (componentCreature != null)
					{
						this.m_targetInRangeTime += this.m_dt;
					}
					else
					{
						this.m_targetInRangeTime = 0f;
					}
					if (this.m_targetInRangeTime > 3f)
					{
						bool flag = this.m_subsystemSky.SkyLightIntensity >= 0.1f;
						float maxRange = flag ? (this.m_dayChaseRange + 6f) : (this.m_nightChaseRange + 6f);
						float maxChaseTime = flag ? (this.m_dayChaseTime * this.m_random.Float(0.75f, 1f)) : (this.m_nightChaseTime * this.m_random.Float(0.75f, 1f));
						this.Attack(componentCreature, maxRange, maxChaseTime, !flag);
					}
				}
			}, null);
			this.m_stateMachine.AddState("RandomMoving", delegate
			{
				this.m_componentPathfinding.SetDestination(new Vector3?(this.m_componentCreature.ComponentBody.Position + new Vector3(6f * this.m_random.Float(-1f, 1f), 0f, 6f * this.m_random.Float(-1f, 1f))), 1f, 1f, 0, false, true, false, null);
			}, delegate
			{
				if (this.m_componentPathfinding.IsStuck || this.m_componentPathfinding.Destination == null)
				{
					this.m_stateMachine.TransitionTo("Chasing");
				}
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("LookingForTarget");
				}
			}, delegate
			{
				this.m_componentPathfinding.Stop();
			});
			this.m_stateMachine.AddState("Chasing", delegate
			{
				this.m_subsystemNoise.MakeNoise(this.m_componentCreature.ComponentBody, 0.25f, 6f);
				this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(false);
				this.m_nextUpdateTime = 0.0;
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("LookingForTarget");
					return;
				}
				if (this.m_chaseTime <= 0f)
				{
					this.m_autoChaseSuppressionTime = this.m_random.Float(10f, 60f);
					this.m_importanceLevel = 0f;
					return;
				}
				if (this.m_target == null)
				{
					this.m_importanceLevel = 0f;
					return;
				}
				if (this.m_target.ComponentHealth.Health <= 0f)
				{
					if (this.m_componentFeedBehavior != null)
					{
						this.m_subsystemTime.QueueGameTimeDelayedExecution(this.m_subsystemTime.GameTime + (double)this.m_random.Float(1f, 3f), delegate
						{
							if (this.m_target != null)
							{
								this.m_componentFeedBehavior.Feed(this.m_target.ComponentBody.Position);
							}
						});
					}
					this.m_importanceLevel = 0f;
					return;
				}
				if (!this.m_isPersistent && this.m_componentPathfinding.IsStuck)
				{
					this.m_importanceLevel = 0f;
					return;
				}
				if (this.m_isPersistent && this.m_componentPathfinding.IsStuck)
				{
					this.m_stateMachine.TransitionTo("RandomMoving");
					return;
				}
				if (this.ScoreTarget(this.m_target) <= 0f)
				{
					this.m_targetUnsuitableTime += this.m_dt;
				}
				else
				{
					this.m_targetUnsuitableTime = 0f;
				}
				if (this.m_targetUnsuitableTime > 3f)
				{
					this.m_importanceLevel = 0f;
					return;
				}
				int maxPathfindingPositions = 0;
				if (this.m_isPersistent)
				{
					maxPathfindingPositions = ((this.m_subsystemTime.FixedTimeStep != null) ? 1500 : 500);
				}
				BoundingBox boundingBox = this.m_componentCreature.ComponentBody.BoundingBox;
				BoundingBox boundingBox2 = this.m_target.ComponentBody.BoundingBox;
				Vector3 v = 0.5f * (boundingBox.Min + boundingBox.Max);
				Vector3 vector = 0.5f * (boundingBox2.Min + boundingBox2.Max);
				float num = Vector3.Distance(v, vector);
				float num2 = (num < 4f) ? 0.2f : 0f;
				this.m_componentPathfinding.SetDestination(new Vector3?(vector + num2 * num * this.m_target.ComponentBody.Velocity), 1f, 1.5f, maxPathfindingPositions, true, false, true, this.m_target.ComponentBody);
				if (this.m_random.Float(0f, 1f) < 0.33f * this.m_dt)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayAttackSound();
				}
			}, null);
			this.m_stateMachine.TransitionTo("LookingForTarget");
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x000AC038 File Offset: 0x000AA238
		public ComponentCreature FindTarget()
		{
			Vector3 position = this.m_componentCreature.ComponentBody.Position;
			ComponentCreature result = null;
			float num = 0f;
			this.m_componentBodies.Clear();
			this.m_subsystemBodies.FindBodiesAroundPoint(new Vector2(position.X, position.Z), this.m_range, this.m_componentBodies);
			for (int i = 0; i < this.m_componentBodies.Count; i++)
			{
				ComponentCreature componentCreature = this.m_componentBodies.Array[i].Entity.FindComponent<ComponentCreature>();
				if (componentCreature != null)
				{
					float num2 = this.ScoreTarget(componentCreature);
					if (num2 > num)
					{
						num = num2;
						result = componentCreature;
					}
				}
			}
			return result;
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x000AC0DC File Offset: 0x000AA2DC
		public float ScoreTarget(ComponentCreature componentCreature)
		{
			bool flag = componentCreature.Entity.FindComponent<ComponentPlayer>() != null;
			bool flag2 = this.m_componentCreature.Category != CreatureCategory.WaterPredator && this.m_componentCreature.Category != CreatureCategory.WaterOther;
			bool flag3 = componentCreature == this.Target || this.m_subsystemGameInfo.WorldSettings.GameMode > GameMode.Harmless;
			bool flag4 = (componentCreature.Category & this.m_autoChaseMask) > (CreatureCategory)0;
			bool flag5 = componentCreature == this.Target || (flag4 && MathUtils.Remainder(0.004999999888241291 * this.m_subsystemTime.GameTime + (double)((float)(this.GetHashCode() % 1000) / 1000f) + (double)((float)(componentCreature.GetHashCode() % 1000) / 1000f), 1.0) < (double)this.m_chaseNonPlayerProbability);
			if (componentCreature != this.m_componentCreature && ((!flag && flag5) || (flag && flag3)) && componentCreature.Entity.IsAddedToProject && componentCreature.ComponentHealth.Health > 0f && (flag2 || this.IsTargetInWater(componentCreature.ComponentBody)))
			{
				float num = Vector3.Distance(this.m_componentCreature.ComponentBody.Position, componentCreature.ComponentBody.Position);
				if (num < this.m_range)
				{
					return this.m_range - num;
				}
			}
			return 0f;
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x000AC238 File Offset: 0x000AA438
		public bool IsTargetInWater(ComponentBody target)
		{
			return target.ImmersionDepth > 0f || (target.ParentBody != null && this.IsTargetInWater(target.ParentBody)) || (target.StandingOnBody != null && target.StandingOnBody.Position.Y < target.Position.Y && this.IsTargetInWater(target.StandingOnBody));
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x000AC2A4 File Offset: 0x000AA4A4
		public bool IsTargetInAttackRange(ComponentBody target)
		{
			if (this.IsBodyInAttackRange(target))
			{
				return true;
			}
			BoundingBox boundingBox = this.m_componentCreature.ComponentBody.BoundingBox;
			BoundingBox boundingBox2 = target.BoundingBox;
			Vector3 v = 0.5f * (boundingBox.Min + boundingBox.Max);
			Vector3 v2 = 0.5f * (boundingBox2.Min + boundingBox2.Max) - v;
			float num = v2.Length();
			Vector3 v3 = v2 / num;
			float num2 = 0.5f * (boundingBox.Max.X - boundingBox.Min.X + boundingBox2.Max.X - boundingBox2.Min.X);
			float num3 = 0.5f * (boundingBox.Max.Y - boundingBox.Min.Y + boundingBox2.Max.Y - boundingBox2.Min.Y);
			if (MathUtils.Abs(v2.Y) < num3 * 0.99f)
			{
				if (num < num2 + 0.99f && Vector3.Dot(v3, this.m_componentCreature.ComponentBody.Matrix.Forward) > 0.25f)
				{
					return true;
				}
			}
			else if (num < num3 + 0.3f && MathUtils.Abs(Vector3.Dot(v3, Vector3.UnitY)) > 0.8f)
			{
				return true;
			}
			return (target.ParentBody != null && this.IsTargetInAttackRange(target.ParentBody)) || (target.StandingOnBody != null && target.StandingOnBody.Position.Y < target.Position.Y && this.IsTargetInAttackRange(target.StandingOnBody));
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x000AC460 File Offset: 0x000AA660
		public bool IsBodyInAttackRange(ComponentBody target)
		{
			BoundingBox boundingBox = this.m_componentCreature.ComponentBody.BoundingBox;
			BoundingBox boundingBox2 = target.BoundingBox;
			Vector3 v = 0.5f * (boundingBox.Min + boundingBox.Max);
			Vector3 v2 = 0.5f * (boundingBox2.Min + boundingBox2.Max) - v;
			float num = v2.Length();
			Vector3 v3 = v2 / num;
			float num2 = 0.5f * (boundingBox.Max.X - boundingBox.Min.X + boundingBox2.Max.X - boundingBox2.Min.X);
			float num3 = 0.5f * (boundingBox.Max.Y - boundingBox.Min.Y + boundingBox2.Max.Y - boundingBox2.Min.Y);
			if (MathUtils.Abs(v2.Y) < num3 * 0.99f)
			{
				if (num < num2 + 0.99f && Vector3.Dot(v3, this.m_componentCreature.ComponentBody.Matrix.Forward) > 0.25f)
				{
					return true;
				}
			}
			else if (num < num3 + 0.3f && MathUtils.Abs(Vector3.Dot(v3, Vector3.UnitY)) > 0.8f)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x000AC5C4 File Offset: 0x000AA7C4
		public ComponentBody GetHitBody(ComponentBody target, out Vector3 hitPoint)
		{
			Vector3 vector = this.m_componentCreature.ComponentBody.BoundingBox.Center();
			Vector3 v = target.BoundingBox.Center();
			Ray3 ray = new Ray3(vector, Vector3.Normalize(v - vector));
			BodyRaycastResult? bodyRaycastResult = this.m_componentMiner.Raycast<BodyRaycastResult>(ray, RaycastMode.Interaction, true, true, true);
			if (bodyRaycastResult != null && bodyRaycastResult.Value.Distance < 1.75f && (bodyRaycastResult.Value.ComponentBody == target || bodyRaycastResult.Value.ComponentBody.IsChildOfBody(target) || target.IsChildOfBody(bodyRaycastResult.Value.ComponentBody) || target.StandingOnBody == bodyRaycastResult.Value.ComponentBody))
			{
				hitPoint = bodyRaycastResult.Value.HitPoint();
				return bodyRaycastResult.Value.ComponentBody;
			}
			hitPoint = default(Vector3);
			return null;
		}

		// Token: 0x04000A85 RID: 2693
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000A86 RID: 2694
		public SubsystemPlayers m_subsystemPlayers;

		// Token: 0x04000A87 RID: 2695
		public SubsystemSky m_subsystemSky;

		// Token: 0x04000A88 RID: 2696
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x04000A89 RID: 2697
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000A8A RID: 2698
		public SubsystemNoise m_subsystemNoise;

		// Token: 0x04000A8B RID: 2699
		public ComponentCreature m_componentCreature;

		// Token: 0x04000A8C RID: 2700
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000A8D RID: 2701
		public ComponentMiner m_componentMiner;

		// Token: 0x04000A8E RID: 2702
		public ComponentRandomFeedBehavior m_componentFeedBehavior;

		// Token: 0x04000A8F RID: 2703
		public ComponentCreatureModel m_componentCreatureModel;

		// Token: 0x04000A90 RID: 2704
		public DynamicArray<ComponentBody> m_componentBodies = new DynamicArray<ComponentBody>();

		// Token: 0x04000A91 RID: 2705
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000A92 RID: 2706
		public float m_dayChaseRange;

		// Token: 0x04000A93 RID: 2707
		public float m_nightChaseRange;

		// Token: 0x04000A94 RID: 2708
		public float m_dayChaseTime;

		// Token: 0x04000A95 RID: 2709
		public float m_nightChaseTime;

		// Token: 0x04000A96 RID: 2710
		public float m_chaseNonPlayerProbability;

		// Token: 0x04000A97 RID: 2711
		public float m_chaseWhenAttackedProbability;

		// Token: 0x04000A98 RID: 2712
		public float m_chaseOnTouchProbability;

		// Token: 0x04000A99 RID: 2713
		public CreatureCategory m_autoChaseMask;

		// Token: 0x04000A9A RID: 2714
		public float m_importanceLevel;

		// Token: 0x04000A9B RID: 2715
		public float m_targetUnsuitableTime;

		// Token: 0x04000A9C RID: 2716
		public float m_targetInRangeTime;

		// Token: 0x04000A9D RID: 2717
		public double m_nextUpdateTime;

		// Token: 0x04000A9E RID: 2718
		public ComponentCreature m_target;

		// Token: 0x04000A9F RID: 2719
		public float m_dt;

		// Token: 0x04000AA0 RID: 2720
		public float m_range;

		// Token: 0x04000AA1 RID: 2721
		public float m_chaseTime;

		// Token: 0x04000AA2 RID: 2722
		public bool m_isPersistent;

		// Token: 0x04000AA3 RID: 2723
		public float m_autoChaseSuppressionTime;

		// Token: 0x04000AA4 RID: 2724
		private bool m_isAttack;
	}
}
