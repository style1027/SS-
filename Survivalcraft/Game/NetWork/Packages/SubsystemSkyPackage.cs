using System;
using Engine;

namespace Game.NetWork.Packages
{
	// Token: 0x02000491 RID: 1169
	public class SubsystemSkyPackage : IPackage
	{
		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06002917 RID: 10519 RVA: 0x00151EDC File Offset: 0x001500DC
		public byte ID
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06002918 RID: 10520 RVA: 0x00151EE0 File Offset: 0x001500E0
		// (set) Token: 0x06002919 RID: 10521 RVA: 0x00151EE8 File Offset: 0x001500E8
		public Client To { get; set; }

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x0600291A RID: 10522 RVA: 0x00151EF1 File Offset: 0x001500F1
		// (set) Token: 0x0600291B RID: 10523 RVA: 0x00151EF9 File Offset: 0x001500F9
		public Client Except { get; set; }

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x0600291C RID: 10524 RVA: 0x00151F02 File Offset: 0x00150102
		// (set) Token: 0x0600291D RID: 10525 RVA: 0x00151F0A File Offset: 0x0015010A
		public Client From { get; set; }

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x0600291E RID: 10526 RVA: 0x00151F13 File Offset: 0x00150113
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.Playing;
			}
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x00151F16 File Offset: 0x00150116
		public SubsystemSkyPackage()
		{
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x00151F1E File Offset: 0x0015011E
		public SubsystemSkyPackage(Vector3 position)
		{
			this.LightningStrikePosition = position;
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x00151F2D File Offset: 0x0015012D
		public SubsystemSkyPackage(Vector3 position, Vector3 direction)
		{
			this.LightningStrikePosition = position;
			this.m_direction = direction;
			this.isRequest = true;
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x00151F4A File Offset: 0x0015014A
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.LightningStrikePosition);
			writer.Write(this.isRequest);
			writer.Write(this.m_direction);
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x00151F70 File Offset: 0x00150170
		public void ReadData(PackageStreamReader reader)
		{
			this.LightningStrikePosition = reader.ReadVector3();
			this.isRequest = reader.ReadBoolean();
			this.m_direction = reader.ReadVector3();
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x00151F98 File Offset: 0x00150198
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			if (projectNet.FindSubsystem<SubsystemGameInfo>().WorldSettings.GameMode != GameMode.Creative && isServer)
			{
				Log.Information(this.From.PlayerData.Name + " 打算在非创造模式下使用闪电");
				return;
			}
			SubsystemSky sky = projectNet.FindSubsystem<SubsystemSky>();
			if (this.isRequest)
			{
				projectNet.FindSubsystem<SubsystemWeather>().ManualLightingStrike(this.LightningStrikePosition, this.m_direction);
				sky.MakeLightningStrike(this.LightningStrikePosition);
				return;
			}
			sky.NetMakeLightingStrike(this.LightningStrikePosition);
		}

		// Token: 0x04001B44 RID: 6980
		public Vector3 LightningStrikePosition;

		// Token: 0x04001B45 RID: 6981
		public Vector3 m_direction;

		// Token: 0x04001B46 RID: 6982
		public bool isRequest;
	}
}
