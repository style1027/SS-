using System;
using Engine;

namespace Game.Server.EssentialCmd
{
	// Token: 0x02000437 RID: 1079
	public class CmdKill : AbstractProcessCmd
	{
		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x060024F4 RID: 9460 RVA: 0x001409B0 File Offset: 0x0013EBB0
		public override string Cmd
		{
			get
			{
				return "kill";
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060024F5 RID: 9461 RVA: 0x001409B7 File Offset: 0x0013EBB7
		public override string Introduce
		{
			get
			{
				return "/kill    -查看杀死玩家的指令";
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060024F6 RID: 9462 RVA: 0x001409BE File Offset: 0x0013EBBE
		public override int AuthLevel
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060024F7 RID: 9463 RVA: 0x001409C2 File Offset: 0x0013EBC2
		public override DisplayType Display
		{
			get
			{
				return DisplayType.Authority;
			}
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x001409C8 File Offset: 0x0013EBC8
		private void SendHelpMessage()
		{
			string message = "\n/kill user (玩家)    -击杀玩家\n/kill index (数字)    -击杀对应索引的玩家";
			base.SendMessage("kill", message);
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x001409E8 File Offset: 0x0013EBE8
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
							player.ComponentPlayer.ComponentHealth.Injure(1f, null, true, " 被幽灵死神带走了");
							base.SendMessage("kill", "成功杀死玩家 " + this.m_messageDatas[2]);
							return;
						}
					}
				}
				base.SendMessage("kill", "击杀失败");
				return;
			}
			if (this.m_messageDatas[1] == "index")
			{
				int index;
				if (!int.TryParse(this.m_messageDatas[2], out index))
				{
					base.SendMessage("kick", "/kill index (数字)    -击杀对应索引的玩家");
					return;
				}
				if (GameManager.Project != null)
				{
					ReadOnlyList<PlayerData> playersData = GameManager.Project.FindSubsystem<SubsystemPlayers>().PlayersData;
					if (playersData.Count > index)
					{
						playersData[index].ComponentPlayer.ComponentHealth.Injure(1f, null, true, " 被幽灵死神带走了");
						base.SendMessage("kill", "成功杀死玩家 " + playersData[index].Name);
						return;
					}
				}
				base.SendMessage("kill", "击杀失败");
				return;
			}
			else
			{
				this.SendHelpMessage();
			}
		}
	}
}
