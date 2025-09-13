using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B6F RID: 2927
	internal struct ModeCrtc
	{
		// Token: 0x0400B813 RID: 47123
		public int crtc_id;

		// Token: 0x0400B814 RID: 47124
		public int buffer_id;

		// Token: 0x0400B815 RID: 47125
		public int x;

		// Token: 0x0400B816 RID: 47126
		public int y;

		// Token: 0x0400B817 RID: 47127
		public int width;

		// Token: 0x0400B818 RID: 47128
		public int height;

		// Token: 0x0400B819 RID: 47129
		public int mode_valid;

		// Token: 0x0400B81A RID: 47130
		public ModeInfo mode;

		// Token: 0x0400B81B RID: 47131
		public int gamma_size;
	}
}
