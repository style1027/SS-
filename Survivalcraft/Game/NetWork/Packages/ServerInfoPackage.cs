using System;

namespace Game.NetWork.Packages
{
	// Token: 0x02000481 RID: 1153
	public class ServerInfoPackage : IPackage
	{
		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x0600282E RID: 10286 RVA: 0x0014D41D File Offset: 0x0014B61D
		public byte ID
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x0600282F RID: 10287 RVA: 0x0014D420 File Offset: 0x0014B620
		// (set) Token: 0x06002830 RID: 10288 RVA: 0x0014D428 File Offset: 0x0014B628
		public Client To { get; set; }

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06002831 RID: 10289 RVA: 0x0014D431 File Offset: 0x0014B631
		// (set) Token: 0x06002832 RID: 10290 RVA: 0x0014D439 File Offset: 0x0014B639
		public Client Except { get; set; }

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06002833 RID: 10291 RVA: 0x0014D442 File Offset: 0x0014B642
		// (set) Token: 0x06002834 RID: 10292 RVA: 0x0014D44A File Offset: 0x0014B64A
		public Client From { get; set; }

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06002835 RID: 10293 RVA: 0x0014D453 File Offset: 0x0014B653
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06002836 RID: 10294 RVA: 0x0014D456 File Offset: 0x0014B656
		// (set) Token: 0x06002837 RID: 10295 RVA: 0x0014D45E File Offset: 0x0014B65E
		public Season Season { get; set; }

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06002838 RID: 10296 RVA: 0x0014D467 File Offset: 0x0014B667
		// (set) Token: 0x06002839 RID: 10297 RVA: 0x0014D46F File Offset: 0x0014B66F
		public float TimeOfSeason { get; set; }

		// Token: 0x0600283A RID: 10298 RVA: 0x0014D478 File Offset: 0x0014B678
		public ServerInfoPackage()
		{
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x0014D480 File Offset: 0x0014B680
		public ServerInfoPackage(bool requestInfo)
		{
			this.m_requestInfo = requestInfo;
			if (!this.m_requestInfo)
			{
				this.m_version = "x25.01.17";
				this.m_clientCount = (ushort)CommonLib.Net.ClientCount;
				this.m_maxPlayerCount = ProjectNet.subsystemGameInfo.WorldSettings.MaxOnlinePlayerCount;
				this.m_gameMode = ProjectNet.subsystemGameInfo.WorldSettings.GameMode;
				this.m_needLogin = ProjectNet.subsystemGameInfo.WorldSettings.IsNeedCommunityLogin;
				this.m_needPasswd = !string.IsNullOrEmpty(ProjectNet.subsystemGameInfo.WorldSettings.Password);
				this.m_timeOfDay = ProjectNet.subsystemTimeOfDay.CalculateTimeOfDay();
				this.m_modServerAddress = SettingsManager.ModServerAddress;
			}
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x0014D538 File Offset: 0x0014B738
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			if (this.m_requestInfo)
			{
				netNode.SendWriterFromPackage(new ServerInfoPackage(false), this.From.IPPoint, true);
				return;
			}
			NetPlayScreen p = ScreensManager.FindScreen<NetPlayScreen>("NetPlay");
			NetPlayScreen.Connect c = new NetPlayScreen.Connect();
			c.state = NetPlayScreen.ConnectState.Avaliable;
			c.ip = this.From.IPPoint.ToString();
			c.name = c.ip;
			c.gameMode = this.m_gameMode;
			c.HasPassword = this.m_needPasswd;
			c.IsNeedLoginCommunity = this.m_needLogin;
			c.maxCount = this.m_maxPlayerCount;
			c.playerCount = this.m_clientCount;
			c.fromBroadcast = this.From.IsLocalRemote;
			c.fromLocal = false;
			c.fromCommunity = false;
			c.usedTime = (long)this.Ping;
			c.version = this.m_version;
			c.TimeOfDay = this.m_timeOfDay;
			c.modServerAddress = this.m_modServerAddress;
			string dns;
			if (NetPlayScreen.IpToDNS.TryGetValue(c.ip, out dns))
			{
				c.ip = dns;
			}
			string name;
			if (NetPlayScreen.DNSToName.TryGetValue(c.ip, out name))
			{
				c.name = name;
			}
			NetPlayScreen.Connect found;
			if (p.CheckConnectExists(c, out found))
			{
				found.state = c.state;
				found.ip = (string.IsNullOrEmpty(dns) ? found.ip : c.ip);
				found.name = (string.IsNullOrEmpty(name) ? found.name : c.name);
				found.gameMode = c.gameMode;
				found.HasPassword = c.HasPassword;
				found.IsNeedLoginCommunity = c.IsNeedLoginCommunity;
				found.maxCount = c.maxCount;
				found.playerCount = c.playerCount;
				found.fromBroadcast = c.fromBroadcast;
				found.usedTime = c.usedTime;
				found.version = c.version;
				found.TimeOfDay = c.TimeOfDay;
				found.modServerAddress = this.m_modServerAddress;
			}
			else if (this.From.IsLocalRemote)
			{
				NetPlayScreen.Connect f;
				if (p.CheckSaveConnectExists(c, out f))
				{
					ModsManager.SaveConnects.Remove(f);
				}
				ModsManager.SaveConnects.Add(c);
			}
			p.UpdateList();
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x0014D774 File Offset: 0x0014B974
		public void ReadData(PackageStreamReader reader)
		{
			this.m_requestInfo = reader.ReadBoolean();
			if (!this.m_requestInfo)
			{
				this.m_version = reader.ReadString();
				this.m_clientCount = reader.ReadUInt16();
				this.m_maxPlayerCount = reader.ReadUInt16();
				this.m_gameMode = reader.ReadEnum<GameMode>();
				this.m_needLogin = reader.ReadBoolean();
				this.m_needPasswd = reader.ReadBoolean();
				this.m_timeOfDay = reader.ReadSingle();
				this.Season = (Season)reader.ReadInt32();
				this.TimeOfSeason = reader.ReadSingle();
				try
				{
					this.m_modServerAddress = reader.ReadString();
				}
				catch
				{
					this.m_modServerAddress = string.Empty;
				}
			}
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x0014D830 File Offset: 0x0014BA30
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.m_requestInfo);
			if (!this.m_requestInfo)
			{
				writer.Write(this.m_version);
				writer.Write(this.m_clientCount);
				writer.Write(this.m_maxPlayerCount);
				writer.WriteEnum<GameMode>(this.m_gameMode);
				writer.Write(this.m_needLogin);
				writer.Write(this.m_needPasswd);
				writer.Write(this.m_timeOfDay);
				writer.Write(this.m_modServerAddress);
				writer.Write((int)this.Season);
				writer.Write(this.TimeOfSeason);
			}
		}

		// Token: 0x04001A9D RID: 6813
		public string m_version;

		// Token: 0x04001A9E RID: 6814
		public ushort m_clientCount;

		// Token: 0x04001A9F RID: 6815
		public ushort m_maxPlayerCount;

		// Token: 0x04001AA0 RID: 6816
		public GameMode m_gameMode;

		// Token: 0x04001AA1 RID: 6817
		public bool m_needPasswd;

		// Token: 0x04001AA2 RID: 6818
		public bool m_needLogin;

		// Token: 0x04001AA3 RID: 6819
		public float m_timeOfDay;

		// Token: 0x04001AA4 RID: 6820
		public bool m_requestInfo;

		// Token: 0x04001AA5 RID: 6821
		public int Ping;

		// Token: 0x04001AA6 RID: 6822
		public string m_modServerAddress;
	}
}
