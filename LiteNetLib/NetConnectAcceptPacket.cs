using System;
using LiteNetLib.Utils;

namespace LiteNetLib
{
	// Token: 0x0200001E RID: 30
	internal sealed class NetConnectAcceptPacket
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00005BC5 File Offset: 0x00003DC5
		private NetConnectAcceptPacket(long connectionId, byte connectionNumber, bool isReusedPeer)
		{
			this.ConnectionId = connectionId;
			this.ConnectionNumber = connectionNumber;
			this.IsReusedPeer = isReusedPeer;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00005BE4 File Offset: 0x00003DE4
		public static NetConnectAcceptPacket FromData(NetPacket packet)
		{
			bool flag = packet.Size > 11;
			NetConnectAcceptPacket result;
			if (flag)
			{
				result = null;
			}
			else
			{
				long connectionId = BitConverter.ToInt64(packet.RawData, 1);
				byte connectionNumber = packet.RawData[9];
				bool flag2 = connectionNumber >= 4;
				if (flag2)
				{
					result = null;
				}
				else
				{
					byte isReused = packet.RawData[10];
					bool flag3 = isReused > 1;
					if (flag3)
					{
						result = null;
					}
					else
					{
						result = new NetConnectAcceptPacket(connectionId, connectionNumber, isReused == 1);
					}
				}
			}
			return result;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005C58 File Offset: 0x00003E58
		public static NetPacket Make(long connectId, byte connectNum, bool reusedPeer)
		{
			NetPacket packet = new NetPacket(PacketProperty.ConnectAccept, 0);
			FastBitConverter.GetBytes(packet.RawData, 1, connectId);
			packet.RawData[9] = connectNum;
			packet.RawData[10] = (reusedPeer ? 1 : 0);
			return packet;
		}

		// Token: 0x040000B7 RID: 183
		public const int Size = 11;

		// Token: 0x040000B8 RID: 184
		public readonly long ConnectionId;

		// Token: 0x040000B9 RID: 185
		public readonly byte ConnectionNumber;

		// Token: 0x040000BA RID: 186
		public readonly bool IsReusedPeer;
	}
}
