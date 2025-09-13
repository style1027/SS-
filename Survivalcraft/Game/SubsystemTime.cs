using System;
using System.Collections.Generic;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000204 RID: 516
	public class SubsystemTime : Subsystem
	{
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x000A04E6 File Offset: 0x0009E6E6
		public double GameTime
		{
			get
			{
				return this.m_gameTime;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x000A04EE File Offset: 0x0009E6EE
		public float GameTimeDelta
		{
			get
			{
				return this.m_gameTimeDelta;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x000A04F6 File Offset: 0x0009E6F6
		public float PreviousGameTimeDelta
		{
			get
			{
				return this.m_prevGameTimeDelta;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x000A04FE File Offset: 0x0009E6FE
		// (set) Token: 0x06001002 RID: 4098 RVA: 0x000A0506 File Offset: 0x0009E706
		public float GameTimeFactor
		{
			get
			{
				return this.m_gameTimeFactor;
			}
			set
			{
				this.m_gameTimeFactor = MathUtils.Clamp(value, 0f, 256f);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x000A051E File Offset: 0x0009E71E
		// (set) Token: 0x06001004 RID: 4100 RVA: 0x000A0526 File Offset: 0x0009E726
		public float? FixedTimeStep { get; set; }

		// Token: 0x06001005 RID: 4101 RVA: 0x000A0530 File Offset: 0x0009E730
		public void NextFrame()
		{
			this.m_prevGameTimeDelta = this.m_gameTimeDelta;
			this.m_gameTimeDelta = MathUtils.Min(Time.FrameDuration, 0.1f);
			this.m_gameTime += (double)this.m_gameTimeDelta;
			int num = 0;
			while (num < this.m_delayedExecutionsRequests.Count)
			{
				SubsystemTime.DelayedExecutionRequest delayedExecutionRequest = this.m_delayedExecutionsRequests[num];
				if (delayedExecutionRequest.GameTime >= 0.0 && this.GameTime >= delayedExecutionRequest.GameTime)
				{
					this.m_delayedExecutionsRequests.RemoveAt(num);
					delayedExecutionRequest.Action();
				}
				else
				{
					num++;
				}
			}
			int num2 = 0;
			int num3 = 0;
			foreach (ComponentPlayer componentPlayer in this.m_subsystemPlayers.ComponentPlayers)
			{
				if (componentPlayer.ComponentHealth.Health == 0f)
				{
					num3++;
				}
				else if (componentPlayer.ComponentSleep.SleepFactor == 1f)
				{
					num2++;
				}
			}
			if (num2 + num3 == this.m_subsystemPlayers.ComponentPlayers.Count && num2 >= 1)
			{
				this.FixedTimeStep = new float?(0.05f);
				this.m_subsystemUpdate.UpdatesPerFrame = 20;
			}
			else
			{
				this.FixedTimeStep = null;
				this.m_subsystemUpdate.UpdatesPerFrame = 1;
			}
			bool flag = true;
			foreach (ComponentPlayer componentPlayer2 in this.m_subsystemPlayers.ComponentPlayers)
			{
				if (!componentPlayer2.ComponentGui.IsGameMenuDialogVisible())
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				this.GameTimeFactor = 0f;
				return;
			}
			if (this.GameTimeFactor == 0f)
			{
				this.GameTimeFactor = 1f;
			}
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x000A0728 File Offset: 0x0009E928
		public void QueueGameTimeDelayedExecution(double gameTime, Action action)
		{
			this.m_delayedExecutionsRequests.Add(new SubsystemTime.DelayedExecutionRequest
			{
				GameTime = gameTime,
				Action = action
			});
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x000A075C File Offset: 0x0009E95C
		public bool PeriodicGameTimeEvent(double period, double offset)
		{
			double num = this.GameTime - offset;
			double num2 = MathUtils.Floor(num / period) * period;
			return num >= num2 && num - (double)this.GameTimeDelta < num2;
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x000A078F File Offset: 0x0009E98F
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemPlayers = base.Project.FindSubsystem<SubsystemPlayers>(true);
			this.m_subsystemUpdate = base.Project.FindSubsystem<SubsystemUpdate>(true);
		}

		// Token: 0x04000997 RID: 2455
		public const float MaxGameTimeDelta = 0.1f;

		// Token: 0x04000998 RID: 2456
		public double m_gameTime;

		// Token: 0x04000999 RID: 2457
		public float m_gameTimeDelta;

		// Token: 0x0400099A RID: 2458
		public float m_prevGameTimeDelta;

		// Token: 0x0400099B RID: 2459
		public float m_gameTimeFactor = 1f;

		// Token: 0x0400099C RID: 2460
		public List<SubsystemTime.DelayedExecutionRequest> m_delayedExecutionsRequests = new List<SubsystemTime.DelayedExecutionRequest>();

		// Token: 0x0400099D RID: 2461
		public SubsystemPlayers m_subsystemPlayers;

		// Token: 0x0400099E RID: 2462
		public SubsystemUpdate m_subsystemUpdate;

		// Token: 0x020005FB RID: 1531
		public struct DelayedExecutionRequest
		{
			// Token: 0x0400203B RID: 8251
			public double GameTime;

			// Token: 0x0400203C RID: 8252
			public Action Action;
		}
	}
}
