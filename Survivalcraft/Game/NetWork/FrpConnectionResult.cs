using System;

namespace Game.NetWork
{
	// Token: 0x0200045A RID: 1114
	public class FrpConnectionResult
	{
		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x00143782 File Offset: 0x00141982
		// (set) Token: 0x060025FF RID: 9727 RVA: 0x0014378A File Offset: 0x0014198A
		public bool Success { get; set; }

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06002600 RID: 9728 RVA: 0x00143793 File Offset: 0x00141993
		// (set) Token: 0x06002601 RID: 9729 RVA: 0x0014379B File Offset: 0x0014199B
		public string PublicAddress { get; set; }

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06002602 RID: 9730 RVA: 0x001437A4 File Offset: 0x001419A4
		// (set) Token: 0x06002603 RID: 9731 RVA: 0x001437AC File Offset: 0x001419AC
		public int PublicPort { get; set; }

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06002604 RID: 9732 RVA: 0x001437B5 File Offset: 0x001419B5
		// (set) Token: 0x06002605 RID: 9733 RVA: 0x001437BD File Offset: 0x001419BD
		public FrpError Error { get; set; }

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06002606 RID: 9734 RVA: 0x001437C6 File Offset: 0x001419C6
		// (set) Token: 0x06002607 RID: 9735 RVA: 0x001437CE File Offset: 0x001419CE
		public string TunnelId { get; set; }

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06002608 RID: 9736 RVA: 0x001437D7 File Offset: 0x001419D7
		// (set) Token: 0x06002609 RID: 9737 RVA: 0x001437DF File Offset: 0x001419DF
		public FrpNode Node { get; set; }

		// Token: 0x0600260A RID: 9738 RVA: 0x001437E8 File Offset: 0x001419E8
		public static FrpConnectionResult CreateSuccess(string publicAddress, int publicPort, string tunnelId, FrpNode node)
		{
			return new FrpConnectionResult
			{
				Success = true,
				PublicAddress = publicAddress,
				PublicPort = publicPort,
				TunnelId = tunnelId,
				Node = node
			};
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x00143812 File Offset: 0x00141A12
		public static FrpConnectionResult CreateFailure(FrpError error)
		{
			return new FrpConnectionResult
			{
				Success = false,
				Error = error
			};
		}
	}
}
