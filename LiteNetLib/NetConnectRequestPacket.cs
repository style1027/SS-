using System;
using System.Net;
using LiteNetLib.Utils;

namespace LiteNetLib
{
	// Token: 0x0200001D RID: 29
	internal sealed class NetConnectRequestPacket
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x00005A28 File Offset: 0x00003C28
		private NetConnectRequestPacket(long connectionTime, byte connectionNumber, byte[] targetAddress, NetDataReader data)
		{
			this.ConnectionTime = connectionTime;
			this.ConnectionNumber = connectionNumber;
			this.TargetAddress = targetAddress;
			this.Data = data;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00005A50 File Offset: 0x00003C50
		public static int GetProtocolId(NetPacket packet)
		{
			return BitConverter.ToInt32(packet.RawData, 1);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005A70 File Offset: 0x00003C70
		public static NetConnectRequestPacket FromData(NetPacket packet)
		{
			bool flag = packet.ConnectionNumber >= 4;
			NetConnectRequestPacket result;
			if (flag)
			{
				result = null;
			}
			else
			{
				long connectionId = BitConverter.ToInt64(packet.RawData, 5);
				int addrSize = (int)packet.RawData[13];
				bool flag2 = addrSize != 16 && addrSize != 28;
				if (flag2)
				{
					result = null;
				}
				else
				{
					byte[] addressBytes = new byte[addrSize];
					Buffer.BlockCopy(packet.RawData, 14, addressBytes, 0, addrSize);
					NetDataReader reader = new NetDataReader(null, 0, 0);
					bool flag3 = packet.Size > 14 + addrSize;
					if (flag3)
					{
						reader.SetSource(packet.RawData, 14 + addrSize, packet.Size);
					}
					result = new NetConnectRequestPacket(connectionId, packet.ConnectionNumber, addressBytes, reader);
				}
			}
			return result;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00005B28 File Offset: 0x00003D28
		public static NetPacket Make(NetDataWriter connectData, SocketAddress addressBytes, long connectId)
		{
			NetPacket packet = new NetPacket(PacketProperty.ConnectRequest, connectData.Length + addressBytes.Size);
			FastBitConverter.GetBytes(packet.RawData, 1, 11);
			FastBitConverter.GetBytes(packet.RawData, 5, connectId);
			packet.RawData[13] = (byte)addressBytes.Size;
			for (int i = 0; i < addressBytes.Size; i++)
			{
				packet.RawData[14 + i] = addressBytes[i];
			}
			Buffer.BlockCopy(connectData.Data, 0, packet.RawData, 14 + addressBytes.Size, connectData.Length);
			return packet;
		}

		// Token: 0x040000B2 RID: 178
		public const int HeaderSize = 14;

		// Token: 0x040000B3 RID: 179
		public readonly long ConnectionTime;

		// Token: 0x040000B4 RID: 180
		public readonly byte ConnectionNumber;

		// Token: 0x040000B5 RID: 181
		public readonly byte[] TargetAddress;

		// Token: 0x040000B6 RID: 182
		public readonly NetDataReader Data;
	}
}
