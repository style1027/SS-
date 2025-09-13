using System;
using System.Net;

namespace LiteNetLib.Layers
{
	// Token: 0x02000039 RID: 57
	public abstract class PacketLayerBase
	{
		// Token: 0x06000224 RID: 548 RVA: 0x0000CB17 File Offset: 0x0000AD17
		protected PacketLayerBase(int extraPacketSizeForLayer)
		{
			this.ExtraPacketSizeForLayer = extraPacketSizeForLayer;
		}

		// Token: 0x06000225 RID: 549
		public abstract void ProcessInboundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length);

		// Token: 0x06000226 RID: 550
		public abstract void ProcessOutBoundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length);

		// Token: 0x0400014F RID: 335
		public readonly int ExtraPacketSizeForLayer;
	}
}
