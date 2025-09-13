using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Engine
{
	// Token: 0x0200009F RID: 159
	public static class Time
	{
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00026EDD File Offset: 0x000250DD
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x00026EE4 File Offset: 0x000250E4
		public static int FrameIndex { get; private set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00026EEC File Offset: 0x000250EC
		public static double RealTime
		{
			get
			{
				return (double)(Stopwatch.GetTimestamp() - Time.m_applicationStartTicks) / (double)Stopwatch.Frequency;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x00026F01 File Offset: 0x00025101
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x00026F08 File Offset: 0x00025108
		public static double PreviousFrameStartTime { get; private set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00026F10 File Offset: 0x00025110
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x00026F17 File Offset: 0x00025117
		public static double FrameStartTime { get; private set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x00026F1F File Offset: 0x0002511F
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x00026F26 File Offset: 0x00025126
		public static float PreviousFrameDuration { get; private set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x00026F2E File Offset: 0x0002512E
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x00026F35 File Offset: 0x00025135
		public static float FrameDuration { get; private set; }

		// Token: 0x0600071B RID: 1819 RVA: 0x00026F40 File Offset: 0x00025140
		public static bool PeriodicEvent(double period, double offset)
		{
			double num = Time.FrameStartTime - offset;
			double num2 = MathUtils.Floor(num / period) * period;
			bool flag = num >= num2;
			return flag && num - (double)Time.FrameDuration < num2;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00026F80 File Offset: 0x00025180
		public static void QueueTimeDelayedExecution(double time, Action action)
		{
			Time.m_delayedExecutionsRequests.Add(new Time.DelayedExecutionRequest
			{
				Time = time,
				FramesCount = -1,
				Action = action
			});
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00026FBC File Offset: 0x000251BC
		public static void QueueFrameCountDelayedExecution(int framesCount, Action action)
		{
			Time.m_delayedExecutionsRequests.Add(new Time.DelayedExecutionRequest
			{
				Time = -1.0,
				FramesCount = framesCount,
				Action = action
			});
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00027000 File Offset: 0x00025200
		internal static void BeforeFrame()
		{
			double realTime = Time.RealTime;
			Time.PreviousFrameDuration = Time.FrameDuration;
			Time.FrameDuration = (float)(realTime - Time.FrameStartTime);
			Time.PreviousFrameStartTime = Time.FrameStartTime;
			Time.FrameStartTime = realTime;
			int num = 0;
			while (num < Time.m_delayedExecutionsRequests.Count)
			{
				Time.DelayedExecutionRequest delayedExecutionRequest = Time.m_delayedExecutionsRequests[num];
				bool flag = (delayedExecutionRequest.Time >= 0.0 && Time.FrameStartTime >= delayedExecutionRequest.Time) || (delayedExecutionRequest.FramesCount >= 0 && Time.FrameIndex >= delayedExecutionRequest.FramesCount);
				if (flag)
				{
					Time.m_delayedExecutionsRequests.RemoveAt(num);
					delayedExecutionRequest.Action();
				}
				else
				{
					num++;
				}
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x000270CA File Offset: 0x000252CA
		internal static void AfterFrame()
		{
			Time.FrameIndex++;
		}

		// Token: 0x0400037D RID: 893
		private static long m_applicationStartTicks = Stopwatch.GetTimestamp();

		// Token: 0x0400037E RID: 894
		private static List<Time.DelayedExecutionRequest> m_delayedExecutionsRequests = new List<Time.DelayedExecutionRequest>();

		// Token: 0x0200017A RID: 378
		private struct DelayedExecutionRequest
		{
			// Token: 0x040006A1 RID: 1697
			public double Time;

			// Token: 0x040006A2 RID: 1698
			public int FramesCount;

			// Token: 0x040006A3 RID: 1699
			public Action Action;
		}
	}
}
