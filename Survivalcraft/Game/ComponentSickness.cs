using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000257 RID: 599
	public class ComponentSickness : Component, IUpdateable
	{
		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x000CCB2C File Offset: 0x000CAD2C
		public bool IsSick
		{
			get
			{
				return this.m_sicknessDuration > 0f;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x000CCB3B File Offset: 0x000CAD3B
		public bool IsPuking
		{
			get
			{
				return this.m_pukeParticleSystem != null;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x000CCB46 File Offset: 0x000CAD46
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x000CCB49 File Offset: 0x000CAD49
		public void StartSickness()
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.StartSicknessNet();
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x000CCB5A File Offset: 0x000CAD5A
		public void StartSicknessNet()
		{
			if (this.m_sicknessDuration == 0f)
			{
				this.m_componentPlayer.PlayerStats.TimesWasSick += 1L;
			}
			this.m_sicknessDuration = 900f;
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x000CCB8D File Offset: 0x000CAD8D
		public void EndSickness()
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				CommonLib.Net.QueuePackage(new ComponentSicknessPackage(this));
				this.m_sicknessDuration = 0f;
			}
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x000CCBB4 File Offset: 0x000CADB4
		public void Puke()
		{
			this.m_lastPukeTime = new double?(this.m_subsystemTime.GameTime);
			this.m_pukeParticleSystem = new PukeParticleSystem(this.m_subsystemTerrain);
			this.m_subsystemParticles.AddParticleSystem(this.m_pukeParticleSystem);
			this.m_componentPlayer.ComponentCreatureSounds.PlayPukeSound();
			base.Project.FindSubsystem<SubsystemNoise>(true).MakeNoise(this.m_componentPlayer.ComponentBody.Position, 0.25f, 10f);
			this.m_greenoutDuration = 0.8f;
			this.m_componentPlayer.PlayerStats.TimesPuked += 1L;
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x000CCC58 File Offset: 0x000CAE58
		public void NauseaEffect()
		{
			this.m_lastNauseaTime = new double?(this.m_subsystemTime.GameTime);
			this.m_componentPlayer.ComponentCreatureSounds.PlayMoanSound();
			float injury = MathUtils.Min(0.1f, this.m_componentPlayer.ComponentHealth.Health - 0.075f);
			if (injury > 0f)
			{
				this.m_subsystemTime.QueueGameTimeDelayedExecution(this.m_subsystemTime.GameTime + 0.75, delegate
				{
					this.m_componentPlayer.ComponentHealth.Injure(injury, null, false, LanguageControl.Get(ComponentSickness.fName, 1));
				});
			}
			if (this.m_pukeParticleSystem == null)
			{
				if (this.m_lastPukeTime != null)
				{
					double? num = this.m_subsystemTime.GameTime - this.m_lastPukeTime;
					double num2 = 50.0;
					if (!(num.GetValueOrDefault() > num2 & num != null))
					{
						goto IL_104;
					}
				}
				this.Puke();
				return;
			}
			IL_104:
			this.m_greenoutDuration = MathUtils.Lerp(4f, 2f, this.m_componentPlayer.ComponentHealth.Health);
			if (this.m_lastMessageTime != null)
			{
				double? num = Time.FrameStartTime - this.m_lastMessageTime;
				double num2 = 60.0;
				if (!(num.GetValueOrDefault() > num2 & num != null))
				{
					return;
				}
			}
			this.m_lastMessageTime = new double?(Time.FrameStartTime);
			this.m_subsystemTime.QueueGameTimeDelayedExecution(this.m_subsystemTime.GameTime + 1.5, delegate
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentSickness.fName, 2), Color.White, true, true);
			});
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x000CCE28 File Offset: 0x000CB028
		public void Update(float dt)
		{
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative || !this.m_subsystemGameInfo.WorldSettings.AreAdventureSurvivalMechanicsEnabled)
			{
				this.m_sicknessDuration = 0f;
				return;
			}
			if (this.m_sicknessDuration > 0f)
			{
				if (this.m_componentPlayer.ComponentSleep.IsSleeping && this.m_componentPlayer.ComponentSleep.m_subsystemUpdate.UpdatesPerFrame == 1 && CommonLib.WorkType == WorkType.Server)
				{
					dt *= this.m_subsystemGameInfo.WorldSettings.RecoverFator;
				}
				this.m_sicknessDuration = MathUtils.Max(this.m_sicknessDuration - dt, 0f);
				if (this.m_componentPlayer.ComponentHealth.Health > 0f && !this.m_componentPlayer.ComponentSleep.IsSleeping && this.m_subsystemTime.PeriodicGameTimeEvent(3.0, -0.009999999776482582))
				{
					if (this.m_lastNauseaTime != null)
					{
						double? num2 = this.m_subsystemTime.GameTime - this.m_lastNauseaTime;
						double num3 = 15.0;
						if (!(num2.GetValueOrDefault() > num3 & num2 != null))
						{
							goto IL_16F;
						}
					}
					if (CommonLib.WorkType != WorkType.Client)
					{
						this.NauseaEffect();
						CommonLib.Net.QueuePackage(new ComponentSicknessPackage(this));
					}
				}
			}
			IL_16F:
			if (this.m_pukeParticleSystem != null)
			{
				float num = MathUtils.DegToRad(MathUtils.Lerp(-35f, -60f, SimplexNoise.Noise(2f * (float)MathUtils.Remainder(this.m_subsystemTime.GameTime, 10000.0))));
				this.m_componentPlayer.ComponentLocomotion.LookOrder = new Vector2(this.m_componentPlayer.ComponentLocomotion.LookOrder.X, MathUtils.Clamp(num - this.m_componentPlayer.ComponentLocomotion.LookAngles.Y, -2f, 2f));
				Vector3 upVector = this.m_componentPlayer.ComponentCreatureModel.EyeRotation.GetUpVector();
				Vector3 forwardVector = this.m_componentPlayer.ComponentCreatureModel.EyeRotation.GetForwardVector();
				this.m_pukeParticleSystem.Position = this.m_componentPlayer.ComponentCreatureModel.EyePosition - 0.08f * upVector + 0.3f * forwardVector;
				this.m_pukeParticleSystem.Direction = Vector3.Normalize(forwardVector + 0.5f * upVector);
				if (this.m_pukeParticleSystem.IsStopped)
				{
					this.m_pukeParticleSystem = null;
				}
			}
			if (this.m_greenoutDuration > 0f)
			{
				this.m_greenoutDuration = MathUtils.Max(this.m_greenoutDuration - dt, 0f);
				this.m_greenoutFactor = MathUtils.Min(this.m_greenoutFactor + 0.5f * dt, 0.95f);
			}
			else if (this.m_greenoutFactor > 0f)
			{
				this.m_greenoutFactor = MathUtils.Max(this.m_greenoutFactor - 0.5f * dt, 0f);
			}
			this.m_componentPlayer.ComponentScreenOverlays.GreenoutFactor = MathUtils.Max(this.m_greenoutFactor, this.m_componentPlayer.ComponentScreenOverlays.GreenoutFactor);
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x000CD180 File Offset: 0x000CB380
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
			this.m_sicknessDuration = valuesDictionary.GetValue<float>("SicknessDuration");
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x000CD1F8 File Offset: 0x000CB3F8
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<float>("SicknessDuration", this.m_sicknessDuration);
		}

		// Token: 0x04000E09 RID: 3593
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000E0A RID: 3594
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000E0B RID: 3595
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000E0C RID: 3596
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000E0D RID: 3597
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000E0E RID: 3598
		public PukeParticleSystem m_pukeParticleSystem;

		// Token: 0x04000E0F RID: 3599
		public float m_sicknessDuration;

		// Token: 0x04000E10 RID: 3600
		public float m_greenoutDuration;

		// Token: 0x04000E11 RID: 3601
		public float m_greenoutFactor;

		// Token: 0x04000E12 RID: 3602
		public double? m_lastNauseaTime;

		// Token: 0x04000E13 RID: 3603
		public double? m_lastMessageTime;

		// Token: 0x04000E14 RID: 3604
		public double? m_lastPukeTime;

		// Token: 0x04000E15 RID: 3605
		public static string fName = "ComponentSickness";
	}
}
