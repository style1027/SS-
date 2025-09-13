using System;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game.NetWork;
using LiteNetLib;

namespace Game
{
	// Token: 0x0200031B RID: 795
	public static class PerformanceManager
	{
		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x000F46A1 File Offset: 0x000F28A1
		public static float? LongTermAverageFrameTime
		{
			get
			{
				return PerformanceManager.m_longTermAverageFrameTime;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06001A70 RID: 6768 RVA: 0x000F46A8 File Offset: 0x000F28A8
		public static float AverageFrameTime
		{
			get
			{
				return PerformanceManager.m_averageFrameTime.Value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x000F46B4 File Offset: 0x000F28B4
		public static float AverageCpuFrameTime
		{
			get
			{
				return PerformanceManager.m_averageCpuFrameTime.Value;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06001A72 RID: 6770 RVA: 0x000F46C0 File Offset: 0x000F28C0
		public static long TotalMemoryUsed
		{
			get
			{
				return PerformanceManager.m_totalMemoryUsed;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x000F46C7 File Offset: 0x000F28C7
		public static long TotalGpuMemoryUsed
		{
			get
			{
				return PerformanceManager.m_totalGpuMemoryUsed;
			}
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x000F46D0 File Offset: 0x000F28D0
		static PerformanceManager()
		{
			PerformanceManager.m_stateMachine.AddState("PreMeasure", delegate
			{
				PerformanceManager.m_totalGameTime = 0.0;
			}, delegate
			{
				if (GameManager.Project != null)
				{
					PerformanceManager.m_totalGameTime += (double)Time.FrameDuration;
					if (PerformanceManager.m_totalGameTime > 60.0)
					{
						PerformanceManager.m_stateMachine.TransitionTo("Measuring");
					}
				}
			}, null);
			PerformanceManager.m_stateMachine.AddState("Measuring", delegate
			{
				PerformanceManager.m_totalFrameTime = 0.0;
				PerformanceManager.m_totalCpuFrameTime = 0.0;
				PerformanceManager.m_frameCount = 0;
			}, delegate
			{
				if (GameManager.Project != null)
				{
					if (ScreensManager.CurrentScreen != null && ScreensManager.CurrentScreen.GetType() == typeof(GameScreen))
					{
						float lastFrameTime = Program.LastFrameTime;
						float lastCpuFrameTime = Program.LastCpuFrameTime;
						if (lastFrameTime > 0f && lastFrameTime < 1f && lastCpuFrameTime > 0f && lastCpuFrameTime < 1f)
						{
							PerformanceManager.m_totalFrameTime += (double)lastFrameTime;
							PerformanceManager.m_totalCpuFrameTime += (double)lastCpuFrameTime;
							PerformanceManager.m_frameCount++;
						}
						if (PerformanceManager.m_totalFrameTime > 180.0)
						{
							PerformanceManager.m_stateMachine.TransitionTo("PostMeasure");
							return;
						}
					}
				}
				else
				{
					PerformanceManager.m_stateMachine.TransitionTo("PreMeasure");
				}
			}, null);
			PerformanceManager.m_stateMachine.AddState("PostMeasure", delegate
			{
				if (PerformanceManager.m_frameCount > 0)
				{
					PerformanceManager.m_longTermAverageFrameTime = new float?((float)(PerformanceManager.m_totalFrameTime / (double)PerformanceManager.m_frameCount));
					float num = (float)((int)MathUtils.Round(MathUtils.Round(PerformanceManager.m_totalFrameTime / (double)PerformanceManager.m_frameCount / 0.004999999888241291) * 0.004999999888241291 * 1000.0));
					float num2 = (float)((int)MathUtils.Round(MathUtils.Round(PerformanceManager.m_totalCpuFrameTime / (double)PerformanceManager.m_frameCount / 0.004999999888241291) * 0.004999999888241291 * 1000.0));
					Log.Information(string.Format("PerformanceManager Measurement: frames={0}, avgFrameTime={1}ms, avgFrameCpuTime={2}ms", PerformanceManager.m_frameCount, num, num2));
				}
			}, delegate
			{
				if (GameManager.Project == null)
				{
					PerformanceManager.m_stateMachine.TransitionTo("PreMeasure");
				}
			}, null);
			PerformanceManager.m_stateMachine.TransitionTo("PreMeasure");
		}

		// Token: 0x06001A75 RID: 6773 RVA: 0x000F47B8 File Offset: 0x000F29B8
		public static void Update()
		{
			PerformanceManager.m_averageFrameTime.AddSample(Program.LastFrameTime);
			PerformanceManager.m_averageCpuFrameTime.AddSample(Program.LastCpuFrameTime);
			if (Time.PeriodicEvent(1.0, 0.0))
			{
				PerformanceManager.m_totalMemoryUsed = GC.GetTotalMemory(false);
				PerformanceManager.m_totalGpuMemoryUsed = Display.GetGpuMemoryUsage();
			}
			PerformanceManager.m_stateMachine.Update();
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x000F481C File Offset: 0x000F2A1C
		public static void Draw()
		{
			Vector2 scale = new Vector2(MathUtils.Round(MathUtils.Clamp(ScreensManager.RootWidget.GlobalScale, 1f, 4f)));
			Viewport viewport = Display.Viewport;
			if (SettingsManager.DisplayFpsCounter)
			{
				if (Time.PeriodicEvent(1.0, 0.0))
				{
					PerformanceManager.m_statsString = string.Format("CPUMEM {0:0}MB, GPUMEM {1:0}MB\nCPU {2:0}%, {3:0.0} FPS", new object[]
					{
						(float)PerformanceManager.TotalMemoryUsed / 1024f / 1024f,
						(float)PerformanceManager.TotalGpuMemoryUsed / 1024f / 1024f,
						PerformanceManager.AverageCpuFrameTime / PerformanceManager.AverageFrameTime * 100f,
						1f / PerformanceManager.AverageFrameTime
					});
					if (CommonLib.WorkType == WorkType.Client && CommonLib.Net.Server != null)
					{
						NetPeer p = CommonLib.Net.Server.Peer;
						if (p != null)
						{
							PerformanceManager.m_statsString += string.Format(", PL: {0}% Ping:{1}", p.Statistics.PacketLossPercent, p.Ping);
						}
					}
				}
				PerformanceManager.m_primitivesRenderer.FontBatch(BitmapFont.DebugFont, 0, null, null, null, SamplerState.PointClamp).QueueText(PerformanceManager.m_statsString, new Vector2(0f, 0f), 0f, Color.White, TextAnchor.Default, scale, Vector2.Zero, 0f);
			}
			if (SettingsManager.DisplayFpsRibbon)
			{
				float num = ((float)viewport.Width / scale.X > 480f) ? (scale.X * 2f) : scale.X;
				float num2 = (float)viewport.Height / -0.1f;
				float num3 = (float)(viewport.Height - 1);
				float s = 0.5f;
				int num4 = MathUtils.Max((int)((float)viewport.Width / num), 1);
				if (PerformanceManager.m_frameData == null || PerformanceManager.m_frameData.Length != num4)
				{
					PerformanceManager.m_frameData = new PerformanceManager.FrameData[num4];
					PerformanceManager.m_frameDataIndex = 0;
				}
				PerformanceManager.m_frameData[PerformanceManager.m_frameDataIndex] = new PerformanceManager.FrameData
				{
					CpuTime = Program.LastCpuFrameTime,
					TotalTime = Program.LastFrameTime
				};
				PerformanceManager.m_frameDataIndex = (PerformanceManager.m_frameDataIndex + 1) % PerformanceManager.m_frameData.Length;
				FlatBatch2D flatBatch2D = PerformanceManager.m_primitivesRenderer.FlatBatch(0, null, null, null);
				Color color = Color.Orange * s;
				Color color2 = Color.Red * s;
				for (int num5 = PerformanceManager.m_frameData.Length - 1; num5 >= 0; num5--)
				{
					int num6 = (num5 - PerformanceManager.m_frameData.Length + 1 + PerformanceManager.m_frameDataIndex + PerformanceManager.m_frameData.Length) % PerformanceManager.m_frameData.Length;
					PerformanceManager.FrameData frameData = PerformanceManager.m_frameData[num6];
					float x = (float)num5 * num;
					float x2 = (float)(num5 + 1) * num;
					flatBatch2D.QueueQuad(new Vector2(x, num3), new Vector2(x2, num3 + frameData.CpuTime * num2), 0f, color);
					flatBatch2D.QueueQuad(new Vector2(x, num3 + frameData.CpuTime * num2), new Vector2(x2, num3 + frameData.TotalTime * num2), 0f, color2);
				}
				flatBatch2D.QueueLine(new Vector2(0f, num3 + 0.016666668f * num2), new Vector2((float)viewport.Width, num3 + 0.016666668f * num2), 0f, Color.Green);
			}
			else
			{
				PerformanceManager.m_frameData = null;
			}
			PerformanceManager.m_primitivesRenderer.Flush(true, int.MaxValue);
		}

		// Token: 0x04001212 RID: 4626
		public static PrimitivesRenderer2D m_primitivesRenderer = new PrimitivesRenderer2D();

		// Token: 0x04001213 RID: 4627
		public static RunningAverage m_averageFrameTime = new RunningAverage(1f);

		// Token: 0x04001214 RID: 4628
		public static RunningAverage m_averageCpuFrameTime = new RunningAverage(1f);

		// Token: 0x04001215 RID: 4629
		public static float? m_longTermAverageFrameTime;

		// Token: 0x04001216 RID: 4630
		public static long m_totalMemoryUsed;

		// Token: 0x04001217 RID: 4631
		public static long m_totalGpuMemoryUsed;

		// Token: 0x04001218 RID: 4632
		public static StateMachine m_stateMachine = new StateMachine();

		// Token: 0x04001219 RID: 4633
		public static double m_totalGameTime;

		// Token: 0x0400121A RID: 4634
		public static double m_totalFrameTime;

		// Token: 0x0400121B RID: 4635
		public static double m_totalCpuFrameTime;

		// Token: 0x0400121C RID: 4636
		public static int m_frameCount;

		// Token: 0x0400121D RID: 4637
		public static string m_statsString = string.Empty;

		// Token: 0x0400121E RID: 4638
		public static PerformanceManager.FrameData[] m_frameData;

		// Token: 0x0400121F RID: 4639
		public static int m_frameDataIndex;

		// Token: 0x020006A6 RID: 1702
		public struct FrameData
		{
			// Token: 0x04002257 RID: 8791
			public float CpuTime;

			// Token: 0x04002258 RID: 8792
			public float TotalTime;
		}
	}
}
