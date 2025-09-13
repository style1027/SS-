using System;
using System.Diagnostics;
using System.Net;

namespace LiteNetLib
{
	// Token: 0x0200000E RID: 14
	public class EventBasedNatPunchListener : INatPunchListener
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000048 RID: 72 RVA: 0x00002954 File Offset: 0x00000B54
		// (remove) Token: 0x06000049 RID: 73 RVA: 0x0000298C File Offset: 0x00000B8C
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventBasedNatPunchListener.OnNatIntroductionRequest NatIntroductionRequest;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600004A RID: 74 RVA: 0x000029C4 File Offset: 0x00000BC4
		// (remove) Token: 0x0600004B RID: 75 RVA: 0x000029FC File Offset: 0x00000BFC
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventBasedNatPunchListener.OnNatIntroductionSuccess NatIntroductionSuccess;

		// Token: 0x0600004C RID: 76 RVA: 0x00002A34 File Offset: 0x00000C34
		void INatPunchListener.OnNatIntroductionRequest(IPEndPoint localEndPoint, IPEndPoint remoteEndPoint, string token)
		{
			bool flag = this.NatIntroductionRequest != null;
			if (flag)
			{
				this.NatIntroductionRequest(localEndPoint, remoteEndPoint, token);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002A60 File Offset: 0x00000C60
		void INatPunchListener.OnNatIntroductionSuccess(IPEndPoint targetEndPoint, NatAddressType type, string token)
		{
			bool flag = this.NatIntroductionSuccess != null;
			if (flag)
			{
				this.NatIntroductionSuccess(targetEndPoint, type, token);
			}
		}

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x06000253 RID: 595
		public delegate void OnNatIntroductionRequest(IPEndPoint localEndPoint, IPEndPoint remoteEndPoint, string token);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x06000257 RID: 599
		public delegate void OnNatIntroductionSuccess(IPEndPoint targetEndPoint, NatAddressType type, string token);
	}
}
