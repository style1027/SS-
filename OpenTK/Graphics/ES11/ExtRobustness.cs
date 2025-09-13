using System;

namespace OpenTK.Graphics.ES11
{
	// Token: 0x02000A3F RID: 2623
	public enum ExtRobustness
	{
		// Token: 0x0400ABC7 RID: 43975
		NoError,
		// Token: 0x0400ABC8 RID: 43976
		LoseContextOnResetExt = 33362,
		// Token: 0x0400ABC9 RID: 43977
		GuiltyContextResetExt,
		// Token: 0x0400ABCA RID: 43978
		InnocentContextResetExt,
		// Token: 0x0400ABCB RID: 43979
		UnknownContextResetExt,
		// Token: 0x0400ABCC RID: 43980
		ResetNotificationStrategyExt,
		// Token: 0x0400ABCD RID: 43981
		NoResetNotificationExt = 33377,
		// Token: 0x0400ABCE RID: 43982
		ContextRobustAccessExt = 37107
	}
}
