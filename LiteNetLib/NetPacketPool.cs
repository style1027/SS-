using System;
using System.Threading;

namespace LiteNetLib
{
	// Token: 0x0200001F RID: 31
	internal sealed class NetPacketPool
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00005C9C File Offset: 0x00003E9C
		public NetPacket GetWithData(PacketProperty property, byte[] data, int start, int length)
		{
			int headerSize = NetPacket.GetHeaderSize(property);
			NetPacket packet = this.GetPacket(length + headerSize);
			packet.Property = property;
			Buffer.BlockCopy(data, start, packet.RawData, headerSize, length);
			return packet;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005CDC File Offset: 0x00003EDC
		public NetPacket GetWithProperty(PacketProperty property, int size)
		{
			NetPacket packet = this.GetPacket(size + NetPacket.GetHeaderSize(property));
			packet.Property = property;
			return packet;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005D08 File Offset: 0x00003F08
		public NetPacket GetWithProperty(PacketProperty property)
		{
			NetPacket packet = this.GetPacket(NetPacket.GetHeaderSize(property));
			packet.Property = property;
			return packet;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005D30 File Offset: 0x00003F30
		public NetPacket GetPacket(int size)
		{
			bool flag = size > NetConstants.MaxPacketSize;
			NetPacket result;
			if (flag)
			{
				result = new NetPacket(size);
			}
			else
			{
				object @lock = this._lock;
				NetPacket packet;
				lock (@lock)
				{
					packet = this._head;
					bool flag2 = packet == null;
					if (flag2)
					{
						return new NetPacket(size);
					}
					this._head = this._head.Next;
				}
				Interlocked.Decrement(ref this._count);
				packet.Size = size;
				bool flag3 = packet.RawData.Length < size;
				if (flag3)
				{
					packet.RawData = new byte[size];
				}
				result = packet;
			}
			return result;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005DE0 File Offset: 0x00003FE0
		public void Recycle(NetPacket packet)
		{
			bool flag = packet.RawData.Length > NetConstants.MaxPacketSize || this._count >= 1000;
			if (!flag)
			{
				Interlocked.Increment(ref this._count);
				packet.RawData[0] = 0;
				object @lock = this._lock;
				lock (@lock)
				{
					packet.Next = this._head;
					this._head = packet;
				}
			}
		}

		// Token: 0x040000BB RID: 187
		private NetPacket _head;

		// Token: 0x040000BC RID: 188
		private int _count;

		// Token: 0x040000BD RID: 189
		private readonly object _lock = new object();
	}
}
