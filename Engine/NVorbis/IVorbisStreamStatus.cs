using System;

namespace NVorbis
{
	// Token: 0x02000008 RID: 8
	internal interface IVorbisStreamStatus
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600005D RID: 93
		int EffectiveBitRate { get; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600005E RID: 94
		int InstantBitRate { get; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005F RID: 95
		TimeSpan PageLatency { get; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000060 RID: 96
		TimeSpan PacketLatency { get; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000061 RID: 97
		TimeSpan SecondLatency { get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000062 RID: 98
		long OverheadBits { get; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000063 RID: 99
		long AudioBits { get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000064 RID: 100
		int PagesRead { get; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000065 RID: 101
		int TotalPages { get; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000066 RID: 102
		bool Clipped { get; }

		// Token: 0x06000067 RID: 103
		void ResetStats();
	}
}
