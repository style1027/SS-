using System;
using System.Collections.Generic;
using System.IO;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using LiteNetLib;
using Newtonsoft.Json;

namespace Game.Server.Plugins
{
	// Token: 0x02000413 RID: 1043
	public class BanUserPlugin : ServerPlugin, IBanEventHandle
	{
		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06002437 RID: 9271 RVA: 0x0013E052 File Offset: 0x0013C252
		private static string ConfigPath
		{
			get
			{
				return Storage.GetSystemPath("app:/Configs");
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06002438 RID: 9272 RVA: 0x0013E05E File Offset: 0x0013C25E
		private static string BanConfigFilePath
		{
			get
			{
				return BanUserPlugin.ConfigPath + "/BanConfig.json";
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06002439 RID: 9273 RVA: 0x0013E06F File Offset: 0x0013C26F
		public override int Version
		{
			get
			{
				return 10000;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x0600243A RID: 9274 RVA: 0x0013E076 File Offset: 0x0013C276
		public override string Name
		{
			get
			{
				return "用户封禁管理插件";
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x0600243B RID: 9275 RVA: 0x0013E07D File Offset: 0x0013C27D
		public byte FirstLevel
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x0013E080 File Offset: 0x0013C280
		public bool IsBan(string nickname, string id, string paw, string ip, NetNode netNode, Client client, out bool UseExPaw)
		{
			bool ban = BanUserPlugin.IsBan(id, ip);
			if (ban)
			{
				if (netNode != null)
				{
					netNode.SendWriterFromPackage(new ConnectionRejectPackage("不好意思，你已经被封号了"), client.Request, true);
					Log.Information("玩家 " + nickname + " 在封禁列表里面，拒绝其连接请求");
				}
				else
				{
					CommonLib.Net.RemoveClientImmediate(client, "你被禁止加入该服务器");
				}
			}
			UseExPaw = false;
			return ban;
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x0013E0E4 File Offset: 0x0013C2E4
		public bool IsBanIp(string ip, NetNode netNode, ConnectionRequest request)
		{
			bool ban = BanUserPlugin.IsBanIp(ip);
			if (ban)
			{
				netNode.SendWriterFromPackage(new ConnectionRejectPackage("不好意思，你已经被封号了"), request, true);
				Log.Information(string.Format("ip {0} 在封禁列表里面，拒绝其连接请求", request.RemoteEndPoint.Address));
			}
			return ban;
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x0013E128 File Offset: 0x0013C328
		public static bool IsBan(string id, string ipAddress)
		{
			if (BanUserPlugin.banJsonClass.BanUserIpList.Contains(id))
			{
				BanUserPlugin.AddIP(ipAddress);
				return true;
			}
			return BanUserPlugin.banJsonClass.BanUserList.Contains(id) || BanUserPlugin.banJsonClass.BanIpList.Contains(ipAddress);
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x0013E179 File Offset: 0x0013C379
		public static bool IsBanIp(string ipAddress)
		{
			return BanUserPlugin.banJsonClass.BanIpList.Contains(ipAddress);
		}

		// Token: 0x06002440 RID: 9280 RVA: 0x0013E190 File Offset: 0x0013C390
		public static bool AddUserIndex(int index)
		{
			if (GameManager.Project != null)
			{
				SubsystemPlayers subsystemPlayers = GameManager.Project.FindSubsystem<SubsystemPlayers>();
				if (subsystemPlayers != null && subsystemPlayers.PlayersData.Count > index)
				{
					return BanUserPlugin.AddUser(subsystemPlayers.PlayersData[index].Client.CommunityAccountId);
				}
			}
			return false;
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x0013E1E4 File Offset: 0x0013C3E4
		public static bool AddBanIPUserIndex(int index)
		{
			if (GameManager.Project != null)
			{
				SubsystemPlayers subsystemPlayers = GameManager.Project.FindSubsystem<SubsystemPlayers>();
				if (subsystemPlayers != null && subsystemPlayers.PlayersData.Count > index)
				{
					return BanUserPlugin.AddBanIPUser(subsystemPlayers.PlayersData[index].Client.CommunityAccountId);
				}
			}
			return false;
		}

		// Token: 0x06002442 RID: 9282 RVA: 0x0013E238 File Offset: 0x0013C438
		public static bool AddUser(string id)
		{
			if (!BanUserPlugin.banJsonClass.BanUserList.Contains(id))
			{
				BanUserPlugin.banJsonClass.BanUserList.Add(id);
				if (GameManager.Project != null)
				{
					SubsystemPlayers subsystemPlayers = GameManager.Project.FindSubsystem<SubsystemPlayers>();
					foreach (PlayerData playerData in subsystemPlayers.PlayersData)
					{
						if (playerData.Client.CommunityAccountId == id)
						{
							CommonLib.Net.RemoveClient(playerData.Client, "你已被封禁");
							break;
						}
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002443 RID: 9283 RVA: 0x0013E2EC File Offset: 0x0013C4EC
		public static bool RemoveUser(string id)
		{
			if (BanUserPlugin.banJsonClass.BanUserList.Contains(id))
			{
				BanUserPlugin.banJsonClass.BanUserList.Remove(id);
				return true;
			}
			return false;
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x0013E314 File Offset: 0x0013C514
		public static bool AddIP(string ipAddress)
		{
			if (!BanUserPlugin.banJsonClass.BanIpList.Contains(ipAddress))
			{
				BanUserPlugin.banJsonClass.BanIpList.Add(ipAddress);
				if (GameManager.Project != null)
				{
					SubsystemPlayers subsystemPlayers = GameManager.Project.FindSubsystem<SubsystemPlayers>();
					foreach (PlayerData playerData in subsystemPlayers.PlayersData)
					{
						if (playerData.Client.Peer.EndPoint.Address.ToString() == ipAddress)
						{
							CommonLib.Net.RemoveClient(playerData.Client, "你已被封禁");
						}
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002445 RID: 9285 RVA: 0x0013E3D4 File Offset: 0x0013C5D4
		public static bool RemoveIP(string ipAddress)
		{
			if (BanUserPlugin.banJsonClass.BanIpList.Contains(ipAddress))
			{
				BanUserPlugin.banJsonClass.BanIpList.Remove(ipAddress);
				return true;
			}
			return false;
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x0013E3FC File Offset: 0x0013C5FC
		public static bool AddBanIPUser(string id)
		{
			if (!BanUserPlugin.banJsonClass.BanUserIpList.Contains(id))
			{
				BanUserPlugin.banJsonClass.BanUserIpList.Add(id);
				if (GameManager.Project != null)
				{
					SubsystemPlayers subsystemPlayers = GameManager.Project.FindSubsystem<SubsystemPlayers>();
					foreach (PlayerData playerData in subsystemPlayers.PlayersData)
					{
						if (playerData.Client.CommunityAccountId == id)
						{
							BanUserPlugin.AddIP(playerData.Client.Peer.EndPoint.Address.ToString());
							break;
						}
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x0013E4BC File Offset: 0x0013C6BC
		public static bool RemoveBanIPUser(string id)
		{
			if (BanUserPlugin.banJsonClass.BanUserIpList.Contains(id))
			{
				BanUserPlugin.banJsonClass.BanUserIpList.Remove(id);
				return true;
			}
			return false;
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x0013E4E4 File Offset: 0x0013C6E4
		public static void LoadBanConfig()
		{
			if (!File.Exists(BanUserPlugin.BanConfigFilePath))
			{
				return;
			}
			using (StreamReader file = File.OpenText(BanUserPlugin.BanConfigFilePath))
			{
				string jsonText = file.ReadToEnd();
				BanUserPlugin.banJsonClass = JsonConvert.DeserializeObject<BanUserPlugin.BanJsonClass>(jsonText);
			}
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x0013E538 File Offset: 0x0013C738
		public override void Initialize()
		{
			BanEventManager.AddObject(this);
			if (!Directory.Exists(BanUserPlugin.ConfigPath))
			{
				Directory.CreateDirectory(BanUserPlugin.ConfigPath);
			}
			BanUserPlugin.LoadBanConfig();
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x0013E55C File Offset: 0x0013C75C
		public override void Save()
		{
			string jsonText = JsonConvert.SerializeObject(BanUserPlugin.banJsonClass);
			using (FileStream fileStream = File.Open(BanUserPlugin.BanConfigFilePath, FileMode.Create))
			{
				using (StreamWriter fileWrite = new StreamWriter(fileStream))
				{
					fileWrite.Write(jsonText);
					fileWrite.Flush();
				}
			}
		}

		// Token: 0x0600244B RID: 9291 RVA: 0x0013E5C8 File Offset: 0x0013C7C8
		public override void Load()
		{
		}

		// Token: 0x040018CE RID: 6350
		public static BanUserPlugin.BanJsonClass banJsonClass = new BanUserPlugin.BanJsonClass();

		// Token: 0x02000735 RID: 1845
		public class BanJsonClass
		{
			// Token: 0x0400240F RID: 9231
			public List<string> BanUserList = new List<string>();

			// Token: 0x04002410 RID: 9232
			public List<string> BanUserIpList = new List<string>();

			// Token: 0x04002411 RID: 9233
			public List<string> BanIpList = new List<string>();
		}
	}
}
