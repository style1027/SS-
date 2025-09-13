using System;
using Engine;

namespace Game.Server.EssentialCmd
{
	// Token: 0x02000434 RID: 1076
	public class CmdHelp : AbstractProcessCmd
	{
		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060024E1 RID: 9441 RVA: 0x001404A0 File Offset: 0x0013E6A0
		public override string Cmd
		{
			get
			{
				return "help";
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060024E2 RID: 9442 RVA: 0x001404A7 File Offset: 0x0013E6A7
		public override string Introduce
		{
			get
			{
				return "/help (数字)    -查找命令帮助";
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x060024E3 RID: 9443 RVA: 0x001404AE File Offset: 0x0013E6AE
		public override int AuthLevel
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x060024E4 RID: 9444 RVA: 0x001404B1 File Offset: 0x0013E6B1
		public override DisplayType Display
		{
			get
			{
				return DisplayType.All;
			}
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x001404B4 File Offset: 0x0013E6B4
		public override void ProcessCmd()
		{
			int userAuthLevel = AuthLevelManager.GetUserLevel(this.m_client);
			int page = 0;
			if (this.m_messageDatas.Length > 1 && !int.TryParse(this.m_messageDatas[1], out page))
			{
				page = 0;
			}
			ReadOnlyList<AbstractProcessCmd> processCmdList = CmdManager.GetProcessCmdList();
			int allPage = processCmdList.Count / 5;
			if (allPage < page)
			{
				base.SendMessage("help", "没有命令啦");
				return;
			}
			string message = "";
			for (int num = 0; num < 5; num++)
			{
				int index = page * 5 + num;
				if (index >= processCmdList.Count)
				{
					break;
				}
				AbstractProcessCmd processObj = processCmdList[index];
				if (processObj.Display == DisplayType.All || (processObj.Display == DisplayType.Authority && processObj.AuthLevel <= userAuthLevel) || this.m_isTerminal)
				{
					message = message + "\n" + processCmdList[index].Introduce;
				}
			}
			base.SendMessage(string.Format("help {0} - {1}", page, allPage), message);
		}

		// Token: 0x040018DF RID: 6367
		private const int pageCmdCount = 5;
	}
}
