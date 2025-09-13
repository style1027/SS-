using System;

namespace Game.NetWork.Packages
{
	// Token: 0x02000480 RID: 1152
	public class ProjectPackage : IPackage
	{
		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06002821 RID: 10273 RVA: 0x0014D2FF File Offset: 0x0014B4FF
		public byte ID
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06002822 RID: 10274 RVA: 0x0014D302 File Offset: 0x0014B502
		// (set) Token: 0x06002823 RID: 10275 RVA: 0x0014D30A File Offset: 0x0014B50A
		public Client To { get; set; }

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06002824 RID: 10276 RVA: 0x0014D313 File Offset: 0x0014B513
		// (set) Token: 0x06002825 RID: 10277 RVA: 0x0014D31B File Offset: 0x0014B51B
		public Client Except { get; set; }

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06002826 RID: 10278 RVA: 0x0014D324 File Offset: 0x0014B524
		// (set) Token: 0x06002827 RID: 10279 RVA: 0x0014D32C File Offset: 0x0014B52C
		public Client From { get; set; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06002828 RID: 10280 RVA: 0x0014D335 File Offset: 0x0014B535
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.NotConnected;
			}
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x0014D338 File Offset: 0x0014B538
		public ProjectPackage()
		{
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x0014D340 File Offset: 0x0014B540
		public ProjectPackage(byte[] textureData, byte[] projectData)
		{
			this.m_textureData = textureData;
			this.hasTexture = (this.m_textureData != null);
			this.m_projectData = projectData;
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x0014D368 File Offset: 0x0014B568
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			GameLoadingScreen s = ScreensManager.FindScreen<GameLoadingScreen>("GameLoading");
			s.ReplyCall(this.hasTexture, this.m_textureData, this.m_projectData);
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x0014D398 File Offset: 0x0014B598
		public void ReadData(PackageStreamReader reader)
		{
			if (reader.ReadBoolean())
			{
				this.m_textureData = reader.ReadBytes(reader.ReadInt32());
			}
			this.m_projectData = reader.ReadBytes(reader.ReadInt32());
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x0014D3C8 File Offset: 0x0014B5C8
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.hasTexture);
			if (this.hasTexture)
			{
				writer.Write(this.m_textureData.Length);
				writer.Write(this.m_textureData);
			}
			writer.Write(this.m_projectData.Length);
			writer.Write(this.m_projectData);
		}

		// Token: 0x04001A97 RID: 6807
		public bool hasTexture;

		// Token: 0x04001A98 RID: 6808
		public byte[] m_textureData;

		// Token: 0x04001A99 RID: 6809
		public byte[] m_projectData;
	}
}
