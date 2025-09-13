using System;
using Engine;

namespace Game.NetWork.Packages
{
	// Token: 0x02000494 RID: 1172
	public class SubsystemTimePackage : IPackage
	{
		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06002939 RID: 10553 RVA: 0x00152978 File Offset: 0x00150B78
		public byte ID
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x0600293A RID: 10554 RVA: 0x0015297B File Offset: 0x00150B7B
		// (set) Token: 0x0600293B RID: 10555 RVA: 0x00152983 File Offset: 0x00150B83
		public Client To { get; set; }

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x0600293C RID: 10556 RVA: 0x0015298C File Offset: 0x00150B8C
		// (set) Token: 0x0600293D RID: 10557 RVA: 0x00152994 File Offset: 0x00150B94
		public Client Except { get; set; }

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x0600293E RID: 10558 RVA: 0x0015299D File Offset: 0x00150B9D
		// (set) Token: 0x0600293F RID: 10559 RVA: 0x001529A5 File Offset: 0x00150BA5
		public Client From { get; set; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06002940 RID: 10560 RVA: 0x001529AE File Offset: 0x00150BAE
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.Playing;
			}
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x001529B1 File Offset: 0x00150BB1
		public SubsystemTimePackage()
		{
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x001529B9 File Offset: 0x00150BB9
		public SubsystemTimePackage(double TotalElapsedGameTime, double TimeOfDayOffset)
		{
			this.m_time = TotalElapsedGameTime;
			this.m_timeOfDayOffset = TimeOfDayOffset;
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x001529CF File Offset: 0x00150BCF
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.m_time);
			writer.Write(this.m_timeOfDayOffset);
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x001529E9 File Offset: 0x00150BE9
		public void ReadData(PackageStreamReader reader)
		{
			this.m_time = reader.ReadDouble();
			this.m_timeOfDayOffset = reader.ReadDouble();
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x00152A04 File Offset: 0x00150C04
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemGameInfo m_info = projectNet.FindSubsystem<SubsystemGameInfo>();
			if (m_info.WorldSettings.GameMode == GameMode.Creative || !isServer)
			{
				m_info.TotalElapsedGameTime = this.m_time;
				m_info.TimeOfDay.TimeOfDayOffset = this.m_timeOfDayOffset;
				return;
			}
			if (this.From.PlayerData != null)
			{
				Log.Information(this.From.PlayerData.Name + " 打算在非创造模式下修改时间");
			}
		}

		// Token: 0x04001B5E RID: 7006
		public double m_time;

		// Token: 0x04001B5F RID: 7007
		public double m_timeOfDayOffset;
	}
}
