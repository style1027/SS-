using System;
using System.Net;
using System.Net.Sockets;

namespace Game.NetWork
{
	// Token: 0x0200044E RID: 1102
	internal class WebTime
	{
		// Token: 0x06002591 RID: 9617 RVA: 0x00142DA0 File Offset: 0x00140FA0
		public static DateTime getWebTime()
		{
			DateTime result;
			try
			{
				byte[] ntpData = new byte[48];
				ntpData[0] = 27;
				IPAddress[] addresses = Dns.GetHostEntry("ntp.aliyun.com").AddressList;
				IPEndPoint ipEndPoint = new IPEndPoint(addresses[0], 123);
				Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
				socket.Connect(ipEndPoint);
				socket.ReceiveTimeout = 10;
				socket.Send(ntpData);
				socket.Receive(ntpData);
				socket.Close();
				ulong intPart = (ulong)BitConverter.ToUInt32(ntpData, 40);
				ulong fractPart = (ulong)BitConverter.ToUInt32(ntpData, 44);
				intPart = (ulong)WebTime.swapEndian(intPart);
				fractPart = (ulong)WebTime.swapEndian(fractPart);
				ulong milliseconds = intPart * 1000UL + fractPart * 1000UL / 4294967296UL;
				result = new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc);
				result = result.AddMilliseconds(milliseconds).ToLocalTime();
			}
			catch
			{
				DialogsManager.Confirm("网络检查不通过,请确保网络通畅再打开游戏!", delegate(MessageDialogButton btn)
				{
					Environment.Exit(0);
				}, null);
				result = new DateTime(0L);
			}
			return result;
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x00142EC0 File Offset: 0x001410C0
		private static uint swapEndian(ulong x)
		{
			return (uint)(((x & 255UL) << 24) + ((x & 65280UL) << 8) + ((x & 16711680UL) >> 8) + ((x & (ulong)-16777216) >> 24));
		}

		// Token: 0x04001926 RID: 6438
		private const string ntpServer = "ntp.aliyun.com";

		// Token: 0x04001927 RID: 6439
		private const byte serverReplyTime = 40;
	}
}
