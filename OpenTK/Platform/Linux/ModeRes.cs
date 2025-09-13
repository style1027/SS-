using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B73 RID: 2931
	internal struct ModeRes
	{
		// Token: 0x0400B831 RID: 47153
		public int count_fbs;

		// Token: 0x0400B832 RID: 47154
		public unsafe int* fbs;

		// Token: 0x0400B833 RID: 47155
		public int count_crtcs;

		// Token: 0x0400B834 RID: 47156
		public unsafe int* crtcs;

		// Token: 0x0400B835 RID: 47157
		public int count_connectors;

		// Token: 0x0400B836 RID: 47158
		public unsafe int* connectors;

		// Token: 0x0400B837 RID: 47159
		public int count_encoders;

		// Token: 0x0400B838 RID: 47160
		public unsafe int* encoders;

		// Token: 0x0400B839 RID: 47161
		public int min_width;

		// Token: 0x0400B83A RID: 47162
		public int max_width;

		// Token: 0x0400B83B RID: 47163
		public int min_height;

		// Token: 0x0400B83C RID: 47164
		public int max_height;
	}
}
