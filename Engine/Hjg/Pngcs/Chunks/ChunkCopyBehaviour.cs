using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200003A RID: 58
	internal class ChunkCopyBehaviour
	{
		// Token: 0x04000164 RID: 356
		public static readonly int COPY_NONE = 0;

		// Token: 0x04000165 RID: 357
		public static readonly int COPY_PALETTE = 1;

		// Token: 0x04000166 RID: 358
		public static readonly int COPY_ALL_SAFE = 4;

		// Token: 0x04000167 RID: 359
		public static readonly int COPY_ALL = 8;

		// Token: 0x04000168 RID: 360
		public static readonly int COPY_PHYS = 16;

		// Token: 0x04000169 RID: 361
		public static readonly int COPY_TEXTUAL = 32;

		// Token: 0x0400016A RID: 362
		public static readonly int COPY_TRANSPARENCY = 64;

		// Token: 0x0400016B RID: 363
		public static readonly int COPY_UNKNOWN = 128;

		// Token: 0x0400016C RID: 364
		public static readonly int COPY_ALMOSTALL = 256;
	}
}
