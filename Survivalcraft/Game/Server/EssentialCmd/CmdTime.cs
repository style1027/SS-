using System;
using Engine;

namespace Game.Server.EssentialCmd
{
	// Token: 0x0200043B RID: 1083
	public class CmdTime : AbstractProcessCmd
	{
		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x0600250E RID: 9486 RVA: 0x00140E52 File Offset: 0x0013F052
		public override string Cmd
		{
			get
			{
				return "time";
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x0600250F RID: 9487 RVA: 0x00140E59 File Offset: 0x0013F059
		public override string Introduce
		{
			get
			{
				return "/time    -查看时间控制";
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06002510 RID: 9488 RVA: 0x00140E60 File Offset: 0x0013F060
		public override int AuthLevel
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06002511 RID: 9489 RVA: 0x00140E64 File Offset: 0x0013F064
		public override DisplayType Display
		{
			get
			{
				return DisplayType.Authority;
			}
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x00140E68 File Offset: 0x0013F068
		private void SendHelpMessage()
		{
			string message = "\n/time 1    -设置时间为黎明\n/time 2    -设置时间为中午\n/time 3    -设置时间为黄昏\n/time 4    -设置时间为午夜";
			base.SendMessage("tp", message);
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x00140E88 File Offset: 0x0013F088
		public override void ProcessCmd()
		{
			if (GameManager.Project == null)
			{
				base.SendMessage("time", "游戏还没有开始");
				return;
			}
			SubsystemTimeOfDay subsystemTimeOfDay = GameManager.Project.FindSubsystem<SubsystemTimeOfDay>();
			if (this.m_messageDatas.Length < 2)
			{
				this.SendHelpMessage();
				return;
			}
			if (this.m_messageDatas[1] == "1")
			{
				subsystemTimeOfDay.TimeOfDayOffset += (double)MathUtils.Remainder(subsystemTimeOfDay.SunriseOffset - subsystemTimeOfDay.TimeOfDay, 1f);
				base.SendMessage("time", "成功设置游戏时间为黎明");
				return;
			}
			if (this.m_messageDatas[1] == "2")
			{
				subsystemTimeOfDay.TimeOfDayOffset += (double)MathUtils.Remainder(subsystemTimeOfDay.DayOffset - subsystemTimeOfDay.TimeOfDay, 1f);
				base.SendMessage("time", "成功设置游戏时间为中午");
				return;
			}
			if (this.m_messageDatas[1] == "3")
			{
				subsystemTimeOfDay.TimeOfDayOffset += (double)MathUtils.Remainder(subsystemTimeOfDay.SunsetOffset - subsystemTimeOfDay.TimeOfDay, 1f);
				base.SendMessage("time", "成功设置游戏时间为黄昏");
				return;
			}
			if (this.m_messageDatas[1] == "4")
			{
				subsystemTimeOfDay.TimeOfDayOffset += (double)MathUtils.Remainder(subsystemTimeOfDay.NightOffset - subsystemTimeOfDay.TimeOfDay, 1f);
				base.SendMessage("time", "成功设置游戏时间为午夜");
				return;
			}
			this.SendHelpMessage();
		}
	}
}
