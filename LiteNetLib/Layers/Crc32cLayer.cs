using System;
using System.Net;
using LiteNetLib.Utils;

namespace LiteNetLib.Layers
{
	// Token: 0x02000038 RID: 56
	public sealed class Crc32cLayer : PacketLayerBase
	{
		// Token: 0x06000221 RID: 545 RVA: 0x0000CA76 File Offset: 0x0000AC76
		public Crc32cLayer() : base(4)
		{
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000CA84 File Offset: 0x0000AC84
		public override void ProcessInboundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
		{
			bool flag = length < 5;
			if (flag)
			{
				NetDebug.WriteError("[NM] DataReceived size: bad!", new object[0]);
				length = 0;
			}
			else
			{
				int checksumPoint = length - 4;
				bool flag2 = CRC32C.Compute(data, offset, checksumPoint) != BitConverter.ToUInt32(data, checksumPoint);
				if (flag2)
				{
					NetDebug.Write("[NM] DataReceived checksum: bad!", new object[0]);
					length = 0;
				}
				else
				{
					length -= 4;
				}
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000CAF5 File Offset: 0x0000ACF5
		public override void ProcessOutBoundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
		{
			FastBitConverter.GetBytes(data, length, CRC32C.Compute(data, offset, length));
			length += 4;
		}
	}
}
