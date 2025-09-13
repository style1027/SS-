using System;

namespace Game.Server.Plugins
{
	// Token: 0x02000410 RID: 1040
	public class CmdLimit : AbstractProcessCmd
	{
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x0600241F RID: 9247 RVA: 0x0013DA62 File Offset: 0x0013BC62
		public override string Cmd
		{
			get
			{
				return "limit";
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06002420 RID: 9248 RVA: 0x0013DA69 File Offset: 0x0013BC69
		public override string Introduce
		{
			get
			{
				return "/limit -限制插件";
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06002421 RID: 9249 RVA: 0x0013DA70 File Offset: 0x0013BC70
		public override int AuthLevel
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06002422 RID: 9250 RVA: 0x0013DA74 File Offset: 0x0013BC74
		public override DisplayType Display
		{
			get
			{
				return DisplayType.Authority;
			}
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x0013DA78 File Offset: 0x0013BC78
		private void SendHelpMessage()
		{
			string message = "\n/limit on    -开启方块限制，不能用活塞卡出石头\n/limit off    -关闭方块限制，能用活塞卡出石头\n/limit water (数字)    -水流的流动范围\n/limit magma (数字)    -岩浆的流动范围\n/limit explode on    -允许爆炸产生\n/limit explode off    -不允许爆炸产生\n/limit view off    -关闭视野限制\n/limit view on    -开启视野限制\n/limit view (数字)    -设置视野范围，例如:4 就是 4*16=64视野";
			base.SendMessage("limit", message);
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x0013DA98 File Offset: 0x0013BC98
		public override void ProcessCmd()
		{
			if (this.m_messageDatas.Length == 2)
			{
				if (this.m_messageDatas[1] == "on")
				{
					LimitCore.DataDictionary.LimitBlockBreak = true;
					LimitCore.StartLimit();
					base.SendMessage("limit", "开启方块限制");
					return;
				}
				if (this.m_messageDatas[1] == "off")
				{
					LimitCore.DataDictionary.LimitBlockBreak = false;
					LimitCore.StopLimit();
					base.SendMessage("limit", "关闭方块限制");
					return;
				}
			}
			else if (this.m_messageDatas.Length >= 3)
			{
				int range = 0;
				if (this.m_messageDatas[1] == "water" && int.TryParse(this.m_messageDatas[2], out range))
				{
					LimitCore.SetWaterRange(range);
					base.SendMessage("limit", string.Format("成功设置水流动的范围为: {0}", range));
					return;
				}
				if (this.m_messageDatas[1] == "magma" && int.TryParse(this.m_messageDatas[2], out range))
				{
					LimitCore.SetMagmaRange(range);
					base.SendMessage("limit", string.Format("成功设置岩浆流动的范围为: {0}", range));
					return;
				}
				if (this.m_messageDatas[1] == "explode")
				{
					if (this.m_messageDatas[2] == "on")
					{
						LimitCore.DataDictionary.LimitExplode = false;
						base.SendMessage("limit", "现在允许爆炸产生");
						return;
					}
					if (this.m_messageDatas[2] == "off")
					{
						LimitCore.DataDictionary.LimitExplode = true;
						base.SendMessage("limit", "现在不允许爆炸产生");
						return;
					}
				}
				if (this.m_messageDatas[1] == "view")
				{
					if (this.m_messageDatas[2] == "on")
					{
						LimitCore.DataDictionary.LimitView = true;
						base.SendMessage("limit", string.Format("视野限制开启，现在限制的视野是 {0} 格", LimitCore.DataDictionary.LimitViewLength * 16));
						return;
					}
					if (this.m_messageDatas[2] == "off")
					{
						LimitCore.DataDictionary.LimitView = false;
						base.SendMessage("limit", "视野限制关闭");
						return;
					}
					if (int.TryParse(this.m_messageDatas[2], out range))
					{
						LimitCore.DataDictionary.LimitViewLength = range;
						base.SendMessage("limit", string.Format("设置限制视野为 {0} 格", LimitCore.DataDictionary.LimitViewLength * 16));
						return;
					}
				}
			}
			this.SendHelpMessage();
		}
	}
}
