using System;
using Engine;
using Game.NetWork;

namespace Game.Server.Event
{
	// Token: 0x0200042B RID: 1067
	public interface IMessageEventHandle
	{
		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x060024B4 RID: 9396
		byte FirstLevel { get; }

		// Token: 0x060024B5 RID: 9397
		void ReceiveMessage(string playerName, NetNode netNode, Client From, string message, byte messageType, out bool External);

		// Token: 0x060024B6 RID: 9398
		bool EditSignMessage(Point3 point, ComponentPlayer componentPlayer);
	}
}
