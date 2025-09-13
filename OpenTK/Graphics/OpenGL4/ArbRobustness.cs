using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x02000636 RID: 1590
	public enum ArbRobustness
	{
		// Token: 0x04006199 RID: 24985
		NoError,
		// Token: 0x0400619A RID: 24986
		ContextFlagRobustAccessBitArb = 4,
		// Token: 0x0400619B RID: 24987
		LoseContextOnResetArb = 33362,
		// Token: 0x0400619C RID: 24988
		GuiltyContextResetArb,
		// Token: 0x0400619D RID: 24989
		InnocentContextResetArb,
		// Token: 0x0400619E RID: 24990
		UnknownContextResetArb,
		// Token: 0x0400619F RID: 24991
		ResetNotificationStrategyArb,
		// Token: 0x040061A0 RID: 24992
		NoResetNotificationArb = 33377
	}
}
