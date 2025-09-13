using System;
using Game.NetWork;
using LiteNetLib;

namespace Game.Server
{
	// Token: 0x0200040B RID: 1035
	public interface IBanEventHandle
	{
		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06002401 RID: 9217
		byte FirstLevel { get; }

		// Token: 0x06002402 RID: 9218
		bool IsBan(string nickname, string id, string password, string ip, NetNode netNode, Client client, out bool UseExternalPassword);

		// Token: 0x06002403 RID: 9219
		bool IsBanIp(string ip, NetNode netNode, ConnectionRequest request);
	}
}
