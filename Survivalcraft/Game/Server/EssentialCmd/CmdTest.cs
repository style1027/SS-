using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game.Server.EssentialCmd
{
	// Token: 0x0200043A RID: 1082
	public class CmdTest : AbstractProcessCmd
	{
		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06002508 RID: 9480 RVA: 0x00140D2C File Offset: 0x0013EF2C
		public override string Cmd
		{
			get
			{
				return "test";
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06002509 RID: 9481 RVA: 0x00140D33 File Offset: 0x0013EF33
		public override string Introduce
		{
			get
			{
				return "/test    -测试专用2";
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x0600250A RID: 9482 RVA: 0x00140D3A File Offset: 0x0013EF3A
		public override int AuthLevel
		{
			get
			{
				return 999;
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x0600250B RID: 9483 RVA: 0x00140D41 File Offset: 0x0013EF41
		public override DisplayType Display
		{
			get
			{
				return DisplayType.Authority;
			}
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x00140D44 File Offset: 0x0013EF44
		public override void ProcessCmd()
		{
			if (this.m_isTerminal)
			{
				base.SendMessage("test", "控制台不能使用哦");
				return;
			}
			base.SendMessage("test", "\n测试001");
			if (this.m_messageDatas.Length > 1)
			{
				if (this.m_messageDatas[1] == "1")
				{
					CommonLib.Net.QueuePackage(new MessagePackage("大标题", "小标题", 5f, 2f));
					return;
				}
				if (this.m_messageDatas[1] == "2")
				{
					ComponentPlayer player = this.m_client.PlayerData.ComponentPlayer;
					Log.Information("Guid : " + player.PlayerGuid.ToString());
					player.ComponentBody.Position = new Vector3(0f, -10f, 0f);
					Log.Information("Set Position");
					CommonLib.Net.QueuePackage(new ComponentPlayerPackage(player, ComponentPlayerPackage.PlayerAction.PositionSet));
					Log.Information("Send pack");
				}
			}
		}
	}
}
