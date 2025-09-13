using System;

namespace MessagePack.Internal
{
	// Token: 0x02000053 RID: 83
	internal static class DateTimeConstants
	{
		// Token: 0x04000153 RID: 339
		internal const long BclSecondsAtUnixEpoch = 62135596800L;

		// Token: 0x04000154 RID: 340
		internal const int NanosecondsPerTick = 100;

		// Token: 0x04000155 RID: 341
		internal static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
	}
}
