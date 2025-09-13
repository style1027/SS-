using System;
using Engine;

namespace Game
{
	// Token: 0x0200014C RID: 332
	public static class IntervalUtils
	{
		// Token: 0x06000672 RID: 1650 RVA: 0x00025E30 File Offset: 0x00024030
		public static float Normalize(float t)
		{
			return t - MathUtils.Floor(t);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00025E3A File Offset: 0x0002403A
		public static float Add(float t, float interval)
		{
			return IntervalUtils.Normalize(t + interval);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00025E44 File Offset: 0x00024044
		public static float Interval(float t1, float t2)
		{
			return IntervalUtils.Normalize(t2 - t1);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00025E4E File Offset: 0x0002404E
		public static float Distance(float t1, float t2)
		{
			return MathUtils.Min(IntervalUtils.Interval(t1, t2), IntervalUtils.Interval(t2, t1));
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00025E63 File Offset: 0x00024063
		public static float Midpoint(float t1, float t2, float factor = 0.5f)
		{
			return IntervalUtils.Add(t1, IntervalUtils.Interval(t1, t2) * factor);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00025E74 File Offset: 0x00024074
		public static bool IsBetween(float t, float t1, float t2)
		{
			return IntervalUtils.Interval(t1, t) < IntervalUtils.Interval(t1, t2);
		}
	}
}
