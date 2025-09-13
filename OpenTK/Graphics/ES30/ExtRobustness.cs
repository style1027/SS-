using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x020007DC RID: 2012
	public enum ExtRobustness
	{
		// Token: 0x040083D8 RID: 33752
		NoError,
		// Token: 0x040083D9 RID: 33753
		LoseContextOnResetExt = 33362,
		// Token: 0x040083DA RID: 33754
		GuiltyContextResetExt,
		// Token: 0x040083DB RID: 33755
		InnocentContextResetExt,
		// Token: 0x040083DC RID: 33756
		UnknownContextResetExt,
		// Token: 0x040083DD RID: 33757
		ResetNotificationStrategyExt,
		// Token: 0x040083DE RID: 33758
		NoResetNotificationExt = 33377,
		// Token: 0x040083DF RID: 33759
		ContextRobustAccessExt = 37107
	}
}
