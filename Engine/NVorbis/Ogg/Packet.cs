using System;

namespace NVorbis.Ogg
{
	// Token: 0x02000019 RID: 25
	internal class Packet : DataPacket
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00008FF4 File Offset: 0x000071F4
		// (set) Token: 0x0600011E RID: 286 RVA: 0x0000900C File Offset: 0x0000720C
		internal Packet Next
		{
			get
			{
				return this._next;
			}
			set
			{
				this._next = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00009018 File Offset: 0x00007218
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00009030 File Offset: 0x00007230
		internal Packet Prev
		{
			get
			{
				return this._prev;
			}
			set
			{
				this._prev = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000903C File Offset: 0x0000723C
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00009056 File Offset: 0x00007256
		internal bool IsContinued
		{
			get
			{
				return base.GetFlag(DataPacket.PacketFlags.User1);
			}
			set
			{
				base.SetFlag(DataPacket.PacketFlags.User1, value);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00009064 File Offset: 0x00007264
		// (set) Token: 0x06000124 RID: 292 RVA: 0x0000907E File Offset: 0x0000727E
		internal bool IsContinuation
		{
			get
			{
				return base.GetFlag(DataPacket.PacketFlags.User2);
			}
			set
			{
				base.SetFlag(DataPacket.PacketFlags.User2, value);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000908B File Offset: 0x0000728B
		internal Packet(ContainerReader containerReader, long streamOffset, int length) : base(length)
		{
			this._containerReader = containerReader;
			this._offset = streamOffset;
			this._length = length;
			this._curOfs = 0;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000090B4 File Offset: 0x000072B4
		internal void MergeWith(DataPacket continuation)
		{
			Packet packet = continuation as Packet;
			bool flag = packet == null;
			if (flag)
			{
				throw new ArgumentException("Incorrect packet type!");
			}
			base.Length += continuation.Length;
			bool flag2 = this._mergedPacket == null;
			if (flag2)
			{
				this._mergedPacket = packet;
			}
			else
			{
				this._mergedPacket.MergeWith(continuation);
			}
			base.PageGranulePosition = continuation.PageGranulePosition;
			base.PageSequenceNumber = continuation.PageSequenceNumber;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00009134 File Offset: 0x00007334
		internal void Reset()
		{
			this._curOfs = 0;
			base.ResetBitReader();
			bool flag = this._mergedPacket != null;
			if (flag)
			{
				this._mergedPacket.Reset();
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000916C File Offset: 0x0000736C
		protected override int ReadNextByte()
		{
			bool flag = this._curOfs == this._length;
			int result;
			if (flag)
			{
				bool flag2 = this._mergedPacket == null;
				if (flag2)
				{
					result = -1;
				}
				else
				{
					result = this._mergedPacket.ReadNextByte();
				}
			}
			else
			{
				int num = this._containerReader.PacketReadByte(this._offset + (long)this._curOfs);
				bool flag3 = num != -1;
				if (flag3)
				{
					this._curOfs++;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000091EC File Offset: 0x000073EC
		public override void Done()
		{
			bool flag = this._mergedPacket != null;
			if (flag)
			{
				this._mergedPacket.Done();
			}
			else
			{
				this._containerReader.PacketDiscardThrough(this._offset + (long)this._length);
			}
		}

		// Token: 0x0400009A RID: 154
		private long _offset;

		// Token: 0x0400009B RID: 155
		private int _length;

		// Token: 0x0400009C RID: 156
		private int _curOfs;

		// Token: 0x0400009D RID: 157
		private Packet _mergedPacket;

		// Token: 0x0400009E RID: 158
		private Packet _next;

		// Token: 0x0400009F RID: 159
		private Packet _prev;

		// Token: 0x040000A0 RID: 160
		private ContainerReader _containerReader;
	}
}
