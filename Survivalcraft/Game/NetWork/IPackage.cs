using System;

namespace Game.NetWork
{
	// Token: 0x02000440 RID: 1088
	public interface IPackage
	{
		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06002522 RID: 9506
		byte ID { get; }

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06002523 RID: 9507
		// (set) Token: 0x06002524 RID: 9508
		Client To { get; set; }

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06002525 RID: 9509
		// (set) Token: 0x06002526 RID: 9510
		Client Except { get; set; }

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06002527 RID: 9511
		// (set) Token: 0x06002528 RID: 9512
		Client From { get; set; }

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06002529 RID: 9513
		ClientState MinNeedState { get; }

		// Token: 0x0600252A RID: 9514
		void WriteData(PackageStreamWriter writer);

		// Token: 0x0600252B RID: 9515
		void ReadData(PackageStreamReader reader);

		// Token: 0x0600252C RID: 9516
		void Handle(ProjectNet projectNet, NetNode netNode, bool isServer);
	}
}
