using System;
using System.Net;

namespace Game.NetWork
{
	// Token: 0x0200044F RID: 1103
	public class RoomInfo
	{
		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06002594 RID: 9620 RVA: 0x00142EF8 File Offset: 0x001410F8
		// (set) Token: 0x06002595 RID: 9621 RVA: 0x00142F00 File Offset: 0x00141100
		public string RoomId { get; set; }

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06002596 RID: 9622 RVA: 0x00142F09 File Offset: 0x00141109
		// (set) Token: 0x06002597 RID: 9623 RVA: 0x00142F11 File Offset: 0x00141111
		public string RoomName { get; set; }

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06002598 RID: 9624 RVA: 0x00142F1A File Offset: 0x0014111A
		// (set) Token: 0x06002599 RID: 9625 RVA: 0x00142F22 File Offset: 0x00141122
		public string Password { get; set; }

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x0600259A RID: 9626 RVA: 0x00142F2B File Offset: 0x0014112B
		public bool HasPassword
		{
			get
			{
				return !string.IsNullOrEmpty(this.Password);
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x0600259B RID: 9627 RVA: 0x00142F3B File Offset: 0x0014113B
		// (set) Token: 0x0600259C RID: 9628 RVA: 0x00142F43 File Offset: 0x00141143
		public IPEndPoint LocalEndPoint { get; set; }

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x00142F4C File Offset: 0x0014114C
		// (set) Token: 0x0600259E RID: 9630 RVA: 0x00142F54 File Offset: 0x00141154
		public IPEndPoint PublicEndPoint { get; set; }

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x0600259F RID: 9631 RVA: 0x00142F5D File Offset: 0x0014115D
		// (set) Token: 0x060025A0 RID: 9632 RVA: 0x00142F65 File Offset: 0x00141165
		public int CurrentPlayers { get; set; }

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x060025A1 RID: 9633 RVA: 0x00142F6E File Offset: 0x0014116E
		// (set) Token: 0x060025A2 RID: 9634 RVA: 0x00142F76 File Offset: 0x00141176
		public int MaxPlayers { get; set; }

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x00142F7F File Offset: 0x0014117F
		// (set) Token: 0x060025A4 RID: 9636 RVA: 0x00142F87 File Offset: 0x00141187
		public RoomStatus Status { get; set; }

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x060025A5 RID: 9637 RVA: 0x00142F90 File Offset: 0x00141190
		// (set) Token: 0x060025A6 RID: 9638 RVA: 0x00142F98 File Offset: 0x00141198
		public DateTime CreatedTime { get; set; }

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x00142FA1 File Offset: 0x001411A1
		// (set) Token: 0x060025A8 RID: 9640 RVA: 0x00142FA9 File Offset: 0x001411A9
		public DateTime LastHeartbeat { get; set; }

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x060025A9 RID: 9641 RVA: 0x00142FB2 File Offset: 0x001411B2
		// (set) Token: 0x060025AA RID: 9642 RVA: 0x00142FBA File Offset: 0x001411BA
		public string HostName { get; set; }

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x060025AB RID: 9643 RVA: 0x00142FC3 File Offset: 0x001411C3
		// (set) Token: 0x060025AC RID: 9644 RVA: 0x00142FCB File Offset: 0x001411CB
		public int Ping { get; set; }

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x00142FD4 File Offset: 0x001411D4
		// (set) Token: 0x060025AE RID: 9646 RVA: 0x00142FDC File Offset: 0x001411DC
		public bool IsPublic { get; set; }

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x00142FE5 File Offset: 0x001411E5
		// (set) Token: 0x060025B0 RID: 9648 RVA: 0x00142FED File Offset: 0x001411ED
		public string RelayServer { get; set; }

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x00142FF6 File Offset: 0x001411F6
		// (set) Token: 0x060025B2 RID: 9650 RVA: 0x00142FFE File Offset: 0x001411FE
		public PortMappingStatus MappingStatus { get; set; }

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x060025B3 RID: 9651 RVA: 0x00143007 File Offset: 0x00141207
		// (set) Token: 0x060025B4 RID: 9652 RVA: 0x0014300F File Offset: 0x0014120F
		public ConnectionMethod ConnectionMethod { get; set; }

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x060025B5 RID: 9653 RVA: 0x00143018 File Offset: 0x00141218
		// (set) Token: 0x060025B6 RID: 9654 RVA: 0x00143020 File Offset: 0x00141220
		public string GameVersion { get; set; }

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x00143029 File Offset: 0x00141229
		// (set) Token: 0x060025B8 RID: 9656 RVA: 0x00143031 File Offset: 0x00141231
		public string WorldSettings { get; set; }

		// Token: 0x060025B9 RID: 9657 RVA: 0x0014303C File Offset: 0x0014123C
		public RoomInfo()
		{
			this.RoomId = Guid.NewGuid().ToString();
			this.CreatedTime = DateTime.Now;
			this.LastHeartbeat = DateTime.Now;
			this.Status = RoomStatus.Creating;
			this.MappingStatus = PortMappingStatus.Unknown;
			this.ConnectionMethod = ConnectionMethod.Direct;
			this.GameVersion = VersionsManager.Version;
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x0014309E File Offset: 0x0014129E
		public void UpdateHeartbeat()
		{
			this.LastHeartbeat = DateTime.Now;
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x001430AB File Offset: 0x001412AB
		public bool IsExpired(TimeSpan timeout)
		{
			return DateTime.Now - this.LastHeartbeat > timeout;
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x001430C3 File Offset: 0x001412C3
		public string GetDisplayAddress()
		{
			if (this.PublicEndPoint != null && this.MappingStatus == PortMappingStatus.Success)
			{
				return this.PublicEndPoint.ToString();
			}
			IPEndPoint localEndPoint = this.LocalEndPoint;
			return ((localEndPoint != null) ? localEndPoint.ToString() : null) ?? "未知";
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x001430FD File Offset: 0x001412FD
		public IPEndPoint GetConnectionEndPoint()
		{
			if (this.PublicEndPoint != null && this.MappingStatus == PortMappingStatus.Success)
			{
				return this.PublicEndPoint;
			}
			return this.LocalEndPoint;
		}
	}
}
