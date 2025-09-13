using System;

namespace Game.Server.EssentialCmd
{
	// Token: 0x02000431 RID: 1073
	public class CmdAuth : AbstractProcessCmd
	{
		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x060024CD RID: 9421 RVA: 0x0013F7E0 File Offset: 0x0013D9E0
		public override string Cmd
		{
			get
			{
				return "auth";
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x060024CE RID: 9422 RVA: 0x0013F7E7 File Offset: 0x0013D9E7
		public override string Introduce
		{
			get
			{
				return "/auth help    -查看权限相关命令帮助";
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x060024CF RID: 9423 RVA: 0x0013F7EE File Offset: 0x0013D9EE
		public override int AuthLevel
		{
			get
			{
				return 500;
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x060024D0 RID: 9424 RVA: 0x0013F7F5 File Offset: 0x0013D9F5
		public override DisplayType Display
		{
			get
			{
				return DisplayType.Authority;
			}
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x0013F7F8 File Offset: 0x0013D9F8
		private void SendHelpMessage()
		{
			string message = "\n/auth set (玩家社区id) (数字)    -设置玩家权限等级\n/auth get (玩家社区id)    -查看玩家权限等级\n/auth iset (数字) (数字)    -设置对应索引玩家权限等级\n/auth iget (数字)    -查看对应索引玩家权限等级";
			base.SendMessage("auth", message);
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x0013F818 File Offset: 0x0013DA18
		public override void ProcessCmd()
		{
			if (this.m_messageDatas.Length < 3)
			{
				this.SendHelpMessage();
				return;
			}
			if (this.m_messageDatas[1] == "set")
			{
				if (this.m_messageDatas.Length < 4)
				{
					base.SendMessage("auth", "/auth set (玩家社区id) (数字)    -设置玩家权限等级");
					return;
				}
				int level;
				if (!int.TryParse(this.m_messageDatas[3], out level))
				{
					base.SendMessage("auth", "/auth set (玩家社区id) (数字)    -设置玩家权限等级");
					return;
				}
				AuthLevelManager.SetUserLevel(this.m_messageDatas[2], level);
				base.SendMessage("auth", string.Format("社区id为{0}的玩家权限等级成功设置为 {1}", this.m_messageDatas[2], level));
				return;
			}
			else
			{
				if (this.m_messageDatas[1] == "get")
				{
					int level2 = AuthLevelManager.GetUserLevel(this.m_messageDatas[2]);
					base.SendMessage("auth", string.Format("社区id为{0}的玩家的权限等级为 :{1}", this.m_messageDatas[2], level2));
					return;
				}
				if (this.m_messageDatas[1] == "iset")
				{
					if (this.m_messageDatas.Length < 4)
					{
						base.SendMessage("auth", "/auth iset (数字) (数字)   -设置对应索引玩家权限等级");
						return;
					}
					int index;
					int level3;
					if (!int.TryParse(this.m_messageDatas[2], out index) || !int.TryParse(this.m_messageDatas[3], out level3))
					{
						base.SendMessage("auth", "/auth iset (数字) (数字)    -设置玩家权限等级");
						return;
					}
					if (GameManager.Project != null)
					{
						SubsystemPlayers subsystemPlayers = GameManager.Project.FindSubsystem<SubsystemPlayers>();
						if (subsystemPlayers != null && subsystemPlayers.PlayersData.Count > index)
						{
							string playerName = subsystemPlayers.PlayersData[index].Name;
							AuthLevelManager.SetUserLevel(playerName, level3);
							base.SendMessage("auth", string.Format("社区id为{0}的玩家的权限等级为 {1}", this.m_messageDatas[2], level3));
							return;
						}
					}
					base.SendMessage("auth", "设置失败");
					return;
				}
				else
				{
					if (!(this.m_messageDatas[1] == "iget"))
					{
						this.SendHelpMessage();
						return;
					}
					int index2;
					if (!int.TryParse(this.m_messageDatas[2], out index2))
					{
						base.SendMessage("auth", "/auth iget (数字)    -查看对应索引玩家权限等级");
						return;
					}
					if (GameManager.Project != null)
					{
						SubsystemPlayers subsystemPlayers2 = GameManager.Project.FindSubsystem<SubsystemPlayers>();
						if (subsystemPlayers2 != null && subsystemPlayers2.PlayersData.Count > index2)
						{
							string id = subsystemPlayers2.PlayersData[index2].Client.CommunityAccountId;
							int level4 = AuthLevelManager.GetUserLevel(id);
							base.SendMessage("auth", string.Format("社区id为{0}的玩家的权限等级为 :{1}", id, level4));
							return;
						}
					}
					base.SendMessage("auth", "获取失败");
					return;
				}
			}
		}

		// Token: 0x040018DD RID: 6365
		private const int pageCmdCount = 8;
	}
}
