using System;

namespace Game.NetWork
{
	// Token: 0x02000456 RID: 1110
	public class FrpNode
	{
		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x060025E6 RID: 9702 RVA: 0x00143605 File Offset: 0x00141805
		// (set) Token: 0x060025E7 RID: 9703 RVA: 0x0014360D File Offset: 0x0014180D
		public string Name { get; set; }

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x060025E8 RID: 9704 RVA: 0x00143616 File Offset: 0x00141816
		// (set) Token: 0x060025E9 RID: 9705 RVA: 0x0014361E File Offset: 0x0014181E
		public string ServerAddr { get; set; }

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x060025EA RID: 9706 RVA: 0x00143627 File Offset: 0x00141827
		// (set) Token: 0x060025EB RID: 9707 RVA: 0x0014362F File Offset: 0x0014182F
		public int ServerPort { get; set; }

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x060025EC RID: 9708 RVA: 0x00143638 File Offset: 0x00141838
		// (set) Token: 0x060025ED RID: 9709 RVA: 0x00143640 File Offset: 0x00141840
		public string Region { get; set; }

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x00143649 File Offset: 0x00141849
		// (set) Token: 0x060025EF RID: 9711 RVA: 0x00143651 File Offset: 0x00141851
		public int Ping { get; set; } = -1;

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060025F0 RID: 9712 RVA: 0x0014365A File Offset: 0x0014185A
		// (set) Token: 0x060025F1 RID: 9713 RVA: 0x00143662 File Offset: 0x00141862
		public string Token { get; set; }

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060025F2 RID: 9714 RVA: 0x0014366B File Offset: 0x0014186B
		// (set) Token: 0x060025F3 RID: 9715 RVA: 0x00143673 File Offset: 0x00141873
		public bool IsAvailable { get; set; } = true;

		// Token: 0x060025F4 RID: 9716 RVA: 0x0014367C File Offset: 0x0014187C
		public FrpNode()
		{
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x00143692 File Offset: 0x00141892
		public FrpNode(string name, string serverAddr, int serverPort, string region, string token = "")
		{
			this.Name = name;
			this.ServerAddr = serverAddr;
			this.ServerPort = serverPort;
			this.Region = region;
			this.Token = token;
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x001436D0 File Offset: 0x001418D0
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				this.Name,
				" (",
				this.Region,
				") - ",
				(this.Ping > 0) ? string.Format("{0}ms", this.Ping) : "未测试"
			});
		}
	}
}
