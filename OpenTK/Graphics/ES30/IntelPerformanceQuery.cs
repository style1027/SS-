using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x02000820 RID: 2080
	public enum IntelPerformanceQuery
	{
		// Token: 0x040087F5 RID: 34805
		PerfquerySingleContextIntel,
		// Token: 0x040087F6 RID: 34806
		PerfqueryGlobalContextIntel,
		// Token: 0x040087F7 RID: 34807
		PerfqueryDonotFlushIntel = 33785,
		// Token: 0x040087F8 RID: 34808
		PerfqueryFlushIntel,
		// Token: 0x040087F9 RID: 34809
		PerfqueryWaitIntel,
		// Token: 0x040087FA RID: 34810
		PerfqueryCounterEventIntel = 38128,
		// Token: 0x040087FB RID: 34811
		PerfqueryCounterDurationNormIntel,
		// Token: 0x040087FC RID: 34812
		PerfqueryCounterDurationRawIntel,
		// Token: 0x040087FD RID: 34813
		PerfqueryCounterThroughputIntel,
		// Token: 0x040087FE RID: 34814
		PerfqueryCounterRawIntel,
		// Token: 0x040087FF RID: 34815
		PerfqueryCounterTimestampIntel,
		// Token: 0x04008800 RID: 34816
		PerfqueryCounterDataUint32Intel = 38136,
		// Token: 0x04008801 RID: 34817
		PerfqueryCounterDataUint64Intel,
		// Token: 0x04008802 RID: 34818
		PerfqueryCounterDataFloatIntel,
		// Token: 0x04008803 RID: 34819
		PerfqueryCounterDataDoubleIntel,
		// Token: 0x04008804 RID: 34820
		PerfqueryCounterDataBool32Intel,
		// Token: 0x04008805 RID: 34821
		PerfqueryQueryNameLengthMaxIntel,
		// Token: 0x04008806 RID: 34822
		PerfqueryCounterNameLengthMaxIntel,
		// Token: 0x04008807 RID: 34823
		PerfqueryCounterDescLengthMaxIntel,
		// Token: 0x04008808 RID: 34824
		PerfqueryGpaExtendedCountersIntel
	}
}
