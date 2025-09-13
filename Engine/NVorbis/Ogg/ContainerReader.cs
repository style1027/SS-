using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace NVorbis.Ogg
{
	// Token: 0x02000017 RID: 23
	internal class ContainerReader : IContainerReader, IDisposable
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000104 RID: 260 RVA: 0x0000836F File Offset: 0x0000656F
		public int[] StreamSerials
		{
			get
			{
				return this._packetReaders.Keys.ToArray<int>();
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00008381 File Offset: 0x00006581
		public int PagesRead
		{
			get
			{
				return this._pageCount;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00008389 File Offset: 0x00006589
		public bool CanSeek
		{
			get
			{
				return this._stream.CanSeek;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00008396 File Offset: 0x00006596
		public long WasteBits
		{
			get
			{
				return this._wasteBits;
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000108 RID: 264 RVA: 0x000083A0 File Offset: 0x000065A0
		// (remove) Token: 0x06000109 RID: 265 RVA: 0x000083D8 File Offset: 0x000065D8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<NewStreamEventArgs> NewStream;

		// Token: 0x0600010A RID: 266 RVA: 0x00008410 File Offset: 0x00006610
		public ContainerReader(Stream stream, bool closeOnDispose)
		{
			this._packetReaders = new Dictionary<int, PacketReader>();
			this._disposedStreamSerials = new List<int>();
			BufferedReadStream stream2;
			if ((stream2 = (stream as BufferedReadStream)) == null)
			{
				(stream2 = new BufferedReadStream(stream)).CloseBaseStream = closeOnDispose;
			}
			this._stream = stream2;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00008474 File Offset: 0x00006674
		public bool Init()
		{
			this._stream.TakeLock();
			bool result;
			try
			{
				result = (this.GatherNextPage() != -1);
			}
			finally
			{
				this._stream.ReleaseLock();
			}
			return result;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000084C0 File Offset: 0x000066C0
		public void Dispose()
		{
			int[] streamSerials = this.StreamSerials;
			foreach (int key in streamSerials)
			{
				this._packetReaders[key].Dispose();
			}
			this._nextPageOffset = 0L;
			this._containerBits = 0L;
			this._wasteBits = 0L;
			this._stream.Dispose();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00008524 File Offset: 0x00006724
		public IPacketProvider GetStream(int streamSerial)
		{
			PacketReader value;
			bool flag = !this._packetReaders.TryGetValue(streamSerial, out value);
			if (flag)
			{
				throw new ArgumentOutOfRangeException("streamSerial");
			}
			return value;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00008558 File Offset: 0x00006758
		public bool FindNextStream()
		{
			bool flag = !this.CanSeek;
			if (flag)
			{
				throw new InvalidOperationException();
			}
			int count = this._packetReaders.Count;
			while (this._packetReaders.Count == count)
			{
				this._stream.TakeLock();
				try
				{
					bool flag2 = this.GatherNextPage() == -1;
					if (flag2)
					{
						break;
					}
				}
				finally
				{
					this._stream.ReleaseLock();
				}
			}
			return count > this._packetReaders.Count;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000085F0 File Offset: 0x000067F0
		public int GetTotalPageCount()
		{
			bool flag = !this.CanSeek;
			if (flag)
			{
				throw new InvalidOperationException();
			}
			for (;;)
			{
				this._stream.TakeLock();
				try
				{
					bool flag2 = this.GatherNextPage() == -1;
					if (flag2)
					{
						break;
					}
				}
				finally
				{
					this._stream.ReleaseLock();
				}
			}
			return this._pageCount;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00008664 File Offset: 0x00006864
		private ContainerReader.PageHeader ReadPageHeader(long position)
		{
			this._stream.Seek(position, SeekOrigin.Begin);
			bool flag = this._stream.Read(this._readBuffer, 0, 27) != 27;
			ContainerReader.PageHeader result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2 = this._readBuffer[0] != 79 || this._readBuffer[1] != 103 || this._readBuffer[2] != 103 || this._readBuffer[3] != 83;
				if (flag2)
				{
					result = null;
				}
				else
				{
					bool flag3 = this._readBuffer[4] > 0;
					if (flag3)
					{
						result = null;
					}
					else
					{
						ContainerReader.PageHeader pageHeader = new ContainerReader.PageHeader();
						pageHeader.Flags = (PageFlags)this._readBuffer[5];
						long num = (long)BitConverter.ToInt32(this._readBuffer, 6);
						long num2 = (long)BitConverter.ToInt32(this._readBuffer, 10);
						pageHeader.GranulePosition = num + (num2 << 32);
						pageHeader.StreamSerial = BitConverter.ToInt32(this._readBuffer, 14);
						pageHeader.SequenceNumber = BitConverter.ToInt32(this._readBuffer, 18);
						uint checkCrc = BitConverter.ToUInt32(this._readBuffer, 22);
						this._crc.Reset();
						for (int i = 0; i < 22; i++)
						{
							this._crc.Update((int)this._readBuffer[i]);
						}
						this._crc.Update(0);
						this._crc.Update(0);
						this._crc.Update(0);
						this._crc.Update(0);
						this._crc.Update((int)this._readBuffer[26]);
						int num3 = (int)this._readBuffer[26];
						bool flag4 = this._stream.Read(this._readBuffer, 0, num3) != num3;
						if (flag4)
						{
							result = null;
						}
						else
						{
							List<int> list = new List<int>(num3);
							int num4 = 0;
							int num5 = 0;
							for (int j = 0; j < num3; j++)
							{
								byte b = this._readBuffer[j];
								this._crc.Update((int)b);
								bool flag5 = num5 == list.Count;
								if (flag5)
								{
									list.Add(0);
								}
								List<int> list2 = list;
								int index = num5;
								list2[index] += (int)b;
								bool flag6 = b < byte.MaxValue;
								if (flag6)
								{
									num5++;
									pageHeader.LastPacketContinues = false;
								}
								else
								{
									pageHeader.LastPacketContinues = true;
								}
								num4 += (int)b;
							}
							pageHeader.PacketSizes = list.ToArray();
							pageHeader.DataOffset = position + 27L + (long)num3;
							bool flag7 = this._stream.Read(this._readBuffer, 0, num4) != num4;
							if (flag7)
							{
								result = null;
							}
							else
							{
								for (int k = 0; k < num4; k++)
								{
									this._crc.Update((int)this._readBuffer[k]);
								}
								bool flag8 = this._crc.Test(checkCrc);
								if (flag8)
								{
									this._containerBits += (long)(8 * (27 + num3));
									this._pageCount++;
									result = pageHeader;
								}
								else
								{
									result = null;
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000089A0 File Offset: 0x00006BA0
		private ContainerReader.PageHeader FindNextPageHeader()
		{
			long num = this._nextPageOffset;
			bool isResync = false;
			ContainerReader.PageHeader pageHeader;
			while ((pageHeader = this.ReadPageHeader(num)) == null)
			{
				isResync = true;
				this._wasteBits += 8L;
				num = (this._stream.Position = num + 1L);
				int num2 = 0;
				do
				{
					int num3 = this._stream.ReadByte();
					int num4 = num3;
					if (num4 == -1)
					{
						goto IL_AA;
					}
					if (num4 == 79)
					{
						bool flag = this._stream.ReadByte() == 103 && this._stream.ReadByte() == 103 && this._stream.ReadByte() == 83;
						if (flag)
						{
							goto Block_5;
						}
						this._stream.Seek(-3L, SeekOrigin.Current);
					}
					this._wasteBits += 8L;
				}
				while (++num2 < 65536);
				IL_DB:
				bool flag2 = num2 == 65536;
				if (flag2)
				{
					return null;
				}
				continue;
				Block_5:
				num += (long)num2;
				goto IL_DB;
				IL_AA:
				return null;
			}
			pageHeader.IsResync = isResync;
			this._nextPageOffset = pageHeader.DataOffset;
			for (int i = 0; i < pageHeader.PacketSizes.Length; i++)
			{
				this._nextPageOffset += (long)pageHeader.PacketSizes[i];
			}
			return pageHeader;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00008B04 File Offset: 0x00006D04
		private bool AddPage(ContainerReader.PageHeader hdr)
		{
			PacketReader value;
			bool flag = !this._packetReaders.TryGetValue(hdr.StreamSerial, out value);
			if (flag)
			{
				value = new PacketReader(this, hdr.StreamSerial);
			}
			value.ContainerBits += this._containerBits;
			this._containerBits = 0L;
			bool isContinued = hdr.PacketSizes.Length == 1 && hdr.PacketSizes[0] == 65025 && hdr.LastPacketContinues;
			bool isContinuation = (hdr.Flags & PageFlags.ContinuesPacket) == PageFlags.ContinuesPacket;
			bool isEndOfStream = false;
			bool isResync = hdr.IsResync;
			long num = hdr.DataOffset;
			int num2 = hdr.PacketSizes.Length;
			int[] packetSizes = hdr.PacketSizes;
			foreach (int num3 in packetSizes)
			{
				Packet packet = new Packet(this, num, num3)
				{
					PageGranulePosition = hdr.GranulePosition,
					IsEndOfStream = isEndOfStream,
					PageSequenceNumber = hdr.SequenceNumber,
					IsContinued = isContinued,
					IsContinuation = isContinuation,
					IsResync = isResync
				};
				value.AddPacket(packet);
				num += (long)num3;
				isContinuation = false;
				isResync = false;
				bool flag2 = --num2 == 1;
				if (flag2)
				{
					isContinued = hdr.LastPacketContinues;
					isEndOfStream = ((hdr.Flags & PageFlags.EndOfStream) == PageFlags.EndOfStream);
				}
			}
			bool flag3 = !this._packetReaders.ContainsKey(hdr.StreamSerial);
			bool result;
			if (flag3)
			{
				this._packetReaders.Add(hdr.StreamSerial, value);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00008C90 File Offset: 0x00006E90
		private int GatherNextPage()
		{
			ContainerReader.PageHeader pageHeader;
			for (;;)
			{
				pageHeader = this.FindNextPageHeader();
				bool flag = pageHeader == null;
				if (flag)
				{
					break;
				}
				bool flag2 = !this._disposedStreamSerials.Contains(pageHeader.StreamSerial);
				if (flag2)
				{
					bool flag3 = !this.AddPage(pageHeader);
					if (flag3)
					{
						goto Block_3;
					}
					EventHandler<NewStreamEventArgs> newStream = this.NewStream;
					bool flag4 = newStream == null;
					if (flag4)
					{
						goto Block_4;
					}
					NewStreamEventArgs newStreamEventArgs = new NewStreamEventArgs(this._packetReaders[pageHeader.StreamSerial]);
					newStream(this, newStreamEventArgs);
					bool flag5 = !newStreamEventArgs.IgnoreStream;
					if (flag5)
					{
						goto Block_5;
					}
					this._packetReaders[pageHeader.StreamSerial].Dispose();
				}
			}
			return -1;
			Block_3:
			Block_4:
			Block_5:
			return pageHeader.StreamSerial;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00008D5E File Offset: 0x00006F5E
		internal void DisposePacketReader(PacketReader packetReader)
		{
			this._disposedStreamSerials.Add(packetReader.StreamSerial);
			this._packetReaders.Remove(packetReader.StreamSerial);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00008D88 File Offset: 0x00006F88
		internal int PacketReadByte(long offset)
		{
			this._stream.TakeLock();
			int result;
			try
			{
				this._stream.Position = offset;
				result = this._stream.ReadByte();
			}
			finally
			{
				this._stream.ReleaseLock();
			}
			return result;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00008DE0 File Offset: 0x00006FE0
		internal void PacketDiscardThrough(long offset)
		{
			this._stream.TakeLock();
			try
			{
				this._stream.DiscardThrough(offset);
			}
			finally
			{
				this._stream.ReleaseLock();
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00008E2C File Offset: 0x0000702C
		internal void GatherNextPage(int streamSerial)
		{
			bool flag = !this._packetReaders.ContainsKey(streamSerial);
			if (flag)
			{
				throw new ArgumentOutOfRangeException("streamSerial");
			}
			int num;
			do
			{
				this._stream.TakeLock();
				try
				{
					bool hasEndOfStream = this._packetReaders[streamSerial].HasEndOfStream;
					if (hasEndOfStream)
					{
						break;
					}
					num = this.GatherNextPage();
					bool flag2 = num == -1;
					if (flag2)
					{
						foreach (KeyValuePair<int, PacketReader> packetReader in this._packetReaders)
						{
							bool flag3 = !packetReader.Value.HasEndOfStream;
							if (flag3)
							{
								packetReader.Value.SetEndOfStream();
							}
						}
						break;
					}
				}
				finally
				{
					this._stream.ReleaseLock();
				}
			}
			while (num != streamSerial);
		}

		// Token: 0x0400008D RID: 141
		private Crc _crc = new Crc();

		// Token: 0x0400008E RID: 142
		private BufferedReadStream _stream;

		// Token: 0x0400008F RID: 143
		private Dictionary<int, PacketReader> _packetReaders;

		// Token: 0x04000090 RID: 144
		private List<int> _disposedStreamSerials;

		// Token: 0x04000091 RID: 145
		private long _nextPageOffset;

		// Token: 0x04000092 RID: 146
		private int _pageCount;

		// Token: 0x04000093 RID: 147
		private byte[] _readBuffer = new byte[65025];

		// Token: 0x04000094 RID: 148
		private long _containerBits;

		// Token: 0x04000095 RID: 149
		private long _wasteBits;

		// Token: 0x02000168 RID: 360
		private class PageHeader
		{
			// Token: 0x170001B9 RID: 441
			// (get) Token: 0x06000CFF RID: 3327 RVA: 0x00040F01 File Offset: 0x0003F101
			// (set) Token: 0x06000D00 RID: 3328 RVA: 0x00040F09 File Offset: 0x0003F109
			public int StreamSerial { get; set; }

			// Token: 0x170001BA RID: 442
			// (get) Token: 0x06000D01 RID: 3329 RVA: 0x00040F12 File Offset: 0x0003F112
			// (set) Token: 0x06000D02 RID: 3330 RVA: 0x00040F1A File Offset: 0x0003F11A
			public PageFlags Flags { get; set; }

			// Token: 0x170001BB RID: 443
			// (get) Token: 0x06000D03 RID: 3331 RVA: 0x00040F23 File Offset: 0x0003F123
			// (set) Token: 0x06000D04 RID: 3332 RVA: 0x00040F2B File Offset: 0x0003F12B
			public long GranulePosition { get; set; }

			// Token: 0x170001BC RID: 444
			// (get) Token: 0x06000D05 RID: 3333 RVA: 0x00040F34 File Offset: 0x0003F134
			// (set) Token: 0x06000D06 RID: 3334 RVA: 0x00040F3C File Offset: 0x0003F13C
			public int SequenceNumber { get; set; }

			// Token: 0x170001BD RID: 445
			// (get) Token: 0x06000D07 RID: 3335 RVA: 0x00040F45 File Offset: 0x0003F145
			// (set) Token: 0x06000D08 RID: 3336 RVA: 0x00040F4D File Offset: 0x0003F14D
			public long DataOffset { get; set; }

			// Token: 0x170001BE RID: 446
			// (get) Token: 0x06000D09 RID: 3337 RVA: 0x00040F56 File Offset: 0x0003F156
			// (set) Token: 0x06000D0A RID: 3338 RVA: 0x00040F5E File Offset: 0x0003F15E
			public int[] PacketSizes { get; set; }

			// Token: 0x170001BF RID: 447
			// (get) Token: 0x06000D0B RID: 3339 RVA: 0x00040F67 File Offset: 0x0003F167
			// (set) Token: 0x06000D0C RID: 3340 RVA: 0x00040F6F File Offset: 0x0003F16F
			public bool LastPacketContinues { get; set; }

			// Token: 0x170001C0 RID: 448
			// (get) Token: 0x06000D0D RID: 3341 RVA: 0x00040F78 File Offset: 0x0003F178
			// (set) Token: 0x06000D0E RID: 3342 RVA: 0x00040F80 File Offset: 0x0003F180
			public bool IsResync { get; set; }
		}
	}
}
