using System;

namespace LiteNetLib
{
	// Token: 0x02000009 RID: 9
	public interface IDeliveryEventListener
	{
		// Token: 0x0600001F RID: 31
		void OnMessageDelivered(NetPeer peer, object userData);
	}
}
