using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B49 RID: 2889
	internal enum CGError
	{
		// Token: 0x0400B719 RID: 46873
		Success,
		// Token: 0x0400B71A RID: 46874
		Failure = 1000,
		// Token: 0x0400B71B RID: 46875
		IllegalArgument,
		// Token: 0x0400B71C RID: 46876
		InvalidConnection,
		// Token: 0x0400B71D RID: 46877
		InvalidContext,
		// Token: 0x0400B71E RID: 46878
		CannotComplete,
		// Token: 0x0400B71F RID: 46879
		NotImplemented = 1006,
		// Token: 0x0400B720 RID: 46880
		RangeCheck,
		// Token: 0x0400B721 RID: 46881
		TypeCheck,
		// Token: 0x0400B722 RID: 46882
		InvalidOperation = 1010,
		// Token: 0x0400B723 RID: 46883
		NoneAvailable
	}
}
