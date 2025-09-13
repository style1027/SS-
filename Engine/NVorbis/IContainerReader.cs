using System;

namespace NVorbis
{
	// Token: 0x02000006 RID: 6
	internal interface IContainerReader : IDisposable
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000048 RID: 72
		int[] StreamSerials { get; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000049 RID: 73
		bool CanSeek { get; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004A RID: 74
		long WasteBits { get; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004B RID: 75
		int PagesRead { get; }

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600004C RID: 76
		// (remove) Token: 0x0600004D RID: 77
		event EventHandler<NewStreamEventArgs> NewStream;

		// Token: 0x0600004E RID: 78
		bool Init();

		// Token: 0x0600004F RID: 79
		bool FindNextStream();

		// Token: 0x06000050 RID: 80
		int GetTotalPageCount();
	}
}
