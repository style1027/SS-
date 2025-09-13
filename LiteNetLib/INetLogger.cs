using System;

namespace LiteNetLib
{
	// Token: 0x02000015 RID: 21
	public interface INetLogger
	{
		// Token: 0x0600005D RID: 93
		void WriteNet(NetLogLevel level, string str, params object[] args);
	}
}
