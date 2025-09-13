using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace NVorbis.Ogg
{
	// Token: 0x0200001A RID: 26
	[DebuggerTypeProxy(typeof(PacketReader.DebugView))]
	internal class PacketReader : IPacketProvider, IDisposable
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00009233 File Offset: 0x00007433
		internal bool HasEndOfStream
		{
			get
			{
				return this._eosFound;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000923B File Offset: 0x0000743B
		public int StreamSerial
		{
			get
			{
				return this._streamSerial;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00009243 File Offset: 0x00007443
		// (set) Token: 0x0600012D RID: 301 RVA: 0x0000924B File Offset: 0x0000744B
		public long ContainerBits { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00009254 File Offset: 0x00007454
		public bool CanSeek
		{
			get
			{
				return this._container.CanSeek;
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600012F RID: 303 RVA: 0x00009264 File Offset: 0x00007464
		// (remove) Token: 0x06000130 RID: 304 RVA: 0x0000929C File Offset: 0x0000749C
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<ParameterChangeEventArgs> ParameterChange;

		// Token: 0x06000131 RID: 305 RVA: 0x000092D1 File Offset: 0x000074D1
		internal PacketReader(ContainerReader container, int streamSerial)
		{
			this._container = container;
			this._streamSerial = streamSerial;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000092F4 File Offset: 0x000074F4
		public void Dispose()
		{
			this._eosFound = true;
			this._container.DisposePacketReader(this);
			this._container = null;
			this._current = null;
			bool flag = this._first != null;
			if (flag)
			{
				Packet packet = this._first;
				this._first = null;
				while (packet.Next != null)
				{
					Packet next = packet.Next;
					packet.Next = null;
					packet = next;
					packet.Prev = null;
				}
			}
			this._last = null;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00009374 File Offset: 0x00007574
		internal void AddPacket(Packet packet)
		{
			object packetLock = this._packetLock;
			lock (packetLock)
			{
				bool flag2 = !this._eosFound;
				if (flag2)
				{
					bool isResync = packet.IsResync;
					if (isResync)
					{
						packet.IsContinuation = false;
						bool flag3 = this._last != null;
						if (flag3)
						{
							this._last.IsContinued = false;
						}
					}
					bool isContinuation = packet.IsContinuation;
					if (isContinuation)
					{
						bool flag4 = this._last == null;
						if (flag4)
						{
							throw new InvalidDataException();
						}
						bool flag5 = !this._last.IsContinued;
						if (flag5)
						{
							throw new InvalidDataException();
						}
						this._last.MergeWith(packet);
						this._last.IsContinued = packet.IsContinued;
					}
					else
					{
						bool flag6 = packet == null;
						if (flag6)
						{
							throw new ArgumentException("Wrong packet datatype", "packet");
						}
						bool flag7 = this._first == null;
						if (flag7)
						{
							this._first = packet;
							this._last = packet;
						}
						else
						{
							Packet packet2 = packet.Prev = this._last;
							packet2.Next = packet;
							this._last = packet;
						}
					}
					bool isEndOfStream = packet.IsEndOfStream;
					if (isEndOfStream)
					{
						this.SetEndOfStream();
					}
				}
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000094E8 File Offset: 0x000076E8
		internal void SetEndOfStream()
		{
			object packetLock = this._packetLock;
			lock (packetLock)
			{
				this._eosFound = true;
				bool isContinued = this._last.IsContinued;
				if (isContinued)
				{
					this._last = this._last.Prev;
					this._last.Next.Prev = null;
					this._last.Next = null;
				}
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00009570 File Offset: 0x00007770
		public DataPacket GetNextPacket()
		{
			return this._current = this.PeekNextPacketInternal();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00009594 File Offset: 0x00007794
		public DataPacket PeekNextPacket()
		{
			return this.PeekNextPacketInternal();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000095AC File Offset: 0x000077AC
		private Packet PeekNextPacketInternal()
		{
			bool flag = this._current == null;
			Packet packet;
			if (flag)
			{
				packet = this._first;
			}
			else
			{
				for (;;)
				{
					object packetLock = this._packetLock;
					lock (packetLock)
					{
						packet = this._current.Next;
						bool flag3 = (packet == null || packet.IsContinued) && !this._eosFound;
						if (flag3)
						{
							goto IL_6C;
						}
					}
					break;
					IL_6C:
					this._container.GatherNextPage(this._streamSerial);
				}
			}
			bool flag4 = packet != null;
			if (flag4)
			{
				bool isContinued = packet.IsContinued;
				if (isContinued)
				{
					throw new InvalidDataException("Packet is incomplete!");
				}
				packet.Reset();
			}
			return packet;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00009684 File Offset: 0x00007884
		internal void ReadAllPages()
		{
			bool flag = !this.CanSeek;
			if (flag)
			{
				throw new InvalidOperationException();
			}
			while (!this._eosFound)
			{
				this._container.GatherNextPage(this._streamSerial);
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000096CC File Offset: 0x000078CC
		internal DataPacket GetLastPacket()
		{
			this.ReadAllPages();
			return this._last;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000096EC File Offset: 0x000078EC
		public int GetTotalPageCount()
		{
			this.ReadAllPages();
			int num = 0;
			int num2 = 0;
			for (Packet packet = this._first; packet != null; packet = packet.Next)
			{
				bool flag = packet.PageSequenceNumber != num2;
				if (flag)
				{
					num++;
					num2 = packet.PageSequenceNumber;
				}
			}
			return num;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00009748 File Offset: 0x00007948
		public DataPacket GetPacket(int packetIndex)
		{
			bool flag = !this.CanSeek;
			if (flag)
			{
				throw new InvalidOperationException();
			}
			bool flag2 = packetIndex < 0;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			bool flag3 = this._first == null;
			if (flag3)
			{
				throw new InvalidOperationException("Packet reader has no packets!");
			}
			Packet packet = this._first;
			while (--packetIndex >= 0)
			{
				while (packet.Next == null)
				{
					bool eosFound = this._eosFound;
					if (eosFound)
					{
						throw new ArgumentOutOfRangeException("index");
					}
					this._container.GatherNextPage(this._streamSerial);
				}
				packet = packet.Next;
			}
			packet.Reset();
			return packet;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00009808 File Offset: 0x00007A08
		private Packet GetLastPacketInPage(Packet packet)
		{
			bool flag = packet != null;
			if (flag)
			{
				int pageSequenceNumber = packet.PageSequenceNumber;
				while (packet.Next != null && packet.Next.PageSequenceNumber == pageSequenceNumber)
				{
					packet = packet.Next;
				}
				bool flag2 = packet != null && packet.IsContinued;
				if (flag2)
				{
					packet = packet.Prev;
				}
			}
			return packet;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00009874 File Offset: 0x00007A74
		private Packet FindPacketInPage(Packet pagePacket, long targetGranulePos, Func<DataPacket, DataPacket, int> packetGranuleCountCallback)
		{
			Packet lastPacketInPage = this.GetLastPacketInPage(pagePacket);
			bool flag = lastPacketInPage == null;
			Packet result;
			if (flag)
			{
				result = null;
			}
			else
			{
				Packet packet = lastPacketInPage;
				for (;;)
				{
					bool flag2 = packet.GranuleCount == null;
					if (flag2)
					{
						bool flag3 = packet == lastPacketInPage;
						if (flag3)
						{
							packet.GranulePosition = packet.PageGranulePosition;
						}
						else
						{
							packet.GranulePosition = packet.Next.GranulePosition - (long)packet.Next.GranuleCount.Value;
						}
						bool flag4 = packet == this._last && this._eosFound && packet.Prev.PageSequenceNumber < packet.PageSequenceNumber;
						if (flag4)
						{
							packet.GranuleCount = new int?((int)(packet.GranulePosition - packet.Prev.PageGranulePosition));
						}
						else
						{
							bool flag5 = packet.Prev != null;
							if (flag5)
							{
								packet.Prev.Reset();
								packet.Reset();
								packet.GranuleCount = new int?(packetGranuleCountCallback(packet, packet.Prev));
							}
							else
							{
								long granulePosition = packet.GranulePosition;
								long granulePosition2 = packet.Next.GranulePosition;
								int? granuleCount = packet.Next.GranuleCount;
								long? num = granulePosition2 - ((granuleCount != null) ? new long?((long)granuleCount.GetValueOrDefault()) : null);
								bool flag6 = granulePosition > num.GetValueOrDefault() & num != null;
								if (flag6)
								{
									break;
								}
								packet.GranuleCount = new int?((int)packet.GranulePosition);
							}
						}
					}
					bool flag7;
					if (targetGranulePos <= packet.GranulePosition)
					{
						long granulePosition2 = packet.GranulePosition;
						int? granuleCount = packet.GranuleCount;
						long? num = granulePosition2 - ((granuleCount != null) ? new long?((long)granuleCount.GetValueOrDefault()) : null);
						flag7 = (targetGranulePos > num.GetValueOrDefault() & num != null);
					}
					else
					{
						flag7 = false;
					}
					bool flag8 = flag7;
					if (flag8)
					{
						goto Block_14;
					}
					packet = packet.Prev;
					if (packet == null || packet.PageSequenceNumber != lastPacketInPage.PageSequenceNumber)
					{
						goto Block_18;
					}
				}
				throw new InvalidOperationException("First data packet size mismatch");
				Block_14:
				bool flag9 = packet.Prev != null && packet.Prev.GranuleCount == null;
				if (flag9)
				{
					packet.Prev.GranulePosition = packet.GranulePosition - (long)packet.GranuleCount.Value;
				}
				return packet;
				Block_18:
				bool flag10 = packet != null && packet.PageGranulePosition < targetGranulePos;
				if (flag10)
				{
					packet.GranulePosition = packet.PageGranulePosition;
					result = packet.Next;
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00009B5C File Offset: 0x00007D5C
		public DataPacket FindPacket(long granulePos, Func<DataPacket, DataPacket, int> packetGranuleCountCallback)
		{
			bool flag = granulePos < 0L;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("granulePos");
			}
			Packet packet2 = this._current ?? this._first;
			bool flag2 = granulePos > packet2.PageGranulePosition;
			DataPacket result;
			if (flag2)
			{
				while (granulePos > packet2.PageGranulePosition)
				{
					bool flag3 = (packet2.Next == null || packet2.IsContinued) && !this._eosFound;
					if (flag3)
					{
						this._container.GatherNextPage(this._streamSerial);
						bool eosFound = this._eosFound;
						if (eosFound)
						{
							packet2 = null;
							break;
						}
					}
					packet2 = packet2.Next;
				}
				result = this.FindPacketInPage(packet2, granulePos, packetGranuleCountCallback);
			}
			else
			{
				while (packet2.Prev != null && (granulePos < packet2.Prev.PageGranulePosition || packet2.Prev.PageGranulePosition == -1L))
				{
					packet2 = packet2.Prev;
				}
				result = this.FindPacketInPage(packet2, granulePos, packetGranuleCountCallback);
			}
			return result;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00009C5C File Offset: 0x00007E5C
		public void SeekToPacket(DataPacket packet, int preRoll)
		{
			bool flag = preRoll < 0;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("preRoll");
			}
			bool flag2 = packet == null;
			if (flag2)
			{
				throw new ArgumentNullException("granulePos");
			}
			Packet packet2 = packet as Packet;
			bool flag3 = packet2 == null;
			if (flag3)
			{
				throw new ArgumentException("Incorrect packet type!", "packet");
			}
			while (--preRoll >= 0)
			{
				packet2 = packet2.Prev;
				bool flag4 = packet2 == null;
				if (flag4)
				{
					throw new ArgumentOutOfRangeException("preRoll");
				}
			}
			this._current = packet2.Prev;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00009CF4 File Offset: 0x00007EF4
		public long GetGranuleCount()
		{
			return this.GetLastPacket().PageGranulePosition;
		}

		// Token: 0x040000A1 RID: 161
		private ContainerReader _container;

		// Token: 0x040000A2 RID: 162
		private int _streamSerial;

		// Token: 0x040000A3 RID: 163
		private bool _eosFound;

		// Token: 0x040000A4 RID: 164
		private Packet _first;

		// Token: 0x040000A5 RID: 165
		private Packet _current;

		// Token: 0x040000A6 RID: 166
		private Packet _last;

		// Token: 0x040000A7 RID: 167
		private object _packetLock = new object();

		// Token: 0x02000169 RID: 361
		private class DebugView
		{
			// Token: 0x170001C1 RID: 449
			// (get) Token: 0x06000D10 RID: 3344 RVA: 0x00040F92 File Offset: 0x0003F192
			public ContainerReader Container
			{
				get
				{
					return this._reader._container;
				}
			}

			// Token: 0x170001C2 RID: 450
			// (get) Token: 0x06000D11 RID: 3345 RVA: 0x00040F9F File Offset: 0x0003F19F
			public int StreamSerial
			{
				get
				{
					return this._reader._streamSerial;
				}
			}

			// Token: 0x170001C3 RID: 451
			// (get) Token: 0x06000D12 RID: 3346 RVA: 0x00040FAC File Offset: 0x0003F1AC
			public bool EndOfStreamFound
			{
				get
				{
					return this._reader._eosFound;
				}
			}

			// Token: 0x170001C4 RID: 452
			// (get) Token: 0x06000D13 RID: 3347 RVA: 0x00040FBC File Offset: 0x0003F1BC
			public int CurrentPacketIndex
			{
				get
				{
					bool flag = this._reader._current == null;
					int result;
					if (flag)
					{
						result = -1;
					}
					else
					{
						result = Array.IndexOf<Packet>(this.Packets, this._reader._current);
					}
					return result;
				}
			}

			// Token: 0x170001C5 RID: 453
			// (get) Token: 0x06000D14 RID: 3348 RVA: 0x00040FFC File Offset: 0x0003F1FC
			public Packet[] Packets
			{
				get
				{
					bool flag = this._reader._last == this._last && this._reader._first == this._first;
					Packet[] packetList;
					if (flag)
					{
						packetList = this._packetList;
					}
					else
					{
						this._last = this._reader._last;
						this._first = this._reader._first;
						List<Packet> list = new List<Packet>();
						for (Packet packet = this._first; packet != null; packet = packet.Next)
						{
							list.Add(packet);
						}
						this._packetList = list.ToArray();
						packetList = this._packetList;
					}
					return packetList;
				}
			}

			// Token: 0x06000D15 RID: 3349 RVA: 0x000410A4 File Offset: 0x0003F2A4
			public DebugView(PacketReader reader)
			{
				bool flag = reader == null;
				if (flag)
				{
					throw new ArgumentNullException("reader");
				}
				this._reader = reader;
			}

			// Token: 0x0400066C RID: 1644
			private PacketReader _reader;

			// Token: 0x0400066D RID: 1645
			private Packet _last;

			// Token: 0x0400066E RID: 1646
			private Packet _first;

			// Token: 0x0400066F RID: 1647
			private Packet[] _packetList = new Packet[0];
		}
	}
}
