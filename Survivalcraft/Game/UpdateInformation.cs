using System;

namespace Game
{
	// Token: 0x0200014A RID: 330
	public class UpdateInformation
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00025D3F File Offset: 0x00023F3F
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x00025D47 File Offset: 0x00023F47
		public bool NeedUpdate { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x00025D50 File Offset: 0x00023F50
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x00025D58 File Offset: 0x00023F58
		public bool NoRelease { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00025D61 File Offset: 0x00023F61
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x00025D69 File Offset: 0x00023F69
		public string UpdateMessage { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00025D72 File Offset: 0x00023F72
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x00025D7A File Offset: 0x00023F7A
		public string UpdateUrl { get; set; }
	}
}
