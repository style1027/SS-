using System;
using Game.NetWork.ModFileService;

namespace Game.NetWork.Packages
{
	// Token: 0x0200046E RID: 1134
	public class ConnectionRejectPackage : IPackage
	{
		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06002700 RID: 9984 RVA: 0x001482BE File Offset: 0x001464BE
		public byte ID
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06002701 RID: 9985 RVA: 0x001482C1 File Offset: 0x001464C1
		// (set) Token: 0x06002702 RID: 9986 RVA: 0x001482C9 File Offset: 0x001464C9
		public Client To { get; set; }

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06002703 RID: 9987 RVA: 0x001482D2 File Offset: 0x001464D2
		// (set) Token: 0x06002704 RID: 9988 RVA: 0x001482DA File Offset: 0x001464DA
		public Client Except { get; set; }

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06002705 RID: 9989 RVA: 0x001482E3 File Offset: 0x001464E3
		// (set) Token: 0x06002706 RID: 9990 RVA: 0x001482EB File Offset: 0x001464EB
		public Client From { get; set; }

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06002707 RID: 9991 RVA: 0x001482F4 File Offset: 0x001464F4
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.NotConnected;
			}
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x001482F7 File Offset: 0x001464F7
		public ConnectionRejectPackage()
		{
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x001482FF File Offset: 0x001464FF
		public ConnectionRejectPackage(string r)
		{
			this.reason = r;
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x0014830E File Offset: 0x0014650E
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			Utils.HandleModDataValidationMessage(this.reason);
			netNode.Stop("[连接拒绝]" + this.reason);
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x00148331 File Offset: 0x00146531
		public void ReadData(PackageStreamReader reader)
		{
			this.reason = reader.ReadString();
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x0014833F File Offset: 0x0014653F
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.reason);
		}

		// Token: 0x040019FB RID: 6651
		public string reason;
	}
}
