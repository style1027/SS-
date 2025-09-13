using System;

namespace Game.NetWork
{
	// Token: 0x02000455 RID: 1109
	public class RoomCreationResult
	{
		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x060025DD RID: 9693 RVA: 0x001435B9 File Offset: 0x001417B9
		// (set) Token: 0x060025DE RID: 9694 RVA: 0x001435C1 File Offset: 0x001417C1
		public bool Success { get; set; }

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x060025DF RID: 9695 RVA: 0x001435CA File Offset: 0x001417CA
		// (set) Token: 0x060025E0 RID: 9696 RVA: 0x001435D2 File Offset: 0x001417D2
		public RoomInfo Room { get; set; }

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x060025E1 RID: 9697 RVA: 0x001435DB File Offset: 0x001417DB
		// (set) Token: 0x060025E2 RID: 9698 RVA: 0x001435E3 File Offset: 0x001417E3
		public string ErrorMessage { get; set; }

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x060025E3 RID: 9699 RVA: 0x001435EC File Offset: 0x001417EC
		// (set) Token: 0x060025E4 RID: 9700 RVA: 0x001435F4 File Offset: 0x001417F4
		public string ManualConfigGuide { get; set; }
	}
}
