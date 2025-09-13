using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game.Server.EssentialCmd
{
	// Token: 0x0200043C RID: 1084
	public class CmdTp : AbstractProcessCmd
	{
		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06002515 RID: 9493 RVA: 0x00141000 File Offset: 0x0013F200
		public override string Cmd
		{
			get
			{
				return "tp";
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06002516 RID: 9494 RVA: 0x00141007 File Offset: 0x0013F207
		public override string Introduce
		{
			get
			{
				return "/tp    -查看传送相关的命令帮助";
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06002517 RID: 9495 RVA: 0x0014100E File Offset: 0x0013F20E
		public override int AuthLevel
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06002518 RID: 9496 RVA: 0x00141011 File Offset: 0x0013F211
		public override DisplayType Display
		{
			get
			{
				return DisplayType.All;
			}
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x00141014 File Offset: 0x0013F214
		private void SendHelpMessage()
		{
			string message = "\n/tp to (玩家)    -传送到该玩家的位置上\n/tp to (玩家1) (玩家2)    -将玩家1传送到玩家2的位置\n/tp to (x) (y) (x)    -传送至对应的位置\n/tp to (玩家) (x) (y) (z)    -传送玩家到对应的位置\n/tp replace (玩家1) (玩家2)    -玩家1和玩家2替换位置";
			base.SendMessage("tp", message);
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x00141034 File Offset: 0x0013F234
		public override void ProcessCmd()
		{
			if (GameManager.Project == null)
			{
				base.SendMessage("tp", "你需要先开始游戏");
				return;
			}
			SubsystemPlayers subsystemPlayers = GameManager.Project.FindSubsystem<SubsystemPlayers>();
			if (this.m_messageDatas.Length < 3)
			{
				this.SendHelpMessage();
				return;
			}
			if (this.m_messageDatas[1] == "to")
			{
				switch (this.m_messageDatas.Length)
				{
				case 3:
					if (this.m_isTerminal)
					{
						base.SendMessage("tp", "控制台不能使用");
						return;
					}
					foreach (PlayerData player in subsystemPlayers.PlayersData)
					{
						if (player.Name == this.m_messageDatas[2])
						{
							ComponentPlayer componentPlayer = this.m_client.PlayerData.ComponentPlayer;
							Vector3 position = player.ComponentPlayer.ComponentBody.Position;
							componentPlayer.ComponentBody.Position = position;
							CommonLib.Net.QueuePackage(new ComponentPlayerPackage(componentPlayer, ComponentPlayerPackage.PlayerAction.PositionSet));
							base.SendMessage("tp", string.Format("成功传送到玩家 {0} 的位置 {1},{2},{3}", new object[]
							{
								this.m_messageDatas[2],
								position.X,
								position.Y,
								position.Z
							}));
							return;
						}
					}
					base.SendMessage("tp", "找不到玩家 " + this.m_messageDatas[2] + " ");
					return;
				case 4:
				{
					if (this.m_messageDatas[2] == this.m_messageDatas[3])
					{
						base.SendMessage("tp", "两个名称一样，有意思么？");
						return;
					}
					ComponentPlayer componentPlayer2 = null;
					ComponentPlayer componentPlayer3 = null;
					foreach (PlayerData player2 in subsystemPlayers.PlayersData)
					{
						if (player2.Name == this.m_messageDatas[2])
						{
							componentPlayer2 = player2.ComponentPlayer;
						}
						else if (player2.Name == this.m_messageDatas[3])
						{
							componentPlayer3 = player2.ComponentPlayer;
						}
						if (componentPlayer2 != null && componentPlayer3 != null)
						{
							componentPlayer2.ComponentBody.Position = componentPlayer3.ComponentBody.Position;
							CommonLib.Net.QueuePackage(new ComponentPlayerPackage(componentPlayer2, ComponentPlayerPackage.PlayerAction.PositionSet));
							base.SendMessage("tp", string.Concat(new string[]
							{
								"成功将玩家 ",
								this.m_messageDatas[2],
								" 传送到玩家 ",
								this.m_messageDatas[3],
								" 的位置"
							}));
							return;
						}
					}
					base.SendMessage("tp", string.Concat(new string[]
					{
						"将玩家 ",
						this.m_messageDatas[2],
						" 传送到玩家 ",
						this.m_messageDatas[3],
						" 的位置失败"
					}));
					return;
				}
				case 5:
				{
					if (this.m_isTerminal)
					{
						base.SendMessage("tp", "控制台不能使用");
						return;
					}
					int x;
					int y;
					int z;
					if (!int.TryParse(this.m_messageDatas[2], out x) || !int.TryParse(this.m_messageDatas[3], out y) || !int.TryParse(this.m_messageDatas[4], out z))
					{
						base.SendMessage("tp", "/tp to (x) (y) (x)    -传送至对应的位置");
						return;
					}
					Vector3 position2 = new Vector3((float)x, (float)y, (float)z);
					ComponentPlayer componentPlayer4 = this.m_client.PlayerData.ComponentPlayer;
					componentPlayer4.ComponentBody.Position = position2;
					CommonLib.Net.QueuePackage(new ComponentPlayerPackage(componentPlayer4, ComponentPlayerPackage.PlayerAction.PositionSet));
					base.SendMessage("tp", string.Format("成功传送到 {0},{1},{2}", x, y, z));
					return;
				}
				case 6:
				{
					int x2;
					int y2;
					int z2;
					if (!int.TryParse(this.m_messageDatas[3], out x2) || !int.TryParse(this.m_messageDatas[4], out y2) || !int.TryParse(this.m_messageDatas[5], out z2))
					{
						base.SendMessage("tp", "/tp to (玩家) (x) (y) (z)    -传送玩家到对应的位置");
						return;
					}
					Vector3 position3 = new Vector3((float)x2, (float)y2, (float)z2);
					foreach (PlayerData player3 in subsystemPlayers.PlayersData)
					{
						if (player3.Name == this.m_messageDatas[2])
						{
							player3.ComponentPlayer.ComponentBody.Position = position3;
							CommonLib.Net.QueuePackage(new ComponentPlayerPackage(player3.ComponentPlayer, ComponentPlayerPackage.PlayerAction.PositionSet));
							base.SendMessage("tp", string.Format("成功传送到玩家 {0} 传送到 {1},{2},{3}", new object[]
							{
								this.m_messageDatas[2],
								x2,
								y2,
								z2
							}));
							return;
						}
					}
					base.SendMessage("tp", "没有找到玩家 " + this.m_messageDatas[2]);
					return;
				}
				default:
					this.SendHelpMessage();
					return;
				}
			}
			else if (this.m_messageDatas[1] == "replace")
			{
				if (this.m_messageDatas.Length < 4)
				{
					base.SendMessage("tp", "/tp replace (玩家1) (玩家2)    -玩家1和玩家2替换位置");
					return;
				}
				if (this.m_messageDatas[2] == this.m_messageDatas[3])
				{
					base.SendMessage("tp", "两个名称一样，有意思么？");
					return;
				}
				ComponentPlayer componentPlayer5 = null;
				ComponentPlayer componentPlayer6 = null;
				foreach (PlayerData player4 in subsystemPlayers.PlayersData)
				{
					if (player4.Name == this.m_messageDatas[2])
					{
						componentPlayer5 = player4.ComponentPlayer;
					}
					else if (player4.Name == this.m_messageDatas[3])
					{
						componentPlayer6 = player4.ComponentPlayer;
					}
					if (componentPlayer5 != null && componentPlayer6 != null)
					{
						Vector3 position4 = componentPlayer5.ComponentBody.Position;
						componentPlayer5.ComponentBody.Position = componentPlayer6.ComponentBody.Position;
						componentPlayer6.ComponentBody.Position = position4;
						CommonLib.Net.QueuePackage(new ComponentPlayerPackage(componentPlayer5, ComponentPlayerPackage.PlayerAction.PositionSet));
						CommonLib.Net.QueuePackage(new ComponentPlayerPackage(componentPlayer6, ComponentPlayerPackage.PlayerAction.PositionSet));
						base.SendMessage("tp", string.Concat(new string[]
						{
							"成功将玩家 ",
							this.m_messageDatas[2],
							" 和玩家 ",
							this.m_messageDatas[3],
							" 替换位置"
						}));
						return;
					}
				}
				base.SendMessage("tp", string.Concat(new string[]
				{
					"将玩家 ",
					this.m_messageDatas[2],
					" 和玩家 ",
					this.m_messageDatas[3],
					" 替换位置失败"
				}));
				return;
			}
			else
			{
				this.SendHelpMessage();
			}
		}
	}
}
