using System;
using System.Net;

namespace LiteNetLib
{
	// Token: 0x0200000D RID: 13
	public interface INatPunchListener
	{
		// Token: 0x06000046 RID: 70
		void OnNatIntroductionRequest(IPEndPoint localEndPoint, IPEndPoint remoteEndPoint, string token);

		// Token: 0x06000047 RID: 71
		void OnNatIntroductionSuccess(IPEndPoint targetEndPoint, NatAddressType type, string token);
	}
}
