using System;

namespace Game.Server.EssentialCmd
{
	// Token: 0x02000439 RID: 1081
	public class CmdStop : AbstractProcessCmd
	{
		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x00140D0A File Offset: 0x0013EF0A
		public override string Cmd
		{
			get
			{
				return "stop";
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06002503 RID: 9475 RVA: 0x00140D11 File Offset: 0x0013EF11
		public override string Introduce
		{
			get
			{
				return "/stop    -关闭服务器";
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06002504 RID: 9476 RVA: 0x00140D18 File Offset: 0x0013EF18
		public override int AuthLevel
		{
			get
			{
				return 99999;
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06002505 RID: 9477 RVA: 0x00140D1F File Offset: 0x0013EF1F
		public override DisplayType Display
		{
			get
			{
				return DisplayType.Authority;
			}
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x00140D22 File Offset: 0x0013EF22
		public override void ProcessCmd()
		{
		}
	}
}
