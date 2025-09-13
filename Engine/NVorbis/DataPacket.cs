using System;
using System.Collections.Generic;

namespace NVorbis
{
	// Token: 0x02000003 RID: 3
	internal abstract class DataPacket
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001F RID: 31 RVA: 0x0000248C File Offset: 0x0000068C
		// (set) Token: 0x06000020 RID: 32 RVA: 0x000024A5 File Offset: 0x000006A5
		public bool IsResync
		{
			get
			{
				return this.GetFlag(DataPacket.PacketFlags.IsResync);
			}
			internal set
			{
				this.SetFlag(DataPacket.PacketFlags.IsResync, value);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000024B4 File Offset: 0x000006B4
		// (set) Token: 0x06000022 RID: 34 RVA: 0x000024CC File Offset: 0x000006CC
		public long GranulePosition
		{
			get
			{
				return this._granulePosition;
			}
			set
			{
				this._granulePosition = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000024D8 File Offset: 0x000006D8
		// (set) Token: 0x06000024 RID: 36 RVA: 0x000024F0 File Offset: 0x000006F0
		public long PageGranulePosition
		{
			get
			{
				return this._pageGranulePosition;
			}
			internal set
			{
				this._pageGranulePosition = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000024FC File Offset: 0x000006FC
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002514 File Offset: 0x00000714
		public int Length
		{
			get
			{
				return this._length;
			}
			protected set
			{
				this._length = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002520 File Offset: 0x00000720
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002539 File Offset: 0x00000739
		public bool IsEndOfStream
		{
			get
			{
				return this.GetFlag(DataPacket.PacketFlags.IsEndOfStream);
			}
			internal set
			{
				this.SetFlag(DataPacket.PacketFlags.IsEndOfStream, value);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002545 File Offset: 0x00000745
		public long BitsRead
		{
			get
			{
				return (long)this._readBits;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002550 File Offset: 0x00000750
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002588 File Offset: 0x00000788
		public int? GranuleCount
		{
			get
			{
				bool flag = this.GetFlag(DataPacket.PacketFlags.HasGranuleCount);
				int? result;
				if (flag)
				{
					result = new int?(this._granuleCount);
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				bool flag = value != null;
				if (flag)
				{
					this._granuleCount = value.Value;
					this.SetFlag(DataPacket.PacketFlags.HasGranuleCount, true);
				}
				else
				{
					this.SetFlag(DataPacket.PacketFlags.HasGranuleCount, false);
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000025C8 File Offset: 0x000007C8
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000025E0 File Offset: 0x000007E0
		internal int PageSequenceNumber
		{
			get
			{
				return this._pageSequenceNumber;
			}
			set
			{
				this._pageSequenceNumber = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000025EC File Offset: 0x000007EC
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002605 File Offset: 0x00000805
		internal bool IsShort
		{
			get
			{
				return this.GetFlag(DataPacket.PacketFlags.IsShort);
			}
			private set
			{
				this.SetFlag(DataPacket.PacketFlags.IsShort, value);
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002614 File Offset: 0x00000814
		protected bool GetFlag(DataPacket.PacketFlags flag)
		{
			return (this._packetFlags & flag) == flag;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002634 File Offset: 0x00000834
		protected void SetFlag(DataPacket.PacketFlags flag, bool value)
		{
			if (value)
			{
				this._packetFlags |= flag;
			}
			else
			{
				this._packetFlags &= ~flag;
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000266B File Offset: 0x0000086B
		protected DataPacket(int length)
		{
			this.Length = length;
		}

		// Token: 0x06000033 RID: 51
		protected abstract int ReadNextByte();

		// Token: 0x06000034 RID: 52 RVA: 0x0000267D File Offset: 0x0000087D
		public virtual void Done()
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002680 File Offset: 0x00000880
		public ulong TryPeekBits(int count, out int bitsRead)
		{
			ulong result;
			if (count != 0)
			{
				if (count - 1 > 63)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				ulong num3;
				while (this._bitCount < count)
				{
					int num2 = this.ReadNextByte();
					bool flag = num2 == -1;
					if (flag)
					{
						bitsRead = this._bitCount;
						num3 = this._bitBucket;
						this._bitBucket = 0UL;
						this._bitCount = 0;
						this.IsShort = true;
						return num3;
					}
					this._bitBucket = (ulong)((long)(num2 & 255) << this._bitCount | (long)this._bitBucket);
					this._bitCount += 8;
					bool flag2 = this._bitCount > 64;
					if (flag2)
					{
						this._overflowBits = (byte)(num2 >> 72 - this._bitCount);
					}
				}
				num3 = this._bitBucket;
				bool flag3 = count < 64;
				if (flag3)
				{
					num3 &= (1UL << count) - 1UL;
				}
				bitsRead = count;
				result = num3;
			}
			else
			{
				bitsRead = 0;
				result = 0UL;
			}
			return result;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002794 File Offset: 0x00000994
		public void SkipBits(int count)
		{
			bool flag = count == 0;
			if (!flag)
			{
				bool flag2 = this._bitCount > count;
				if (flag2)
				{
					bool flag3 = count > 63;
					if (flag3)
					{
						this._bitBucket = 0UL;
					}
					else
					{
						this._bitBucket >>= count;
					}
					bool flag4 = this._bitCount > 64;
					if (flag4)
					{
						int num = this._bitCount - 64;
						this._bitBucket |= (ulong)this._overflowBits << this._bitCount - count - num;
						bool flag5 = num > count;
						if (flag5)
						{
							this._overflowBits = (byte)(this._overflowBits >> count);
						}
					}
					this._bitCount -= count;
					this._readBits += count;
				}
				else
				{
					bool flag6 = this._bitCount == count;
					if (flag6)
					{
						this._bitBucket = 0UL;
						this._bitCount = 0;
						this._readBits += count;
					}
					else
					{
						count -= this._bitCount;
						this._readBits += this._bitCount;
						this._bitCount = 0;
						this._bitBucket = 0UL;
						while (count > 8)
						{
							bool flag7 = this.ReadNextByte() == -1;
							if (flag7)
							{
								count = 0;
								this.IsShort = true;
								break;
							}
							count -= 8;
							this._readBits += 8;
						}
						bool flag8 = count > 0;
						if (flag8)
						{
							int num2 = this.ReadNextByte();
							bool flag9 = num2 == -1;
							if (flag9)
							{
								this.IsShort = true;
							}
							else
							{
								this._bitBucket = (ulong)((long)(num2 >> count));
								this._bitCount = 8 - count;
								this._readBits += count;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002952 File Offset: 0x00000B52
		protected void ResetBitReader()
		{
			this._bitBucket = 0UL;
			this._bitCount = 0;
			this._readBits = 0;
			this.IsShort = false;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002974 File Offset: 0x00000B74
		public ulong ReadBits(int count)
		{
			bool flag = count == 0;
			ulong result2;
			if (flag)
			{
				result2 = 0UL;
			}
			else
			{
				int bitsRead;
				ulong result = this.TryPeekBits(count, out bitsRead);
				this.SkipBits(count);
				result2 = result;
			}
			return result2;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000029A8 File Offset: 0x00000BA8
		public byte PeekByte()
		{
			int bitsRead;
			return (byte)this.TryPeekBits(8, out bitsRead);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000029C4 File Offset: 0x00000BC4
		public byte ReadByte()
		{
			return (byte)this.ReadBits(8);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000029E0 File Offset: 0x00000BE0
		public byte[] ReadBytes(int count)
		{
			List<byte> list = new List<byte>(count);
			while (list.Count < count)
			{
				list.Add(this.ReadByte());
			}
			return list.ToArray();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002A20 File Offset: 0x00000C20
		public int Read(byte[] buffer, int index, int count)
		{
			bool flag = index < 0 || index + count > buffer.Length;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			for (int i = 0; i < count; i++)
			{
				int bitsRead;
				byte b = (byte)this.TryPeekBits(8, out bitsRead);
				bool flag2 = bitsRead == 0;
				if (flag2)
				{
					return i;
				}
				buffer[index++] = b;
				this.SkipBits(8);
			}
			return count;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002A94 File Offset: 0x00000C94
		public bool ReadBit()
		{
			return this.ReadBits(1) == 1UL;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002AB4 File Offset: 0x00000CB4
		public short ReadInt16()
		{
			return (short)this.ReadBits(16);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002AD0 File Offset: 0x00000CD0
		public int ReadInt32()
		{
			return (int)this.ReadBits(32);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002AEC File Offset: 0x00000CEC
		public long ReadInt64()
		{
			return (long)this.ReadBits(64);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002B08 File Offset: 0x00000D08
		public ushort ReadUInt16()
		{
			return (ushort)this.ReadBits(16);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002B24 File Offset: 0x00000D24
		public uint ReadUInt32()
		{
			return (uint)this.ReadBits(32);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002B40 File Offset: 0x00000D40
		public ulong ReadUInt64()
		{
			return this.ReadBits(64);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002B5A File Offset: 0x00000D5A
		public void SkipBytes(int count)
		{
			this.SkipBits(count * 8);
		}

		// Token: 0x0400000A RID: 10
		private ulong _bitBucket;

		// Token: 0x0400000B RID: 11
		private int _bitCount;

		// Token: 0x0400000C RID: 12
		private int _readBits;

		// Token: 0x0400000D RID: 13
		private byte _overflowBits;

		// Token: 0x0400000E RID: 14
		private DataPacket.PacketFlags _packetFlags;

		// Token: 0x0400000F RID: 15
		private long _granulePosition;

		// Token: 0x04000010 RID: 16
		private long _pageGranulePosition;

		// Token: 0x04000011 RID: 17
		private int _length;

		// Token: 0x04000012 RID: 18
		private int _granuleCount;

		// Token: 0x04000013 RID: 19
		private int _pageSequenceNumber;

		// Token: 0x02000159 RID: 345
		[Flags]
		protected enum PacketFlags : byte
		{
			// Token: 0x0400061D RID: 1565
			IsResync = 1,
			// Token: 0x0400061E RID: 1566
			IsEndOfStream = 2,
			// Token: 0x0400061F RID: 1567
			IsShort = 4,
			// Token: 0x04000620 RID: 1568
			HasGranuleCount = 8,
			// Token: 0x04000621 RID: 1569
			User1 = 16,
			// Token: 0x04000622 RID: 1570
			User2 = 32,
			// Token: 0x04000623 RID: 1571
			User3 = 64,
			// Token: 0x04000624 RID: 1572
			User4 = 128
		}
	}
}
