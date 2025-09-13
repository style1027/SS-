using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Engine;

namespace Game
{
	// Token: 0x0200032B RID: 811
	public struct Profiler : IDisposable
	{
		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x000F9276 File Offset: 0x000F7476
		public static int MaxNameLength
		{
			get
			{
				return Profiler.m_maxNameLength;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x000F9280 File Offset: 0x000F7480
		public static ReadOnlyList<Profiler.Metric> Metrics
		{
			get
			{
				if (Profiler.m_sortNeeded)
				{
					Profiler.m_sortedMetrics.Sort((Profiler.Metric x, Profiler.Metric y) => string.CompareOrdinal(x.Name, y.Name));
					Profiler.m_sortNeeded = false;
				}
				return new ReadOnlyList<Profiler.Metric>(Profiler.m_sortedMetrics);
			}
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x000F92D0 File Offset: 0x000F74D0
		public Profiler(string name)
		{
			if (Profiler.Enabled)
			{
				if (!Profiler.m_metrics.TryGetValue(name, out this.m_metric))
				{
					this.m_metric = new Profiler.Metric
					{
						Name = name
					};
					Profiler.m_maxNameLength = MathUtils.Max(Profiler.m_maxNameLength, name.Length);
					Profiler.m_metrics.Add(name, this.m_metric);
					Profiler.m_sortedMetrics.Add(this.m_metric);
					Profiler.m_sortNeeded = true;
				}
				this.m_startTicks = Stopwatch.GetTimestamp();
				return;
			}
			this.m_startTicks = 0L;
			this.m_metric = null;
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x000F9360 File Offset: 0x000F7560
		public void Dispose()
		{
			if (this.m_metric != null)
			{
				long num = Stopwatch.GetTimestamp() - this.m_startTicks;
				this.m_metric.TotalTicks += num;
				this.m_metric.MaxTicks = MathUtils.Max(this.m_metric.MaxTicks, num);
				this.m_metric.HitCount++;
				this.m_metric = null;
				return;
			}
			throw new InvalidOperationException("Profiler.Dispose called without a matching constructor.");
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x000F93D8 File Offset: 0x000F75D8
		public static void Sample()
		{
			foreach (Profiler.Metric metric in Profiler.Metrics)
			{
				float sample = (float)metric.TotalTicks / (float)Stopwatch.Frequency;
				metric.AverageHitCount.AddSample((float)metric.HitCount);
				metric.AverageTime.AddSample(sample);
				metric.HitCount = 0;
				metric.TotalTicks = 0L;
				metric.MaxTicks = 0L;
			}
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x000F946C File Offset: 0x000F766C
		public static void ReportAverage(Profiler.Metric metric, StringBuilder text)
		{
			int num = Profiler.m_maxNameLength + 2;
			int length = text.Length;
			text.Append(metric.Name);
			text.Append('.', Math.Max(1, num - text.Length + length));
			text.AppendNumber(metric.AverageHitCount.Value, 2);
			text.Append("x");
			text.Append('.', Math.Max(1, num + 9 - text.Length + length));
			Profiler.FormatTimeSimple(text, metric.AverageTime.Value);
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x000F94FC File Offset: 0x000F76FC
		public static void ReportFrame(Profiler.Metric metric, StringBuilder text)
		{
			int num = Profiler.m_maxNameLength + 2;
			int length = text.Length;
			text.Append(metric.Name);
			text.Append('.', Math.Max(1, num - text.Length + length));
			Profiler.FormatTimeSimple(text, (float)metric.TotalTicks / (float)Stopwatch.Frequency);
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x000F9554 File Offset: 0x000F7754
		public static void ReportAverage(StringBuilder text)
		{
			foreach (Profiler.Metric metric in Profiler.Metrics)
			{
				Profiler.ReportAverage(metric, text);
				text.Append("\n");
			}
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x000F95B8 File Offset: 0x000F77B8
		public static void ReportFrame(StringBuilder text)
		{
			foreach (Profiler.Metric metric in Profiler.Metrics)
			{
				Profiler.ReportFrame(metric, text);
				text.Append("\n");
			}
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x000F961C File Offset: 0x000F781C
		public static void FormatTimeSimple(StringBuilder text, float time)
		{
			text.AppendNumber(time * 1000f, 3);
			text.Append("ms");
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x000F9638 File Offset: 0x000F7838
		public static void FormatTime(StringBuilder text, float time)
		{
			if (time >= 1f)
			{
				text.AppendNumber(time, 2);
				text.Append("s");
				return;
			}
			if (time >= 0.1f)
			{
				text.AppendNumber(time * 1000f, 0);
				text.Append("ms");
				return;
			}
			if (time >= 0.01f)
			{
				text.AppendNumber(time * 1000f, 1);
				text.Append("ms");
				return;
			}
			if (time >= 0.001f)
			{
				text.AppendNumber(time * 1000f, 2);
				text.Append("ms");
				return;
			}
			if (time >= 0.0001f)
			{
				text.AppendNumber(time * 1000000f, 0);
				text.Append("us");
				return;
			}
			if (time >= 1E-05f)
			{
				text.AppendNumber(time * 1000000f, 1);
				text.Append("us");
				return;
			}
			if (time >= 1E-06f)
			{
				text.AppendNumber(time * 1000000f, 2);
				text.Append("us");
				return;
			}
			if (time >= 1E-07f)
			{
				text.AppendNumber(time * 1E+09f, 0);
				text.Append("ns");
				return;
			}
			if (time >= 1E-08f)
			{
				text.AppendNumber(time * 1E+09f, 1);
				text.Append("ns");
				return;
			}
			text.AppendNumber(time * 1E+09f, 2);
			text.Append("ns");
		}

		// Token: 0x040012CD RID: 4813
		public static Dictionary<string, Profiler.Metric> m_metrics = new Dictionary<string, Profiler.Metric>();

		// Token: 0x040012CE RID: 4814
		public static List<Profiler.Metric> m_sortedMetrics = new List<Profiler.Metric>();

		// Token: 0x040012CF RID: 4815
		public static int m_maxNameLength;

		// Token: 0x040012D0 RID: 4816
		public static bool m_sortNeeded;

		// Token: 0x040012D1 RID: 4817
		public long m_startTicks;

		// Token: 0x040012D2 RID: 4818
		public Profiler.Metric m_metric;

		// Token: 0x040012D3 RID: 4819
		public static bool Enabled = true;

		// Token: 0x020006B9 RID: 1721
		public class Metric
		{
			// Token: 0x04002288 RID: 8840
			public string Name;

			// Token: 0x04002289 RID: 8841
			public int HitCount;

			// Token: 0x0400228A RID: 8842
			public long TotalTicks;

			// Token: 0x0400228B RID: 8843
			public long MaxTicks;

			// Token: 0x0400228C RID: 8844
			public readonly RunningAverage AverageHitCount = new RunningAverage(5f);

			// Token: 0x0400228D RID: 8845
			public readonly RunningAverage AverageTime = new RunningAverage(5f);
		}
	}
}
