using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000230 RID: 560
	public class ComponentFlu : Component, IUpdateable
	{
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x000B4D17 File Offset: 0x000B2F17
		public bool HasFlu
		{
			get
			{
				return this.m_fluDuration > 0f;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x000B4D26 File Offset: 0x000B2F26
		public bool IsCoughing
		{
			get
			{
				return this.m_coughDuration > 0f;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600128C RID: 4748 RVA: 0x000B4D35 File Offset: 0x000B2F35
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x000B4D38 File Offset: 0x000B2F38
		public void StartFlu()
		{
			if (this.m_fluDuration == 0f)
			{
				this.m_componentPlayer.PlayerStats.TimesHadFlu += 1L;
			}
			this.m_fluDuration = 900f;
			this.m_subsystemTime.QueueGameTimeDelayedExecution(this.m_subsystemTime.GameTime + 10.0, delegate
			{
				this.m_componentPlayer.ComponentVitalStats.MakeSleepy(0.2f);
			});
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x000B4DA4 File Offset: 0x000B2FA4
		public void Sneeze()
		{
			this.m_sneezeDuration = 1f;
			this.m_componentPlayer.ComponentCreatureSounds.PlaySneezeSound();
			base.Project.FindSubsystem<SubsystemNoise>(true).MakeNoise(this.m_componentPlayer.ComponentBody.Position, 0.25f, 10f);
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x000B4DF8 File Offset: 0x000B2FF8
		public void Cough()
		{
			this.m_lastCoughTime = this.m_subsystemTime.GameTime;
			this.m_coughDuration = 4f;
			this.m_componentPlayer.ComponentCreatureSounds.PlayCoughSound();
			base.Project.FindSubsystem<SubsystemNoise>(true).MakeNoise(this.m_componentPlayer.ComponentBody.Position, 0.25f, 10f);
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x000B4E5C File Offset: 0x000B305C
		public void Update(float dt)
		{
			if (CommonLib.WorkType != WorkType.Client && Time.PeriodicEvent(1.0, 0.5))
			{
				CommonLib.Net.QueuePackage(new ComponentFluPackage(this, ComponentFluPackage.EventType.SyncStat));
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative || !this.m_subsystemGameInfo.WorldSettings.AreAdventureSurvivalMechanicsEnabled)
			{
				this.m_fluDuration = 0f;
				this.m_fluOnset = 0f;
				return;
			}
			if (this.m_fluDuration > 0f)
			{
				this.m_fluOnset = 0f;
				float num = 1f;
				if (this.m_componentPlayer.ComponentVitalStats.Temperature > 16f)
				{
					num = 2f;
				}
				else if (this.m_componentPlayer.ComponentVitalStats.Temperature > 12f)
				{
					num = 1.5f;
				}
				else if (this.m_componentPlayer.ComponentVitalStats.Temperature < 8f)
				{
					num = 0.5f;
				}
				this.m_fluDuration = MathUtils.Max(this.m_fluDuration - num * dt, 0f);
				if (this.m_componentPlayer.ComponentHealth.Health > 0f && !this.m_componentPlayer.ComponentSleep.IsSleeping && this.m_subsystemTime.PeriodicGameTimeEvent(5.0, -0.009999999776482582) && this.m_subsystemTime.GameTime - this.m_lastEffectTime > 13.0 && CommonLib.WorkType != WorkType.Client)
				{
					this.FluEffect();
					CommonLib.Net.QueuePackage(new ComponentFluPackage(this, ComponentFluPackage.EventType.FluEffect));
				}
			}
			else if (this.m_componentPlayer.ComponentVitalStats.Temperature < 6f)
			{
				float num2 = 13f;
				this.m_fluOnset += dt;
				if (this.m_fluOnset > 120f)
				{
					num2 = 9f;
					if (this.m_subsystemTime.PeriodicGameTimeEvent(1.0, 0.0) && this.m_random.Bool(0.025f) && CommonLib.WorkType != WorkType.Client)
					{
						this.StartFlu();
						CommonLib.Net.QueuePackage(new ComponentFluPackage(this, ComponentFluPackage.EventType.StartFlu));
					}
					if (this.m_subsystemTime.GameTime - this.m_lastMessageTime > 60.0)
					{
						this.m_lastMessageTime = this.m_subsystemTime.GameTime;
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentFlu.fName, 1), Color.White, true, true);
					}
				}
				if (this.m_fluOnset > 60f && this.m_subsystemTime.PeriodicGameTimeEvent((double)num2, -0.009999999776482582) && this.m_random.Bool(0.75f) && CommonLib.WorkType != WorkType.Client)
				{
					this.Sneeze();
					CommonLib.Net.QueuePackage(new ComponentFluPackage(this, ComponentFluPackage.EventType.Sneeze));
				}
			}
			else
			{
				this.m_fluOnset = 0f;
			}
			if ((this.m_coughDuration > 0f || this.m_sneezeDuration > 0f) && this.m_componentPlayer.ComponentHealth.Health > 0f && !this.m_componentPlayer.ComponentSleep.IsSleeping)
			{
				this.m_coughDuration = MathUtils.Max(this.m_coughDuration - dt, 0f);
				this.m_sneezeDuration = MathUtils.Max(this.m_sneezeDuration - dt, 0f);
				float num3 = MathUtils.DegToRad(MathUtils.Lerp(-35f, -65f, SimplexNoise.Noise(4f * (float)MathUtils.Remainder(this.m_subsystemTime.GameTime, 10000.0))));
				this.m_componentPlayer.ComponentLocomotion.LookOrder = new Vector2(this.m_componentPlayer.ComponentLocomotion.LookOrder.X, MathUtils.Clamp(num3 - this.m_componentPlayer.ComponentLocomotion.LookAngles.Y, -3f, 3f));
				if (this.m_random.Bool(2f * dt) && CommonLib.WorkType != WorkType.Client)
				{
					Vector3 vector = -1.2f * this.m_componentPlayer.ComponentCreatureModel.EyeRotation.GetForwardVector();
					this.m_componentPlayer.ComponentBody.ApplyImpulse(vector);
				}
			}
			if (this.m_blackoutDuration > 0f)
			{
				this.m_blackoutDuration = MathUtils.Max(this.m_blackoutDuration - dt, 0f);
				this.m_blackoutFactor = MathUtils.Min(this.m_blackoutFactor + 0.5f * dt, 0.95f);
			}
			else if (this.m_blackoutFactor > 0f)
			{
				this.m_blackoutFactor = MathUtils.Max(this.m_blackoutFactor - 0.5f * dt, 0f);
			}
			this.m_componentPlayer.ComponentScreenOverlays.BlackoutFactor = MathUtils.Max(this.m_blackoutFactor, this.m_componentPlayer.ComponentScreenOverlays.BlackoutFactor);
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x000B5340 File Offset: 0x000B3540
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
			this.m_fluDuration = valuesDictionary.GetValue<float>("FluDuration");
			this.m_fluOnset = valuesDictionary.GetValue<float>("FluOnset");
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x000B53DB File Offset: 0x000B35DB
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<float>("FluDuration", this.m_fluDuration);
			valuesDictionary.SetValue<float>("FluOnset", this.m_fluOnset);
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x000B5400 File Offset: 0x000B3600
		public void FluEffect()
		{
			this.m_lastEffectTime = this.m_subsystemTime.GameTime;
			this.m_blackoutDuration = MathUtils.Lerp(4f, 2f, this.m_componentPlayer.ComponentHealth.Health);
			float injury = MathUtils.Min(0.1f, this.m_componentPlayer.ComponentHealth.Health - 0.175f);
			if (injury > 0f)
			{
				this.m_subsystemTime.QueueGameTimeDelayedExecution(this.m_subsystemTime.GameTime + 0.75, delegate
				{
					this.m_componentPlayer.ComponentHealth.Injure(injury, null, false, LanguageControl.Get(ComponentFlu.fName, 4));
				});
			}
			if (Time.FrameStartTime - this.m_lastMessageTime > 60.0)
			{
				this.m_lastMessageTime = Time.FrameStartTime;
				this.m_subsystemTime.QueueGameTimeDelayedExecution(this.m_subsystemTime.GameTime + 1.5, delegate
				{
					if (this.m_componentPlayer.ComponentVitalStats.Temperature < 8f)
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentFlu.fName, 2), Color.White, true, true);
						return;
					}
					this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentFlu.fName, 3), Color.White, true, true);
				});
			}
			if (this.m_coughDuration == 0f && (this.m_subsystemTime.GameTime - this.m_lastCoughTime > 40.0 || this.m_random.Bool(0.5f)))
			{
				this.Cough();
				return;
			}
			if (this.m_sneezeDuration == 0f)
			{
				this.Sneeze();
			}
		}

		// Token: 0x04000BA4 RID: 2980
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000BA5 RID: 2981
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000BA6 RID: 2982
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000BA7 RID: 2983
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000BA8 RID: 2984
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000BA9 RID: 2985
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000BAA RID: 2986
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000BAB RID: 2987
		public float m_fluOnset;

		// Token: 0x04000BAC RID: 2988
		public static string fName = "ComponentFlu";

		// Token: 0x04000BAD RID: 2989
		public float m_fluDuration;

		// Token: 0x04000BAE RID: 2990
		public float m_coughDuration;

		// Token: 0x04000BAF RID: 2991
		public float m_sneezeDuration;

		// Token: 0x04000BB0 RID: 2992
		public float m_blackoutDuration;

		// Token: 0x04000BB1 RID: 2993
		public float m_blackoutFactor;

		// Token: 0x04000BB2 RID: 2994
		public double m_lastEffectTime = -1000.0;

		// Token: 0x04000BB3 RID: 2995
		public double m_lastCoughTime = -1000.0;

		// Token: 0x04000BB4 RID: 2996
		public double m_lastMessageTime = -1000.0;
	}
}
