using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200023B RID: 571
	public class ComponentHowlBehavior : ComponentBehavior, IUpdateable
	{
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06001363 RID: 4963 RVA: 0x000BBA8B File Offset: 0x000B9C8B
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06001364 RID: 4964 RVA: 0x000BBA8E File Offset: 0x000B9C8E
		public override float ImportanceLevel
		{
			get
			{
				return this.m_importanceLevel;
			}
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x000BBA96 File Offset: 0x000B9C96
		public void Update(float dt)
		{
			this.m_stateMachine.Update();
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x000BBAA4 File Offset: 0x000B9CA4
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPathfinding = base.Entity.FindComponent<ComponentPathfinding>(true);
			this.m_howlSoundName = valuesDictionary.GetValue<string>("HowlSoundName");
			this.m_stateMachine.AddState("Inactive", delegate
			{
				this.m_importanceLevel = 0f;
			}, delegate
			{
				if (this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Howl");
				}
				if (this.m_subsystemSky.SkyLightIntensity < 0.1f)
				{
					if (this.m_random.Float(0f, 1f) < 0.015f * this.m_subsystemTime.GameTimeDelta)
					{
						this.m_importanceLevel = this.m_random.Float(1f, 3f);
						return;
					}
				}
				else
				{
					this.m_importanceLevel = 0f;
				}
			}, null);
			this.m_stateMachine.AddState("Howl", delegate
			{
				this.m_howlTime = 0f;
				this.m_howlDuration = this.m_random.Float(5f, 6f);
				this.m_componentPathfinding.Stop();
				this.m_importanceLevel = 10f;
			}, delegate
			{
				if (!this.IsActive)
				{
					this.m_stateMachine.TransitionTo("Inactive");
				}
				this.m_componentCreature.ComponentLocomotion.LookOrder = new Vector2(this.m_componentCreature.ComponentLocomotion.LookOrder.X, 2f);
				float num = this.m_howlTime + this.m_subsystemTime.GameTimeDelta;
				if (this.m_howlTime <= 0.5f && num > 0.5f)
				{
					this.m_subsystemAudio.PlayRandomSound(this.m_howlSoundName, 1f, this.m_random.Float(-0.1f, 0.1f), this.m_componentCreature.ComponentBody.Position, 10f, true);
				}
				this.m_howlTime = num;
				if (this.m_howlTime >= this.m_howlDuration)
				{
					this.m_importanceLevel = 0f;
				}
			}, null);
			this.m_stateMachine.TransitionTo("Inactive");
		}

		// Token: 0x04000C69 RID: 3177
		public SubsystemSky m_subsystemSky;

		// Token: 0x04000C6A RID: 3178
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000C6B RID: 3179
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000C6C RID: 3180
		public ComponentCreature m_componentCreature;

		// Token: 0x04000C6D RID: 3181
		public ComponentPathfinding m_componentPathfinding;

		// Token: 0x04000C6E RID: 3182
		public float m_importanceLevel;

		// Token: 0x04000C6F RID: 3183
		public string m_howlSoundName;

		// Token: 0x04000C70 RID: 3184
		public float m_howlTime;

		// Token: 0x04000C71 RID: 3185
		public float m_howlDuration;

		// Token: 0x04000C72 RID: 3186
		public Game.Random m_random = new Game.Random();
	}
}
