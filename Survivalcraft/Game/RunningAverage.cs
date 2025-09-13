using System;
using System.Diagnostics;

namespace Game
{
	// Token: 0x0200033F RID: 831
	public class RunningAverage
	{
		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06001B64 RID: 7012 RVA: 0x000FC366 File Offset: 0x000FA566
		public float Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x000FC36E File Offset: 0x000FA56E
		public RunningAverage(float period)
		{
			this.m_period = (long)(period * (float)Stopwatch.Frequency);
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x000FC388 File Offset: 0x000FA588
		public void AddSample(float sample)
		{
			this.m_sumValues += sample;
			this.m_countValues++;
			long timestamp = Stopwatch.GetTimestamp();
			if (timestamp >= this.m_startTicks + this.m_period)
			{
				this.m_value = this.m_sumValues / (float)this.m_countValues;
				this.m_sumValues = 0f;
				this.m_countValues = 0;
				this.m_startTicks = timestamp;
			}
		}

		// Token: 0x04001335 RID: 4917
		public long m_startTicks;

		// Token: 0x04001336 RID: 4918
		public long m_period;

		// Token: 0x04001337 RID: 4919
		public float m_sumValues;

		// Token: 0x04001338 RID: 4920
		public int m_countValues;

		// Token: 0x04001339 RID: 4921
		public float m_value;
	}
}
