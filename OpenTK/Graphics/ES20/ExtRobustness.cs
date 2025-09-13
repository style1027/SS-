using System;

namespace OpenTK.Graphics.ES20
{
	// Token: 0x0200092D RID: 2349
	public enum ExtRobustness
	{
		// Token: 0x04009AF3 RID: 39667
		NoError,
		// Token: 0x04009AF4 RID: 39668
		LoseContextOnResetExt = 33362,
		// Token: 0x04009AF5 RID: 39669
		GuiltyContextResetExt,
		// Token: 0x04009AF6 RID: 39670
		InnocentContextResetExt,
		// Token: 0x04009AF7 RID: 39671
		UnknownContextResetExt,
		// Token: 0x04009AF8 RID: 39672
		ResetNotificationStrategyExt,
		// Token: 0x04009AF9 RID: 39673
		NoResetNotificationExt = 33377,
		// Token: 0x04009AFA RID: 39674
		ContextRobustAccessExt = 37107
	}
}
