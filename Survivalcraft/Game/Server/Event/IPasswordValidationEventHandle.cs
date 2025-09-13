using System;
using Game.NetWork;

namespace Game.Server.Event
{
	// Token: 0x0200042F RID: 1071
	public interface IPasswordValidationEventHandle
	{
		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x060024C4 RID: 9412
		byte FirstLevel { get; }

		// Token: 0x060024C5 RID: 9413
		bool ValidatePassword(string inputPassword, string serverPassword, bool useExternalPassword, string nickname, string communityAccountId, string ipAddress, NetNode netNode, Client client, out string errorMessage);
	}
}
