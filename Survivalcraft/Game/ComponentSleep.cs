using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000259 RID: 601
	public class ComponentSleep : Component, IUpdateable
	{
		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x000CD356 File Offset: 0x000CB556
		public bool IsSleeping
		{
			get
			{
				return this.m_sleepStartTime != null;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x000CD363 File Offset: 0x000CB563
		public float SleepFactor
		{
			get
			{
				return this.m_sleepFactor;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x000CD36B File Offset: 0x000CB56B
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x000CD370 File Offset: 0x000CB570
		public bool CanSleep(out string reason)
		{
			Block block = (this.m_componentPlayer.ComponentBody.StandingOnValue != null) ? BlocksManager.Blocks[Terrain.ExtractContents(this.m_componentPlayer.ComponentBody.StandingOnValue.Value)] : null;
			if (block == null || this.m_componentPlayer.ComponentBody.ImmersionDepth > 0f)
			{
				reason = LanguageControl.Get(ComponentSleep.fName, 1);
				return false;
			}
			if (block != null && block.SleepSuitability == 0f)
			{
				reason = LanguageControl.Get(ComponentSleep.fName, 2);
				return false;
			}
			if (this.m_componentPlayer.ComponentVitalStats.Sleep > 0.99f)
			{
				reason = LanguageControl.Get(ComponentSleep.fName, 3);
				return false;
			}
			if (this.m_componentPlayer.ComponentVitalStats.Wetness > 0.95f)
			{
				reason = LanguageControl.Get(ComponentSleep.fName, 4);
				return false;
			}
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					Vector3 start = this.m_componentPlayer.ComponentBody.Position + new Vector3((float)i, 1f, (float)j);
					Vector3 end = new Vector3(start.X, 255f, start.Z);
					if (this.m_subsystemTerrain.Raycast(start, end, false, true, (int value, float distance) => Terrain.ExtractContents(value) != 0) == null)
					{
						reason = LanguageControl.Get(ComponentSleep.fName, 5);
						return false;
					}
				}
			}
			reason = string.Empty;
			return true;
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x000CD508 File Offset: 0x000CB708
		public void Sleep(bool allowManualWakeup)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				CommonLib.Net.QueuePackage(new ComponentSleepPackage(this, ComponentSleepPackage.EventType.SleepRequest, allowManualWakeup, false, ""));
				return;
			}
			this.NetSleep(allowManualWakeup);
			CommonLib.Net.QueuePackage(new ComponentSleepPackage(this, ComponentSleepPackage.EventType.Sleep, allowManualWakeup, true, ""));
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x000CD558 File Offset: 0x000CB758
		public void WakeUp()
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				CommonLib.Net.QueuePackage(new ComponentSleepPackage(this, ComponentSleepPackage.EventType.WakeupRequest, false, false, ""));
				return;
			}
			this.NetWakeUp();
			CommonLib.Net.QueuePackage(new ComponentSleepPackage(this, ComponentSleepPackage.EventType.WakeUp, false, false, ""));
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x000CD5A4 File Offset: 0x000CB7A4
		public void NetSleep(bool allowManualWakeup)
		{
			if (!this.IsSleeping)
			{
				this.m_sleepStartTime = new double?(this.m_subsystemGameInfo.TotalElapsedGameTime);
				this.m_allowManualWakeUp = allowManualWakeup;
				this.m_minWetness = float.MaxValue;
				this.m_messageFactor = 0f;
				if (this.m_componentPlayer.PlayerStats != null)
				{
					this.m_componentPlayer.PlayerStats.TimesWentToSleep += 1L;
				}
			}
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x000CD614 File Offset: 0x000CB814
		public void NetWakeUp()
		{
			if (this.m_sleepStartTime != null)
			{
				this.m_sleepStartTime = null;
				this.m_componentPlayer.PlayerData.SpawnPosition = this.m_componentPlayer.ComponentBody.Position + new Vector3(0f, 0.1f, 0f);
			}
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x000CD674 File Offset: 0x000CB874
		public void Update(float dt)
		{
			if (this.IsSleeping && this.m_componentPlayer.ComponentHealth.Health > 0f)
			{
				float amount = 0.33f * Time.FrameDuration;
				if (CommonLib.WorkType == WorkType.Server && this.m_componentPlayer.ComponentSleep.m_subsystemUpdate.UpdatesPerFrame == 1 && this.m_componentPlayer.ComponentSleep.IsSleeping)
				{
					amount *= this.m_subsystemGameInfo.WorldSettings.RecoverFator;
				}
				this.m_sleepFactor = MathUtils.Min(this.m_sleepFactor + amount, 1f);
				this.m_minWetness = MathUtils.Min(this.m_minWetness, this.m_componentPlayer.ComponentVitalStats.Wetness);
				this.m_componentPlayer.PlayerStats.TimeSlept += (double)this.m_subsystemGameInfo.TotalElapsedGameTimeDelta;
				if ((this.m_componentPlayer.ComponentVitalStats.Sleep >= 1f || this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative) && this.m_subsystemTimeOfDay.TimeOfDay > 0.3f && this.m_subsystemTimeOfDay.TimeOfDay < 0.59999996f && this.m_sleepStartTime != null)
				{
					double totalElapsedGameTime = this.m_subsystemGameInfo.TotalElapsedGameTime;
					double? num2 = this.m_sleepStartTime + 180.0;
					if (totalElapsedGameTime > num2.GetValueOrDefault() & num2 != null)
					{
						this.WakeUp();
					}
				}
				if (this.m_componentPlayer.ComponentHealth.HealthChange < 0f && (this.m_componentPlayer.ComponentHealth.Health < 0.5f || this.m_componentPlayer.ComponentVitalStats.Sleep > 0.5f))
				{
					this.WakeUp();
				}
				if (this.m_componentPlayer.ComponentVitalStats.Wetness > this.m_minWetness + 0.05f && this.m_componentPlayer.ComponentVitalStats.Sleep > 0.2f)
				{
					this.WakeUp();
					this.m_subsystemTime.QueueGameTimeDelayedExecution(this.m_subsystemTime.GameTime + 1.0, delegate
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentSleep.fName, 6), Color.White, true, true);
					});
				}
				if (this.m_sleepStartTime != null)
				{
					float num = (float)(this.m_subsystemGameInfo.TotalElapsedGameTime - this.m_sleepStartTime.Value);
					if (this.m_allowManualWakeUp && num > 10f)
					{
						if (this.m_componentPlayer.GameWidget.Input.Any && !DialogsManager.HasDialogs(this.m_componentPlayer.GameWidget))
						{
							this.m_componentPlayer.GameWidget.Input.Clear();
							this.WakeUp();
							this.m_subsystemTime.QueueGameTimeDelayedExecution(this.m_subsystemTime.GameTime + 2.0, delegate
							{
								this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentSleep.fName, 7), Color.White, true, false);
							});
						}
						this.m_messageFactor = MathUtils.Min(this.m_messageFactor + 0.5f * Time.FrameDuration, 1f);
						this.m_componentPlayer.ComponentScreenOverlays.Message = LanguageControl.Get(ComponentSleep.fName, 8);
						this.m_componentPlayer.ComponentScreenOverlays.MessageFactor = this.m_messageFactor;
					}
					if (!this.m_allowManualWakeUp && num > 5f)
					{
						this.m_messageFactor = MathUtils.Min(this.m_messageFactor + 1f * Time.FrameDuration, 1f);
						this.m_componentPlayer.ComponentScreenOverlays.Message = LanguageControl.Get(ComponentSleep.fName, 9);
						this.m_componentPlayer.ComponentScreenOverlays.MessageFactor = this.m_messageFactor;
					}
				}
			}
			else
			{
				this.m_sleepFactor = MathUtils.Max(this.m_sleepFactor - 1f * Time.FrameDuration, 0f);
			}
			this.m_componentPlayer.ComponentScreenOverlays.BlackoutFactor = MathUtils.Max(this.m_componentPlayer.ComponentScreenOverlays.BlackoutFactor, this.m_sleepFactor);
			if (this.m_sleepFactor > 0.01f)
			{
				this.m_componentPlayer.ComponentScreenOverlays.FloatingMessage = LanguageControl.Get(ComponentSleep.fName, 10);
				this.m_componentPlayer.ComponentScreenOverlays.FloatingMessageFactor = MathUtils.Saturate(10f * (this.m_sleepFactor - 0.9f));
			}
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x000CDAC8 File Offset: 0x000CBCC8
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemPlayers = base.Project.FindSubsystem<SubsystemPlayers>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemUpdate = base.Project.FindSubsystem<SubsystemUpdate>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemTimeOfDay = base.Project.FindSubsystem<SubsystemTimeOfDay>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
			this.m_sleepStartTime = new double?(valuesDictionary.GetValue<double>("SleepStartTime"));
			this.m_allowManualWakeUp = valuesDictionary.GetValue<bool>("AllowManualWakeUp");
			double? sleepStartTime = this.m_sleepStartTime;
			double num = 0.0;
			if (sleepStartTime.GetValueOrDefault() == num & sleepStartTime != null)
			{
				this.m_sleepStartTime = null;
			}
			if (this.m_sleepStartTime != null)
			{
				this.m_sleepFactor = 1f;
				this.m_minWetness = float.MaxValue;
			}
			this.m_componentPlayer.ComponentHealth.Attacked += delegate(ComponentCreature <p0>)
			{
				if (this.IsSleeping && this.m_componentPlayer.ComponentVitalStats.Sleep > 0.25f)
				{
					this.WakeUp();
				}
			};
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x000CDBEC File Offset: 0x000CBDEC
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<double>("SleepStartTime", (this.m_sleepStartTime != null) ? this.m_sleepStartTime.Value : 0.0);
			valuesDictionary.SetValue<bool>("AllowManualWakeUp", this.m_allowManualWakeUp);
		}

		// Token: 0x04000E18 RID: 3608
		public SubsystemPlayers m_subsystemPlayers;

		// Token: 0x04000E19 RID: 3609
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000E1A RID: 3610
		public SubsystemUpdate m_subsystemUpdate;

		// Token: 0x04000E1B RID: 3611
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000E1C RID: 3612
		public SubsystemTimeOfDay m_subsystemTimeOfDay;

		// Token: 0x04000E1D RID: 3613
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000E1E RID: 3614
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000E1F RID: 3615
		public double? m_sleepStartTime;

		// Token: 0x04000E20 RID: 3616
		public float m_sleepFactor;

		// Token: 0x04000E21 RID: 3617
		public bool m_allowManualWakeUp;

		// Token: 0x04000E22 RID: 3618
		public static string fName = "ComponentSleep";

		// Token: 0x04000E23 RID: 3619
		public float m_minWetness;

		// Token: 0x04000E24 RID: 3620
		public float m_messageFactor;
	}
}
