using System;
using System.IO;

namespace Engine.Media
{
	// Token: 0x0200010B RID: 267
	public abstract class StreamingSource : IDisposable
	{
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000A12 RID: 2578
		public abstract int ChannelsCount { get; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000A13 RID: 2579
		public abstract int SamplingFrequency { get; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x0003347B File Offset: 0x0003167B
		// (set) Token: 0x06000A15 RID: 2581 RVA: 0x00033483 File Offset: 0x00031683
		public virtual long Position { get; set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000A16 RID: 2582
		public abstract long BytesCount { get; }

		// Token: 0x06000A17 RID: 2583 RVA: 0x0003348C File Offset: 0x0003168C
		public virtual void Dispose()
		{
		}

		// Token: 0x06000A18 RID: 2584
		public abstract int Read(byte[] buffer, int offset, int count);

		// Token: 0x06000A19 RID: 2585
		public abstract StreamingSource Duplicate();

		// Token: 0x06000A1A RID: 2586 RVA: 0x00033490 File Offset: 0x00031690
		public void CopyTo(Stream stream)
		{
			byte[] array = new byte[4096];
			int num;
			do
			{
				num = this.Read(array, 0, array.Length);
				stream.Write(array, 0, num);
			}
			while (num >= array.Length);
		}
	}
}
