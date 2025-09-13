using System;

namespace Game.NetWork.Packages
{
	// Token: 0x02000495 RID: 1173
	public class SubsystemWeatherPackage : IPackage
	{
		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06002946 RID: 10566 RVA: 0x00152A72 File Offset: 0x00150C72
		public byte ID
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06002947 RID: 10567 RVA: 0x00152A76 File Offset: 0x00150C76
		// (set) Token: 0x06002948 RID: 10568 RVA: 0x00152A7E File Offset: 0x00150C7E
		public Client To { get; set; }

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06002949 RID: 10569 RVA: 0x00152A87 File Offset: 0x00150C87
		// (set) Token: 0x0600294A RID: 10570 RVA: 0x00152A8F File Offset: 0x00150C8F
		public Client Except { get; set; }

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x0600294B RID: 10571 RVA: 0x00152A98 File Offset: 0x00150C98
		// (set) Token: 0x0600294C RID: 10572 RVA: 0x00152AA0 File Offset: 0x00150CA0
		public Client From { get; set; }

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x0600294D RID: 10573 RVA: 0x00152AA9 File Offset: 0x00150CA9
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x00152AAC File Offset: 0x00150CAC
		public SubsystemWeatherPackage()
		{
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x00152AB4 File Offset: 0x00150CB4
		public SubsystemWeatherPackage(int weatherType)
		{
			this.m_weatherType = weatherType;
		}

		// Token: 0x06002950 RID: 10576 RVA: 0x00152AC3 File Offset: 0x00150CC3
		public SubsystemWeatherPackage(float intensity)
		{
			this.m_intensity = intensity;
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x00152AD2 File Offset: 0x00150CD2
		public SubsystemWeatherPackage(double start, double end, float light)
		{
			this.m_precipitationEndTime = end;
			this.m_precipitationStartTime = start;
			this.m_lightningIntensity = light;
		}

		// Token: 0x06002952 RID: 10578 RVA: 0x00152AEF File Offset: 0x00150CEF
		public SubsystemWeatherPackage(double fogstart, float ramp, double fogend, float progress)
		{
			this.m_fogStartTime = fogstart;
			this.m_fogRampTime = ramp;
			this.m_fogEndTime = fogend;
			this.FogProgress = progress;
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x00152B14 File Offset: 0x00150D14
		public SubsystemWeatherPackage(double fogstart, float ramp, double fogend)
		{
			this.m_fogStartTime = fogstart;
			this.m_fogRampTime = ramp;
			this.m_fogEndTime = fogend;
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x00152B34 File Offset: 0x00150D34
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.m_precipitationStartTime);
			writer.Write(this.m_precipitationEndTime);
			writer.Write(this.m_lightningIntensity);
			writer.Write(this.m_weatherType);
			writer.Write(this.m_fogStartTime);
			writer.Write(this.m_fogRampTime);
			writer.Write(this.m_fogEndTime);
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x00152B98 File Offset: 0x00150D98
		public void ReadData(PackageStreamReader reader)
		{
			this.m_precipitationStartTime = reader.ReadDouble();
			this.m_precipitationEndTime = reader.ReadDouble();
			this.m_lightningIntensity = reader.ReadSingle();
			this.m_weatherType = reader.ReadInt32();
			this.m_fogStartTime = reader.ReadDouble();
			this.m_fogRampTime = (float)reader.Read();
			this.m_fogEndTime = reader.ReadDouble();
		}

		// Token: 0x06002956 RID: 10582 RVA: 0x00152BFC File Offset: 0x00150DFC
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemWeather weather = projectNet.FindSubsystem<SubsystemWeather>();
			if (this.m_weatherType == 0)
			{
				weather.m_precipitationStartTime = this.m_precipitationStartTime;
				weather.m_precipitationEndTime = this.m_precipitationEndTime;
				weather.m_lightningIntensity = this.m_lightningIntensity;
				weather.m_fogStartTime = this.m_fogStartTime;
				weather.m_fogEndTime = this.m_fogEndTime;
				weather.m_fogRampTime = this.m_fogRampTime;
				return;
			}
			switch (this.m_weatherType)
			{
			case 1:
				weather.ManualPrecipitationEnd();
				return;
			case 2:
				weather.ManualPrecipitationStart();
				return;
			case 3:
				weather.ManualFogEnd();
				return;
			case 4:
				weather.ManualFogStart();
				return;
			default:
				return;
			}
		}

		// Token: 0x04001B63 RID: 7011
		public double m_precipitationStartTime;

		// Token: 0x04001B64 RID: 7012
		public double m_precipitationEndTime;

		// Token: 0x04001B65 RID: 7013
		public float m_lightningIntensity;

		// Token: 0x04001B66 RID: 7014
		public int m_weatherType;

		// Token: 0x04001B67 RID: 7015
		public int FogType;

		// Token: 0x04001B68 RID: 7016
		public double m_fogStartTime;

		// Token: 0x04001B69 RID: 7017
		public double m_fogEndTime;

		// Token: 0x04001B6A RID: 7018
		public float m_fogRampTime;

		// Token: 0x04001B6B RID: 7019
		public float FogProgress;

		// Token: 0x04001B6C RID: 7020
		public float m_intensity;
	}
}
