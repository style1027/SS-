using System;

namespace Game.NetWork
{
	// Token: 0x02000454 RID: 1108
	public class RoomCreationSettings
	{
		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x060025CE RID: 9678 RVA: 0x00143521 File Offset: 0x00141721
		// (set) Token: 0x060025CF RID: 9679 RVA: 0x00143529 File Offset: 0x00141729
		public string RoomName { get; set; }

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x060025D0 RID: 9680 RVA: 0x00143532 File Offset: 0x00141732
		// (set) Token: 0x060025D1 RID: 9681 RVA: 0x0014353A File Offset: 0x0014173A
		public string Password { get; set; }

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x060025D2 RID: 9682 RVA: 0x00143543 File Offset: 0x00141743
		// (set) Token: 0x060025D3 RID: 9683 RVA: 0x0014354B File Offset: 0x0014174B
		public int MaxPlayers { get; set; } = 8;

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x060025D4 RID: 9684 RVA: 0x00143554 File Offset: 0x00141754
		// (set) Token: 0x060025D5 RID: 9685 RVA: 0x0014355C File Offset: 0x0014175C
		public bool IsPublic { get; set; } = true;

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x00143565 File Offset: 0x00141765
		// (set) Token: 0x060025D7 RID: 9687 RVA: 0x0014356D File Offset: 0x0014176D
		public string RelayServer { get; set; } = "自动选择";

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x060025D8 RID: 9688 RVA: 0x00143576 File Offset: 0x00141776
		// (set) Token: 0x060025D9 RID: 9689 RVA: 0x0014357E File Offset: 0x0014177E
		public string WorldSettings { get; set; }

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x060025DA RID: 9690 RVA: 0x00143587 File Offset: 0x00141787
		// (set) Token: 0x060025DB RID: 9691 RVA: 0x0014358F File Offset: 0x0014178F
		public FrpNode PreferredFrpNode { get; set; }
	}
}
