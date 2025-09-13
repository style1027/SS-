using System;
using LiteNetLib.Utils;

namespace LiteNetLib
{
	// Token: 0x0200000A RID: 10
	public interface INtpEventListener
	{
		// Token: 0x06000020 RID: 32
		void OnNtpResponse(NtpPacket packet);
	}
}
