using System;

namespace OpenTK.Graphics.ES20
{
	// Token: 0x0200096F RID: 2415
	public enum IntelPerformanceQuery
	{
		// Token: 0x04009E83 RID: 40579
		PerfquerySingleContextIntel,
		// Token: 0x04009E84 RID: 40580
		PerfqueryGlobalContextIntel,
		// Token: 0x04009E85 RID: 40581
		PerfqueryDonotFlushIntel = 33785,
		// Token: 0x04009E86 RID: 40582
		PerfqueryFlushIntel,
		// Token: 0x04009E87 RID: 40583
		PerfqueryWaitIntel,
		// Token: 0x04009E88 RID: 40584
		PerfqueryCounterEventIntel = 38128,
		// Token: 0x04009E89 RID: 40585
		PerfqueryCounterDurationNormIntel,
		// Token: 0x04009E8A RID: 40586
		PerfqueryCounterDurationRawIntel,
		// Token: 0x04009E8B RID: 40587
		PerfqueryCounterThroughputIntel,
		// Token: 0x04009E8C RID: 40588
		PerfqueryCounterRawIntel,
		// Token: 0x04009E8D RID: 40589
		PerfqueryCounterTimestampIntel,
		// Token: 0x04009E8E RID: 40590
		PerfqueryCounterDataUint32Intel = 38136,
		// Token: 0x04009E8F RID: 40591
		PerfqueryCounterDataUint64Intel,
		// Token: 0x04009E90 RID: 40592
		PerfqueryCounterDataFloatIntel,
		// Token: 0x04009E91 RID: 40593
		PerfqueryCounterDataDoubleIntel,
		// Token: 0x04009E92 RID: 40594
		PerfqueryCounterDataBool32Intel,
		// Token: 0x04009E93 RID: 40595
		PerfqueryQueryNameLengthMaxIntel,
		// Token: 0x04009E94 RID: 40596
		PerfqueryCounterNameLengthMaxIntel,
		// Token: 0x04009E95 RID: 40597
		PerfqueryCounterDescLengthMaxIntel,
		// Token: 0x04009E96 RID: 40598
		PerfqueryGpaExtendedCountersIntel
	}
}
