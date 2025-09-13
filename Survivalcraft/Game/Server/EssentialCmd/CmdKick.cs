using System;
using Engine;
using Game.NetWork;

namespace Game.Server.EssentialCmd
{
	// Token: 0x02000436 RID: 1078
	public class CmdKick : AbstractProcessCmd
	{
		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x060024ED RID: 9453 RVA: 0x001406AB File Offset: 0x0013E8AB
		public override string Cmd
		{
			get
			{
				return "kick";
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x060024EE RID: 9454 RVA: 0x001406B2 File Offset: 0x0013E8B2
		public override string Introduce
		{
			get
			{
				return "/kick    -查看踢出玩家相关的命令";
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x060024EF RID: 9455 RVA: 0x001406B9 File Offset: 0x0013E8B9
		public override int AuthLevel
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x060024F0 RID: 9456 RVA: 0x001406BD File Offset: 0x0013E8BD
		public override DisplayType Display
		{
			get
			{
				return DisplayType.Authority;
			}
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x001406C0 File Offset: 0x0013E8C0
		private void SendHelpMessage()
		{
			string message = "\n/kick user (玩家) (原因)    -将玩家踢出服务器\n/kick ip (玩家) (原因)    -将该ip下的玩家全部踢出服务器\n/kick index (数字) (原因)    -将该索引的玩家踢掉";
			base.SendMessage("kick", message);
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x001406E0 File Offset: 0x0013E8E0
		public override void ProcessCmd()
		{
			if (this.m_messageDatas.Length < 3)
			{
				this.SendHelpMessage();
				return;
			}
			if (this.m_messageDatas[1] == "user")
			{
				if (GameManager.Project != null)
				{
					foreach (PlayerData player in GameManager.Project.FindSubsystem<SubsystemPlayers>().PlayersData)
					{
						if (player.Name == this.m_messageDatas[2])
						{
							string message = "你已被踢出服务器";
							if (this.m_messageDatas.Length >= 4)
							{
								message = this.m_messageDatas[3];
							}
							CommonLib.Net.RemoveClient(player.Client, message);
							base.SendMessage("kick", "成功踢出玩家 " + this.m_messageDatas[2]);
							return;
						}
					}
				}
				base.SendMessage("kick", "踢出失败");
				return;
			}
			if (this.m_messageDatas[1] == "ip")
			{
				if (GameManager.Project != null)
				{
					ReadOnlyList<PlayerData> playersData = GameManager.Project.FindSubsystem<SubsystemPlayers>().PlayersData;
					int num = 0;
					foreach (PlayerData player2 in playersData)
					{
						if (player2.Client.Peer.EndPoint.Address.ToString() == this.m_messageDatas[2])
						{
							string message2 = "你已被踢出服务器";
							if (this.m_messageDatas.Length >= 4)
							{
								message2 = this.m_messageDatas[3];
							}
							CommonLib.Net.RemoveClient(player2.Client, message2);
							num++;
						}
					}
					base.SendMessage("kick", string.Format("成功 {0} 个玩家", num));
					return;
				}
				base.SendMessage("kick", "踢出失败");
				return;
			}
			else if (this.m_messageDatas[1] == "index")
			{
				int index;
				if (!int.TryParse(this.m_messageDatas[2], out index))
				{
					base.SendMessage("kick", "/kick index (数字) (原因)    -将该索引的玩家踢掉");
					return;
				}
				if (GameManager.Project != null)
				{
					ReadOnlyList<PlayerData> playersData2 = GameManager.Project.FindSubsystem<SubsystemPlayers>().PlayersData;
					if (playersData2.Count > index)
					{
						string message3 = "你已被踢出服务器";
						if (this.m_messageDatas.Length >= 4)
						{
							message3 = this.m_messageDatas[3];
						}
						CommonLib.Net.RemoveClient(playersData2[index].Client, message3);
						base.SendMessage("kick", "成功踢出玩家 " + playersData2[index].Name);
						return;
					}
				}
				base.SendMessage("kick", "踢出失败");
				return;
			}
			else
			{
				this.SendHelpMessage();
			}
		}
	}
}
