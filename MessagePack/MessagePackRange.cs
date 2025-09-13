using System;

namespace MessagePack
{
	// Token: 0x0200001D RID: 29
	public static class MessagePackRange
	{
		// Token: 0x04000098 RID: 152
		public const int MinFixNegativeInt = -32;

		// Token: 0x04000099 RID: 153
		public const int MaxFixNegativeInt = -1;

		// Token: 0x0400009A RID: 154
		public const int MaxFixPositiveInt = 127;

		// Token: 0x0400009B RID: 155
		public const int MinFixStringLength = 0;

		// Token: 0x0400009C RID: 156
		public const int MaxFixStringLength = 31;

		// Token: 0x0400009D RID: 157
		public const int MaxFixMapCount = 15;

		// Token: 0x0400009E RID: 158
		public const int MaxFixArrayCount = 15;
	}
}
