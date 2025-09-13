using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000BA4 RID: 2980
	internal struct TerminalState
	{
		// Token: 0x0400B958 RID: 47448
		public InputFlags InputMode;

		// Token: 0x0400B959 RID: 47449
		public OutputFlags OutputMode;

		// Token: 0x0400B95A RID: 47450
		public ControlFlags ControlMode;

		// Token: 0x0400B95B RID: 47451
		public LocalFlags LocalMode;

		// Token: 0x0400B95C RID: 47452
		public byte LineDiscipline;

		// Token: 0x0400B95D RID: 47453
		public ControlCharacters ControlCharacters;

		// Token: 0x0400B95E RID: 47454
		public int InputSpeed;

		// Token: 0x0400B95F RID: 47455
		public int OutputSpeed;
	}
}
