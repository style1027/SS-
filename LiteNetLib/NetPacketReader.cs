using System;
using LiteNetLib.Utils;

namespace LiteNetLib
{
	// Token: 0x02000018 RID: 24
	public sealed class NetPacketReader : NetDataReader
	{
		// Token: 0x06000065 RID: 101 RVA: 0x000030C6 File Offset: 0x000012C6
		internal NetPacketReader(NetManager manager, NetEvent evt)
		{
			this._manager = manager;
			this._evt = evt;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000030E0 File Offset: 0x000012E0
		internal void SetSource(NetPacket packet, int headerSize)
		{
			bool flag = packet == null;
			if (!flag)
			{
				this._packet = packet;
				base.SetSource(packet.RawData, headerSize, packet.Size);
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003114 File Offset: 0x00001314
		internal void RecycleInternal()
		{
			base.Clear();
			bool flag = this._packet != null;
			if (flag)
			{
				this._manager.NetPacketPool.Recycle(this._packet);
			}
			this._packet = null;
			this._manager.RecycleEvent(this._evt);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003168 File Offset: 0x00001368
		public void Recycle()
		{
			bool autoRecycle = this._manager.AutoRecycle;
			if (autoRecycle)
			{
				throw new Exception("Recycle called with AutoRecycle enabled");
			}
			this.RecycleInternal();
		}

		// Token: 0x04000058 RID: 88
		private NetPacket _packet;

		// Token: 0x04000059 RID: 89
		private readonly NetManager _manager;

		// Token: 0x0400005A RID: 90
		private readonly NetEvent _evt;
	}
}
