using System;
using Game.Server.Plugins;

namespace Game.Server.EssentialCmd
{
	// Token: 0x02000432 RID: 1074
	public class CmdBan : AbstractProcessCmd
	{
		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x060024D3 RID: 9427 RVA: 0x0013FAA7 File Offset: 0x0013DCA7
		public override string Cmd
		{
			get
			{
				return "ban";
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060024D4 RID: 9428 RVA: 0x0013FAAE File Offset: 0x0013DCAE
		public override string Introduce
		{
			get
			{
				return "/ban    -查看封禁相关的命令帮助";
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x060024D5 RID: 9429 RVA: 0x0013FAB5 File Offset: 0x0013DCB5
		public override int AuthLevel
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x060024D6 RID: 9430 RVA: 0x0013FAB9 File Offset: 0x0013DCB9
		public override DisplayType Display
		{
			get
			{
				return DisplayType.Authority;
			}
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x0013FABC File Offset: 0x0013DCBC
		private void SendHelpMessage()
		{
			string message = "\n/ban add (玩家社区id)    -封禁玩家\n/ban remove (玩家社区id)   -解除玩家封禁\n/ban list (数字)    -查看封禁的玩家列表\n/ban ip add (ip地址)    -封禁某个ip，不要带端口号\n/ban ip remove (ip地址)    -解除某个ip的封禁\n/ban ip user (玩家社区id)    -通过玩家社区id封禁玩家所有ip\n/ban ip ruser (玩家社区id)    -通过玩家社区id解除被封禁所有ip的玩家\n/ban ip list (数字)    -查看封禁的ip列表\n/ban ip user list (数字)    -查看被封禁所有ip玩家列表\n/ban indexi (数字)    -通过索引封禁登录玩家所有ip\n/ban indexu (数字)    -通过索引封禁玩家";
			base.SendMessage("ban", message);
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x0013FADC File Offset: 0x0013DCDC
		public override void ProcessCmd()
		{
			if (this.m_messageDatas.Length <= 1)
			{
				this.SendHelpMessage();
				return;
			}
			if (this.m_messageDatas[1] == "add")
			{
				if (this.m_messageDatas.Length < 3)
				{
					base.SendMessage("ban", "/ban add (玩家社区id)    -封禁玩家");
					return;
				}
				if (BanUserPlugin.AddUser(this.m_messageDatas[2]))
				{
					base.SendMessage("ban", "社区id为" + this.m_messageDatas[2] + "的玩家封禁成功");
					return;
				}
				base.SendMessage("ban", "社区id为" + this.m_messageDatas[2] + "的玩家已经在封禁列表里面了");
				return;
			}
			else if (this.m_messageDatas[1] == "remove")
			{
				if (this.m_messageDatas.Length < 3)
				{
					base.SendMessage("ban", "/ban remove (玩家社区id)   -解除玩家封禁");
					return;
				}
				if (BanUserPlugin.RemoveUser(this.m_messageDatas[2]))
				{
					base.SendMessage("ban", "社区id为" + this.m_messageDatas[2] + "的玩家解除封禁成功");
					return;
				}
				base.SendMessage("ban", "社区id为" + this.m_messageDatas[2] + "的玩家没在封禁列表里面");
				return;
			}
			else if (this.m_messageDatas[1] == "list")
			{
				int page = 0;
				if (this.m_messageDatas.Length >= 3 && !int.TryParse(this.m_messageDatas[2], out page))
				{
					page = 0;
				}
				int allPage = BanUserPlugin.banJsonClass.BanUserList.Count / 8;
				if (allPage < page)
				{
					base.SendMessage("ban", "没有数据了");
					return;
				}
				string message = "";
				for (int num = 0; num < 8; num++)
				{
					int index = page * 8 + num;
					if (index >= BanUserPlugin.banJsonClass.BanUserList.Count)
					{
						break;
					}
					message = message + "\n" + BanUserPlugin.banJsonClass.BanUserList[index];
				}
				base.SendMessage(string.Format("被封禁的玩家 {0} - {1}", page, allPage), message);
				return;
			}
			else if (this.m_messageDatas[1] == "ip")
			{
				if (this.m_messageDatas.Length < 4)
				{
					base.SendMessage("ban ip", "\n/ban ip add (ip地址)    -封禁某个ip，不要带端口号\n/ban ip remove (ip地址)    -解除某个ip的封禁\n/ban ip user (玩家社区id)    -通过玩家社区id封禁玩家所有ip\n/ban ip ruser (玩家社区id)    -通过玩家社区id解除被封禁所有ip的玩家\n/ban ip list (数字)    -查看封禁的ip列表\n/ban ip user list (数字)    -查康被封禁所有ip玩家列表");
					return;
				}
				if (this.m_messageDatas[2] == "add")
				{
					if (BanUserPlugin.AddIP(this.m_messageDatas[3]))
					{
						base.SendMessage("ban", "封禁IP " + this.m_messageDatas[3] + " 成功");
						return;
					}
					base.SendMessage("ban", "IP " + this.m_messageDatas[3] + " 已经在封禁列表里面了");
					return;
				}
				else if (this.m_messageDatas[2] == "remove")
				{
					if (BanUserPlugin.RemoveIP(this.m_messageDatas[3]))
					{
						base.SendMessage("ban", "解除封禁IP " + this.m_messageDatas[3] + " 成功");
						return;
					}
					base.SendMessage("ban", "IP " + this.m_messageDatas[3] + " 不在封禁列表里面");
					return;
				}
				else if (this.m_messageDatas[2] == "user")
				{
					if (this.m_messageDatas[3] == "list" && this.m_messageDatas.Length > 4)
					{
						int page2;
						if (!int.TryParse(this.m_messageDatas[4], out page2))
						{
							page2 = 0;
						}
						int allPage2 = BanUserPlugin.banJsonClass.BanUserIpList.Count / 8;
						if (allPage2 < page2)
						{
							base.SendMessage("ban", "没有数据了");
							return;
						}
						string message2 = "";
						for (int num2 = 0; num2 < 8; num2++)
						{
							int index2 = page2 * 8 + num2;
							if (index2 >= BanUserPlugin.banJsonClass.BanUserIpList.Count)
							{
								break;
							}
							message2 = message2 + "\n" + BanUserPlugin.banJsonClass.BanUserIpList[index2];
						}
						base.SendMessage(string.Format("被封禁所有IP的玩家 {0} - {1}", page2, allPage2), message2);
						return;
					}
					else
					{
						if (BanUserPlugin.AddBanIPUser(this.m_messageDatas[3]))
						{
							base.SendMessage("ban", "社区id为" + this.m_messageDatas[3] + "的玩家的所有ip封禁成功");
							return;
						}
						base.SendMessage("ban", "社区id为" + this.m_messageDatas[3] + "的玩家已经在封禁所有ip的玩家列表里面");
						return;
					}
				}
				else if (this.m_messageDatas[2] == "list")
				{
					int page3;
					if (!int.TryParse(this.m_messageDatas[3], out page3))
					{
						page3 = 0;
					}
					int allPage3 = BanUserPlugin.banJsonClass.BanIpList.Count / 8;
					if (allPage3 < page3)
					{
						base.SendMessage("ban", "没有数据了");
						return;
					}
					string message3 = "";
					for (int num3 = 0; num3 < 8; num3++)
					{
						int index3 = page3 * 8 + num3;
						if (index3 >= BanUserPlugin.banJsonClass.BanIpList.Count)
						{
							break;
						}
						message3 = message3 + "\n" + BanUserPlugin.banJsonClass.BanIpList[index3];
					}
					base.SendMessage(string.Format("被封禁的IP {0} - {1}", page3, allPage3), message3);
					return;
				}
				else
				{
					if (!(this.m_messageDatas[2] == "ruser"))
					{
						base.SendMessage("ban ip", "\n/ban ip add (ip地址)    -封禁某个ip，不要带端口号\n/ban ip remove (ip地址)    -解除某个ip的封禁\n/ban ip user (玩家社区id)    -通过社区id封禁玩家所有ip\n/ban ip ruser (玩家社区id)    -通过社区id解除被封禁所有ip的玩家\n/ban ip list (数字)    -查看封禁的ip列表\n/ban ip user list (数字)    -查康被封禁所有ip玩家列表");
						return;
					}
					if (BanUserPlugin.RemoveBanIPUser(this.m_messageDatas[3]))
					{
						base.SendMessage("ban", "社区id为" + this.m_messageDatas[3] + "的玩家的所有ip解除成功");
						return;
					}
					base.SendMessage("ban", "社区id为" + this.m_messageDatas[3] + "的玩家不在封禁所有ip的玩家列表里面");
					return;
				}
			}
			else if (this.m_messageDatas[1] == "indexi")
			{
				if (this.m_messageDatas.Length < 3)
				{
					base.SendMessage("ban", "/ban indexi (数字)    -通过索引封禁登录玩家所有ip");
					return;
				}
				int index4;
				if (!int.TryParse(this.m_messageDatas[2], out index4))
				{
					base.SendMessage("ban", "/ban indexi (数字)    -通过索引封禁登录玩家所有ip");
					return;
				}
				if (BanUserPlugin.AddBanIPUserIndex(index4))
				{
					base.SendMessage("ban", "封禁对应的玩家成功");
					return;
				}
				base.SendMessage("ban", "封禁失败，该玩家可能已经在封禁列表里面了");
				return;
			}
			else
			{
				if (!(this.m_messageDatas[1] == "indexu"))
				{
					this.SendHelpMessage();
					return;
				}
				if (this.m_messageDatas.Length < 3)
				{
					base.SendMessage("ban", "/ban indexu (数字)    -通过索引封禁玩家");
					return;
				}
				int index5;
				if (!int.TryParse(this.m_messageDatas[2], out index5))
				{
					base.SendMessage("ban", "/ban indexu (数字)    -通过索引封禁玩家");
					return;
				}
				if (BanUserPlugin.AddUserIndex(index5))
				{
					base.SendMessage("ban", "封禁对应的玩家所有IP成功");
					return;
				}
				base.SendMessage("ban", "封禁失败，该玩家可能已经在封禁列表里面了");
				return;
			}
		}

		// Token: 0x040018DE RID: 6366
		private const int pageCount = 8;
	}
}
