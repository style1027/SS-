using System;
using System.Threading;

namespace LiteNetLib
{
	// Token: 0x02000026 RID: 38
	public sealed class NetStatistics
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600011F RID: 287 RVA: 0x000086F4 File Offset: 0x000068F4
		public long PacketsSent
		{
			get
			{
				return Interlocked.Read(ref this._packetsSent);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00008714 File Offset: 0x00006914
		public long PacketsReceived
		{
			get
			{
				return Interlocked.Read(ref this._packetsReceived);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00008734 File Offset: 0x00006934
		public long BytesSent
		{
			get
			{
				return Interlocked.Read(ref this._bytesSent);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00008754 File Offset: 0x00006954
		public long BytesReceived
		{
			get
			{
				return Interlocked.Read(ref this._bytesReceived);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00008774 File Offset: 0x00006974
		public long PacketLoss
		{
			get
			{
				return Interlocked.Read(ref this._packetLoss);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00008794 File Offset: 0x00006994
		public long PacketLossPercent
		{
			get
			{
				long sent = this.PacketsSent;
				long loss = this.PacketLoss;
				return (sent == 0L) ? 0L : (loss * 100L / sent);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000087C4 File Offset: 0x000069C4
		public void Reset()
		{
			Interlocked.Exchange(ref this._packetsSent, 0L);
			Interlocked.Exchange(ref this._packetsReceived, 0L);
			Interlocked.Exchange(ref this._bytesSent, 0L);
			Interlocked.Exchange(ref this._bytesReceived, 0L);
			Interlocked.Exchange(ref this._packetLoss, 0L);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00008818 File Offset: 0x00006A18
		public void IncrementPacketsSent()
		{
			Interlocked.Increment(ref this._packetsSent);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00008827 File Offset: 0x00006A27
		public void IncrementPacketsReceived()
		{
			Interlocked.Increment(ref this._packetsReceived);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00008836 File Offset: 0x00006A36
		public void AddBytesSent(long bytesSent)
		{
			Interlocked.Add(ref this._bytesSent, bytesSent);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00008846 File Offset: 0x00006A46
		public void AddBytesReceived(long bytesReceived)
		{
			Interlocked.Add(ref this._bytesReceived, bytesReceived);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00008856 File Offset: 0x00006A56
		public void IncrementPacketLoss()
		{
			Interlocked.Increment(ref this._packetLoss);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00008865 File Offset: 0x00006A65
		public void AddPacketLoss(long packetLoss)
		{
			Interlocked.Add(ref this._packetLoss, packetLoss);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00008878 File Offset: 0x00006A78
		public override string ToString()
		{
			return string.Format("BytesReceived: {0}\nPacketsReceived: {1}\nBytesSent: {2}\nPacketsSent: {3}\nPacketLoss: {4}\nPacketLossPercent: {5}\n", new object[]
			{
				this.BytesReceived,
				this.PacketsReceived,
				this.BytesSent,
				this.PacketsSent,
				this.PacketLoss,
				this.PacketLossPercent
			});
		}

		// Token: 0x0400010D RID: 269
		private long _packetsSent;

		// Token: 0x0400010E RID: 270
		private long _packetsReceived;

		// Token: 0x0400010F RID: 271
		private long _bytesSent;

		// Token: 0x04000110 RID: 272
		private long _bytesReceived;

		// Token: 0x04000111 RID: 273
		private long _packetLoss;
	}
}
