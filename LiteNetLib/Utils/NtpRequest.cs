using System;
using System.Net;
using System.Net.Sockets;

namespace LiteNetLib.Utils
{
	// Token: 0x02000037 RID: 55
	internal sealed class NtpRequest
	{
		// Token: 0x0600021E RID: 542 RVA: 0x0000C9B0 File Offset: 0x0000ABB0
		public NtpRequest(IPEndPoint endPoint)
		{
			this._ntpEndPoint = endPoint;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000C9D4 File Offset: 0x0000ABD4
		public bool NeedToKill
		{
			get
			{
				return this._killTime >= 10000;
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000C9F8 File Offset: 0x0000ABF8
		public bool Send(NetSocket socket, int time)
		{
			this._resendTime += time;
			this._killTime += time;
			bool flag = this._resendTime < 1000;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				SocketError errorCode = SocketError.Success;
				NtpPacket packet = new NtpPacket();
				int sendCount = socket.SendTo(packet.Bytes, 0, packet.Bytes.Length, this._ntpEndPoint, ref errorCode);
				result = (errorCode == SocketError.Success && sendCount == packet.Bytes.Length);
			}
			return result;
		}

		// Token: 0x04000149 RID: 329
		private const int ResendTimer = 1000;

		// Token: 0x0400014A RID: 330
		private const int KillTimer = 10000;

		// Token: 0x0400014B RID: 331
		public const int DefaultPort = 123;

		// Token: 0x0400014C RID: 332
		private readonly IPEndPoint _ntpEndPoint;

		// Token: 0x0400014D RID: 333
		private int _resendTime = 1000;

		// Token: 0x0400014E RID: 334
		private int _killTime = 0;
	}
}
