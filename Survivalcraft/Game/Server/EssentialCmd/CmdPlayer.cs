using System;
using Engine;

namespace Game.Server.EssentialCmd
{
	// Token: 0x02000438 RID: 1080
	public class CmdPlayer : AbstractProcessCmd
	{
		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x00140B98 File Offset: 0x0013ED98
		public override string Cmd
		{
			get
			{
				return "player";
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x060024FC RID: 9468 RVA: 0x00140B9F File Offset: 0x0013ED9F
		public override string Introduce
		{
			get
			{
				return "/player list (数字)    -查看玩家列表";
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x00140BA6 File Offset: 0x0013EDA6
		public override int AuthLevel
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x060024FE RID: 9470 RVA: 0x00140BA9 File Offset: 0x0013EDA9
		public override DisplayType Display
		{
			get
			{
				return DisplayType.All;
			}
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x00140BAC File Offset: 0x0013EDAC
		private void SendHelpMessage()
		{
			string message = "/player list (数字)    -查看玩家列表";
			base.SendMessage("player", message);
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x00140BCC File Offset: 0x0013EDCC
		public override void ProcessCmd()
		{
			if (this.m_messageDatas.Length < 3)
			{
				this.SendHelpMessage();
				return;
			}
			if (this.m_messageDatas[1] == "list")
			{
				if (GameManager.Project != null)
				{
					int page;
					if (!int.TryParse(this.m_messageDatas[2], out page))
					{
						page = 0;
					}
					ReadOnlyList<PlayerData> players = GameManager.Project.FindSubsystem<SubsystemPlayers>().PlayersData;
					int allPage = players.Count / 8;
					if (allPage < page)
					{
						base.SendMessage("auth", "没有命令啦");
						return;
					}
					string message = "";
					for (int num = 0; num < 8; num++)
					{
						int index = page * 8 + num;
						if (index >= players.Count)
						{
							break;
						}
						message = message + string.Format("\n索引:{0} 名称:{1}", index, players[index].Name) + (string.IsNullOrEmpty(players[index].Client.CommunityAccountId) ? "" : (" 社区id:" + players[index].Client.CommunityAccountId));
					}
					base.SendMessage(string.Format("auth {0} - {1}", page, allPage), message);
					return;
				}
			}
			else
			{
				this.SendHelpMessage();
			}
		}

		// Token: 0x040018E0 RID: 6368
		private const int pageCount = 8;
	}
}
