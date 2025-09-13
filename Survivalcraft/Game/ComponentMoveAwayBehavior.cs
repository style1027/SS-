using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200024A RID: 586
	public class ComponentMoveAwayBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600147F RID: 5247 RVA: 0x000C5DDE File Offset: 0x000C3FDE
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x000C5DE1 File Offset: 0x000C3FE1
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x000C5DE9 File Offset: 0x000C3FE9
		public void Update(float dt)
		{
			this.m_stateMachine.Update();
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x000C5DF8 File Offset: 0x000C3FF8
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			ComponentBody componentBody = this.m_componentCreature.ComponentBody;
			componentBody.CollidedWithBody = (Action<ComponentBody>)Delegate.Combine(componentBody.CollidedWithBody, new Action<ComponentBody>(delegate(ComponentBody body)
			{
				this.m_target = body;
				this.m_isFast = (MathUtils.Max(body.Velocity.Length(), this.m_componentCreature.ComponentBody.Velocity.Length()) > 3f);
			}));
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = 0f;
				this.m_target = null;
			}, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Move");
				}
				if (this.m_target != null)
				{
					this.m_importanceLevel = 6f;
				}
			}, null);
			this.m_stateMachine.AddState("Move", delegate
			{
				if (this.m_random.Float(0f, 1f) < 0.5f)
				{
					this.m_componentCreature.ComponentCreatureSounds.PlayIdleSound(true);
				}
				if (this.m_target != null)
				{
					Vector3 vector = this.m_target.Position + 0.5f * this.m_target.Velocity;
					Vector2 v = Vector2.Normalize(this.m_componentCreature.ComponentBody.Position.XZ - vector.XZ);
					Vector2 vector2 = Vector2.Zero;
					float num = float.MinValue;
					for (float num2 = 0f; num2 < 6.2831855f; num2 += 0.1f)
					{
						Vector2 vector3 = Vector2.CreateFromAngle(num2);
						if (Vector2.Dot(vector3, v) > 0.2f)
						{
							float num3 = Vector2.Dot(this.m_componentCreature.ComponentBody.Matrix.Forward.XZ, vector3);
							if (num3 > num)
							{
								vector2 = vector3;
								num = num3;
							}
						}
					}
					float s = this.m_random.Float(1.5f, 2f);
					float speed = this.m_isFast ? 0.7f : 0.35f;
					this.m_componentPathfinding.SetDestination(new Vector3?(this.m_componentCreature.ComponentBody.Position + s * new Vector3(vector2.X, 0f, vector2.Y)), speed, 1f, 0, false, true, false, null);
				}
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				else if (this.m_componentPathfinding.IsStuck || this.m_componentPathfinding.Destination == null)
				{
					this.m_importanceLevel = 0f;
				}
				this.m_componentCreature.ComponentCreatureModel.LookRandomOrder = true;
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x04000D46 RID: 3398
		public ComponentCreature m_componentCreature;

		// Token: 0x04000D47 RID: 3399
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000D48 RID: 3400
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000D49 RID: 3401
		public float m_importanceLevel;

		// Token: 0x04000D4A RID: 3402
		public ComponentBody m_target;

		// Token: 0x04000D4B RID: 3403
		public bool m_isFast;
	}
}
