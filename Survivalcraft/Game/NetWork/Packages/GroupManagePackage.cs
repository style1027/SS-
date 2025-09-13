using System;
using System.Collections.Generic;
using Engine;

namespace Game.NetWork.Packages
{
	// Token: 0x02000475 RID: 1141
	public class GroupManagePackage : IPackage
	{
		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06002779 RID: 10105 RVA: 0x0014AE69 File Offset: 0x00149069
		public byte ID
		{
			get
			{
				return 37;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x0600277A RID: 10106 RVA: 0x0014AE6D File Offset: 0x0014906D
		// (set) Token: 0x0600277B RID: 10107 RVA: 0x0014AE75 File Offset: 0x00149075
		public Client To { get; set; }

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x0600277C RID: 10108 RVA: 0x0014AE7E File Offset: 0x0014907E
		// (set) Token: 0x0600277D RID: 10109 RVA: 0x0014AE86 File Offset: 0x00149086
		public Client Except { get; set; }

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x0600277E RID: 10110 RVA: 0x0014AE8F File Offset: 0x0014908F
		// (set) Token: 0x0600277F RID: 10111 RVA: 0x0014AE97 File Offset: 0x00149097
		public Client From { get; set; }

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06002780 RID: 10112 RVA: 0x0014AEA0 File Offset: 0x001490A0
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x0014AEA3 File Offset: 0x001490A3
		public GroupManagePackage()
		{
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x0014AEAB File Offset: 0x001490AB
		public GroupManagePackage(Guid from, string name, bool r)
		{
			this.Command = GroupManagePackage.CommandType.CreateGroup;
			this.fromPlayer = from;
			this.result = r;
			this.groupName = name;
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x0014AECF File Offset: 0x001490CF
		public GroupManagePackage(Guid groupKey, Guid from, bool joinOrExit)
		{
			this.Command = (joinOrExit ? GroupManagePackage.CommandType.JoinGroup : GroupManagePackage.CommandType.ExitGroup);
			this.fromPlayer = from;
			this.groupKey = groupKey;
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x0014AEF2 File Offset: 0x001490F2
		public GroupManagePackage(Guid groupKey, Guid from, Guid to, bool isInvite = true)
		{
			this.Command = (isInvite ? GroupManagePackage.CommandType.InviteJoinGroup : GroupManagePackage.CommandType.RequestJoinGroup);
			this.fromPlayer = from;
			this.toPlayer = to;
			this.groupKey = groupKey;
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x0014AF20 File Offset: 0x00149120
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<GroupManagePackage.CommandType>(this.Command);
			switch (this.Command)
			{
			case GroupManagePackage.CommandType.CreateGroup:
				writer.Write(this.fromPlayer);
				writer.Write(this.result);
				writer.Write(this.groupName);
				return;
			case GroupManagePackage.CommandType.RequestJoinGroup:
			case GroupManagePackage.CommandType.InviteJoinGroup:
				writer.Write(this.toPlayer);
				writer.Write(this.fromPlayer);
				writer.Write(this.groupKey);
				return;
			case GroupManagePackage.CommandType.JoinGroup:
			case GroupManagePackage.CommandType.ExitGroup:
				writer.Write(this.fromPlayer);
				writer.Write(this.groupKey);
				break;
			case GroupManagePackage.CommandType.RenameGroup:
				break;
			default:
				return;
			}
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x0014AFC4 File Offset: 0x001491C4
		public void ReadData(PackageStreamReader reader)
		{
			this.Command = reader.ReadEnum<GroupManagePackage.CommandType>();
			switch (this.Command)
			{
			case GroupManagePackage.CommandType.CreateGroup:
				this.fromPlayer = reader.ReadGuid();
				this.result = reader.ReadBoolean();
				this.groupName = reader.ReadString();
				return;
			case GroupManagePackage.CommandType.RequestJoinGroup:
			case GroupManagePackage.CommandType.InviteJoinGroup:
				this.toPlayer = reader.ReadGuid();
				this.fromPlayer = reader.ReadGuid();
				this.groupKey = reader.ReadGuid();
				return;
			case GroupManagePackage.CommandType.JoinGroup:
			case GroupManagePackage.CommandType.ExitGroup:
				this.fromPlayer = reader.ReadGuid();
				this.groupKey = reader.ReadGuid();
				break;
			case GroupManagePackage.CommandType.RenameGroup:
				break;
			default:
				return;
			}
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x0014B068 File Offset: 0x00149268
		public static void CreateGroup(bool isServer, SubsystemPlayers subsystemPlayers, NetNode netNode, Guid fromPlayer, string groupName)
		{
			PlayerData pl = subsystemPlayers.PlayersData.Find((PlayerData p) => p.PlayerGUID == fromPlayer);
			bool flag = pl != null && pl.IsMainPlayer;
			if (flag)
			{
				DialogsManager.HideLoaddingDialogs();
			}
			if (pl != null)
			{
				if (pl.GroupKey != string.Empty)
				{
					string msg = "你已在队伍中!";
					if (isServer && pl != null && pl.Client != null)
					{
						netNode.QueuePackage(new GroupManagePackage(fromPlayer, groupName, false)
						{
							To = pl.Client
						});
					}
					if (flag)
					{
						DialogsManager.Alert(msg, pl.GameWidget.GuiWidget);
					}
				}
				else
				{
					string msg2 = "创建队伍成功";
					subsystemPlayers.CreateGroup(pl, groupName);
					if (isServer)
					{
						netNode.QueuePackage(new GroupManagePackage(fromPlayer, groupName, true));
					}
					if (flag)
					{
						DialogsManager.Alert(msg2, pl.GameWidget.GuiWidget);
					}
				}
			}
			else
			{
				string str = "服务器上不存在玩家";
				Guid guid = fromPlayer;
				string msg3 = str + guid.ToString();
				if (isServer && pl != null && pl.Client != null)
				{
					netNode.QueuePackage(new GroupManagePackage(fromPlayer, groupName, false)
					{
						To = pl.Client
					});
				}
				if (flag)
				{
					DialogsManager.Alert(msg3, pl.GameWidget.GuiWidget);
				}
			}
			if (flag)
			{
				pl.GameWidget.NetPanelWidget.RefreshView();
			}
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x0014B1E0 File Offset: 0x001493E0
		public static void ExitGroup(bool isServer, SubsystemPlayers subsystemPlayers, NetNode netNode, Guid fromPlayer, Guid groupKey)
		{
			ReadOnlyList<PlayerData> playersData = subsystemPlayers.PlayersData;
			PlayerData pl = playersData.Find((PlayerData p) => p.PlayerGUID == fromPlayer);
			bool flag = pl != null && pl.IsMainPlayer;
			if (flag)
			{
				DialogsManager.HideLoaddingDialogs();
			}
			SubsystemPlayers.Group group;
			if (subsystemPlayers.ServerGroups.TryGetValue(groupKey.ToString(), out group))
			{
				List<Guid> notifyList = new List<Guid>();
				notifyList.AddRange(group.members);
				if (fromPlayer == groupKey)
				{
					using (List<Guid>.Enumerator enumerator = group.members.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Guid g = enumerator.Current;
							playersData = subsystemPlayers.PlayersData;
							PlayerData pl2 = playersData.Find((PlayerData p) => p.PlayerGUID == g);
							if (pl2 != null)
							{
								pl2.GroupKey = string.Empty;
							}
						}
					}
					subsystemPlayers.ServerGroups.Remove(groupKey.ToString());
				}
				else if (pl != null)
				{
					pl.GroupKey = string.Empty;
					group.members.Remove(fromPlayer);
				}
				if (isServer)
				{
					netNode.QueuePackage(new GroupManagePackage(groupKey, fromPlayer, false));
				}
				if (flag)
				{
					DialogsManager.Alert("退出队伍成功", pl.GameWidget.GuiWidget);
				}
				using (List<Guid>.Enumerator enumerator2 = notifyList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Guid i = enumerator2.Current;
						playersData = subsystemPlayers.PlayersData;
						PlayerData pl3 = playersData.Find((PlayerData p) => p.IsMainPlayer);
						if (pl3 != null)
						{
							pl3.GameWidget.NetPanelWidget.RefreshView();
						}
					}
					return;
				}
			}
			string str = "不存在队伍";
			Guid guid = groupKey;
			string msg = str + guid.ToString();
			if (flag)
			{
				DialogsManager.Alert(msg, pl.GameWidget.GuiWidget);
			}
			if (isServer && pl != null && pl.Client != null)
			{
				netNode.QueuePackage(new GroupManagePackage(groupKey, fromPlayer, false)
				{
					To = pl.Client
				});
			}
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x0014B43C File Offset: 0x0014963C
		public static void JoinGroup(bool isServer, SubsystemPlayers subsystemPlayers, NetNode netNode, Guid fromPlayer, Guid groupKey)
		{
			ReadOnlyList<PlayerData> playersData = subsystemPlayers.PlayersData;
			PlayerData pl = playersData.Find((PlayerData p) => p.PlayerGUID == fromPlayer);
			bool flag = pl != null && pl.IsMainPlayer;
			if (flag)
			{
				DialogsManager.HideLoaddingDialogs();
			}
			SubsystemPlayers.Group group;
			if (subsystemPlayers.ServerGroups.TryGetValue(groupKey.ToString(), out group))
			{
				if (group.members.Contains(fromPlayer))
				{
					string msg = "你已在队伍[" + group.Name + "]中";
					if (flag)
					{
						DialogsManager.Alert(msg, pl.GameWidget.GuiWidget);
					}
					if (isServer && pl != null && pl.Client != null)
					{
						netNode.QueuePackage(new GroupManagePackage(groupKey, fromPlayer, true)
						{
							To = pl.Client
						});
						return;
					}
					return;
				}
				else
				{
					group.members.Add(fromPlayer);
					pl.GroupKey = groupKey.ToString();
					string msg2 = "你已成功加入队伍[" + group.Name + "]中";
					if (isServer && pl != null && pl.Client != null)
					{
						netNode.QueuePackage(new GroupManagePackage(groupKey, fromPlayer, true));
					}
					if (flag)
					{
						DialogsManager.Alert(msg2, pl.GameWidget.GuiWidget);
					}
					using (List<Guid>.Enumerator enumerator = group.members.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Guid i = enumerator.Current;
							playersData = subsystemPlayers.PlayersData;
							PlayerData pl2 = playersData.Find((PlayerData p) => p.IsMainPlayer);
							if (pl2 != null)
							{
								pl2.GameWidget.NetPanelWidget.RefreshView();
							}
						}
						return;
					}
				}
			}
			string str = "不存在队伍";
			Guid guid = groupKey;
			string msg3 = str + guid.ToString();
			if (flag)
			{
				DialogsManager.Alert(msg3, pl.GameWidget.GuiWidget);
			}
			if (isServer && pl != null && pl.Client != null)
			{
				netNode.QueuePackage(new GroupManagePackage(groupKey, fromPlayer, true)
				{
					To = pl.Client
				});
			}
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x0014B688 File Offset: 0x00149888
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemPlayers subsystemPlayers = projectNet.FindSubsystem<SubsystemPlayers>();
			switch (this.Command)
			{
			case GroupManagePackage.CommandType.CreateGroup:
				GroupManagePackage.CreateGroup(isServer, subsystemPlayers, netNode, this.fromPlayer, this.groupName);
				return;
			case GroupManagePackage.CommandType.RequestJoinGroup:
			{
				SubsystemPlayers.Group fromGroup2;
				if (subsystemPlayers.ServerGroups.TryGetValue(this.groupKey.ToString(), out fromGroup2))
				{
					PlayerData fromPlayerData = subsystemPlayers.PlayersData.Find((PlayerData p) => p.PlayerGUID == this.fromPlayer);
					PlayerData toPlayerData = subsystemPlayers.PlayersData.Find((PlayerData p) => p.PlayerGUID == this.toPlayer);
					if (fromPlayerData != null && toPlayerData != null && toPlayerData.IsMainPlayer)
					{
						CheckboxWidget checkboxWidget = new CheckboxWidget();
						checkboxWidget.Text = "不再接收此消息";
						checkboxWidget.HorizontalAlignment = WidgetAlignment.Center;
						checkboxWidget.Margin = new Vector2(0f, 40f);
						DialogsManager.Confirm(string.Format("{0}申请加入你的队伍，是否同意?", fromPlayerData.Name), delegate(MessageDialogButton btn)
						{
							if (btn == MessageDialogButton.Button1)
							{
								if (isServer)
								{
									GroupManagePackage.JoinGroup(isServer, subsystemPlayers, netNode, fromPlayerData.PlayerGUID, this.groupKey);
									return;
								}
								toPlayerData.GameWidget.NetPanelWidget.RefreshView();
								netNode.QueuePackage(new GroupManagePackage(this.groupKey, fromPlayerData.PlayerGUID, true));
							}
						}, null);
					}
					if (isServer)
					{
						this.Except = this.From;
						netNode.QueuePackage(this);
						return;
					}
				}
				break;
			}
			case GroupManagePackage.CommandType.InviteJoinGroup:
			{
				SubsystemPlayers.Group fromGroup3;
				if (subsystemPlayers.ServerGroups.TryGetValue(this.groupKey.ToString(), out fromGroup3))
				{
					PlayerData fromPlayerData2 = subsystemPlayers.PlayersData.Find((PlayerData p) => p.PlayerGUID == this.fromPlayer);
					PlayerData toPlayerData = subsystemPlayers.PlayersData.Find((PlayerData p) => p.PlayerGUID == this.toPlayer);
					if (fromPlayerData2 != null && toPlayerData != null && toPlayerData.IsMainPlayer)
					{
						CheckboxWidget checkboxWidget2 = new CheckboxWidget();
						checkboxWidget2.Text = "不再接收此消息";
						checkboxWidget2.HorizontalAlignment = WidgetAlignment.Center;
						checkboxWidget2.Margin = new Vector2(0f, 40f);
						DialogsManager.Confirm(string.Format("{0}想邀请你加入队伍{1}，是否同意?", fromPlayerData2.Name, fromGroup3.Name), delegate(MessageDialogButton btn)
						{
							if (btn == MessageDialogButton.Button1)
							{
								if (isServer)
								{
									GroupManagePackage.JoinGroup(isServer, subsystemPlayers, netNode, this.toPlayer, this.groupKey);
									return;
								}
								toPlayerData.GameWidget.NetPanelWidget.RefreshView();
								netNode.QueuePackage(new GroupManagePackage(this.groupKey, this.toPlayer, true));
							}
						}, null);
					}
					if (isServer)
					{
						this.Except = this.From;
						netNode.QueuePackage(this);
						return;
					}
				}
				break;
			}
			case GroupManagePackage.CommandType.JoinGroup:
				GroupManagePackage.JoinGroup(isServer, subsystemPlayers, netNode, this.fromPlayer, this.groupKey);
				return;
			case GroupManagePackage.CommandType.ExitGroup:
				GroupManagePackage.ExitGroup(isServer, subsystemPlayers, netNode, this.fromPlayer, this.groupKey);
				break;
			case GroupManagePackage.CommandType.RenameGroup:
				break;
			default:
				return;
			}
		}

		// Token: 0x04001A37 RID: 6711
		private GroupManagePackage.CommandType Command;

		// Token: 0x04001A38 RID: 6712
		private string groupName;

		// Token: 0x04001A39 RID: 6713
		private Guid fromPlayer;

		// Token: 0x04001A3A RID: 6714
		private Guid toPlayer;

		// Token: 0x04001A3B RID: 6715
		private Guid groupKey;

		// Token: 0x04001A3C RID: 6716
		private bool result;

		// Token: 0x02000768 RID: 1896
		public enum CommandType
		{
			// Token: 0x040024BC RID: 9404
			CreateGroup,
			// Token: 0x040024BD RID: 9405
			RequestJoinGroup,
			// Token: 0x040024BE RID: 9406
			InviteJoinGroup,
			// Token: 0x040024BF RID: 9407
			JoinGroup,
			// Token: 0x040024C0 RID: 9408
			ExitGroup,
			// Token: 0x040024C1 RID: 9409
			RenameGroup
		}
	}
}
