using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using Engine;
using Game.Server;
using Game.Server.Event;
using SimpleJson;
using TemplatesDatabase;

namespace Game.NetWork.Packages
{
	// Token: 0x0200046F RID: 1135
	public class ConnectionRequestPackage : IPackage
	{
		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x0600270D RID: 9997 RVA: 0x0014834D File Offset: 0x0014654D
		public byte ID
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x0600270E RID: 9998 RVA: 0x00148350 File Offset: 0x00146550
		// (set) Token: 0x0600270F RID: 9999 RVA: 0x00148358 File Offset: 0x00146558
		public Client To { get; set; }

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06002710 RID: 10000 RVA: 0x00148361 File Offset: 0x00146561
		// (set) Token: 0x06002711 RID: 10001 RVA: 0x00148369 File Offset: 0x00146569
		public Client Except { get; set; }

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06002712 RID: 10002 RVA: 0x00148372 File Offset: 0x00146572
		// (set) Token: 0x06002713 RID: 10003 RVA: 0x0014837A File Offset: 0x0014657A
		public Client From { get; set; }

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06002714 RID: 10004 RVA: 0x00148383 File Offset: 0x00146583
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.NotConnected;
			}
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x00148386 File Offset: 0x00146586
		public ConnectionRequestPackage()
		{
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x001483A4 File Offset: 0x001465A4
		public ConnectionRequestPackage(Guid tmp_token, string serverVersion, string user, string token, string passwd, List<ModEntity> modEntities)
		{
			if (passwd == null)
			{
				passwd = string.Empty;
			}
			if (serverVersion == null)
			{
				serverVersion = string.Empty;
			}
			this.m_magic = 9421523;
			this.m_tmp_token = tmp_token;
			this.m_user = user;
			this.m_token = token;
			this.m_version = serverVersion;
			this.m_password = passwd;
			this.modInfos = new List<ModEntity>();
			this.modInfos.AddRange(modEntities);
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x0014842C File Offset: 0x0014662C
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			ConnectionRequestPackage.<>c__DisplayClass28_0 CS$<>8__locals1 = new ConnectionRequestPackage.<>c__DisplayClass28_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.netNode = netNode;
			CS$<>8__locals1.ConnectionError = new StringBuilder();
			if (string.IsNullOrEmpty(this.m_token))
			{
				CS$<>8__locals1.netNode.SendWriterFromPackage(new ConnectionRejectPackage("身份信息为空，验证失败"), this.From.Request, true);
				return;
			}
			if (!projectNet.FindSubsystem<SubsystemGameInfo>().WorldSettings.IsNeedCommunityLogin)
			{
				this.nickname = this.FindPlayerNameByGUID(this.m_token);
				this.AcceptAclient(this.m_token, CS$<>8__locals1.netNode, CS$<>8__locals1.ConnectionError, false, "");
				return;
			}
			string token = string.Empty;
			string key = ModsManager.GetMd5(this.m_user + "/" + this.m_token);
			string saveKey = "loginCache" + key;
			string v;
			if (!ModsManager.Configs.TryGetValue(saveKey, out v))
			{
				Dictionary<string, string> header = new Dictionary<string, string>
				{
					{
						"Content-Type",
						"application/x-www-form-urlencoded"
					}
				};
				MemoryStream postData = WebManager.UrlParametersToStream(new Dictionary<string, string>
				{
					{
						"user",
						this.m_user
					},
					{
						"token",
						key
					},
					{
						"client_ip",
						this.From.IPPoint.ToString()
					},
					{
						"server_ip",
						CommonLib.GetInnerIp()
					}
				});
				WebManager.Post(SchubExternalContentProvider.GetPath("/com/checkUser_t"), null, header, postData, new CancellableProgress(), delegate(byte[] data)
				{
					bool useExternalPassword2 = false;
					string ret = Encoding.UTF8.GetString(data);
					JsonObject jsonObj2 = (JsonObject)SimpleJson.DeserializeObject(ret);
					if (jsonObj2["code"].ToString() != "200")
					{
						CS$<>8__locals1.ConnectionError.AppendLine("用户校验失败，请重新登录社区");
					}
					else
					{
						ModsManager.Configs[saveKey] = ret;
						JsonObject dataInfo2 = jsonObj2["data"] as JsonObject;
						CS$<>8__locals1.<>4__this.nickname = dataInfo2["nickname"].ToString();
						CS$<>8__locals1.<>4__this.communityAccountId = dataInfo2["id"].ToString();
						token = dataInfo2["token"].ToString();
						if (string.IsNullOrEmpty(CS$<>8__locals1.<>4__this.nickname))
						{
							CS$<>8__locals1.<>4__this.nickname = "Anonymous_" + new Engine.Random().Int(10000, 99999).ToString();
						}
						Log.Information(string.Format("{0}[{1}]用户登录名称[{2}]，社区ID[{3}]", new object[]
						{
							DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
							CS$<>8__locals1.<>4__this.From.IPPoint,
							CS$<>8__locals1.<>4__this.nickname,
							CS$<>8__locals1.<>4__this.communityAccountId
						}));
						bool UseExternalPassword2;
						if (BanEventManager.IsBan(CS$<>8__locals1.<>4__this.nickname, CS$<>8__locals1.<>4__this.communityAccountId, CS$<>8__locals1.<>4__this.m_password, CS$<>8__locals1.<>4__this.From.Request.RemoteEndPoint.Address.ToString(), CS$<>8__locals1.netNode, CS$<>8__locals1.<>4__this.From, out UseExternalPassword2))
						{
							return;
						}
						useExternalPassword2 = UseExternalPassword2;
					}
					CS$<>8__locals1.<>4__this.AcceptAclient(token, CS$<>8__locals1.netNode, CS$<>8__locals1.ConnectionError, useExternalPassword2, saveKey);
				}, delegate(Exception e)
				{
					Log.Information("用户[" + CS$<>8__locals1.<>4__this.m_user + "]验证失败:" + e.Message);
				});
				return;
			}
			JsonObject jsonObj = (JsonObject)SimpleJson.DeserializeObject(v);
			JsonObject dataInfo = jsonObj["data"] as JsonObject;
			this.nickname = dataInfo["nickname"].ToString();
			this.communityAccountId = dataInfo["id"].ToString();
			token = dataInfo["token"].ToString();
			bool UseExternalPassword;
			if (BanEventManager.IsBan(this.nickname, this.communityAccountId, this.m_password, this.From.Request.RemoteEndPoint.Address.ToString(), CS$<>8__locals1.netNode, this.From, out UseExternalPassword))
			{
				return;
			}
			bool useExternalPassword = UseExternalPassword;
			if (string.IsNullOrEmpty(this.nickname))
			{
				this.nickname = "Anonymous_" + new Engine.Random().Int(10000, 99999).ToString();
			}
			Log.Information(string.Format("{0}[{1}]用户[缓存]登录名称[{2}]，社区ID[{3}]", new object[]
			{
				DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
				this.From.IPPoint,
				this.nickname,
				this.communityAccountId
			}));
			this.AcceptAclient(token, CS$<>8__locals1.netNode, CS$<>8__locals1.ConnectionError, useExternalPassword, saveKey);
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x00148730 File Offset: 0x00146930
		private string FindPlayerNameByGUID(string m_token)
		{
			try
			{
				Guid playerGuid;
				if (!Guid.TryParse(m_token, out playerGuid))
				{
					return "";
				}
				SubsystemGameInfo subsystemGameInfo = GameManager.Project.FindSubsystem<SubsystemGameInfo>();
				if (subsystemGameInfo != null)
				{
					string entityFileDir = Storage.CombinePaths(new string[]
					{
						subsystemGameInfo.DirectoryName,
						"PlayerEntities/"
					});
					string entityFilePath = Storage.CombinePaths(new string[]
					{
						entityFileDir,
						string.Format("{0}.json", playerGuid)
					});
					if (Storage.FileExists(entityFilePath))
					{
						return this.LoadPlayerNameFromFile(entityFilePath, true);
					}
					entityFilePath = Storage.CombinePaths(new string[]
					{
						entityFileDir,
						string.Format("{0}.dat", playerGuid)
					});
					if (Storage.FileExists(entityFilePath))
					{
						return this.LoadPlayerNameFromFile(entityFilePath, false);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Warning("查找玩家名称时发生错误: " + ex.Message);
			}
			return "";
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x00148828 File Offset: 0x00146A28
		private string LoadPlayerNameFromFile(string filePath, bool isJson)
		{
			try
			{
				using (Stream stream = Storage.OpenFile(filePath, OpenFileMode.Read))
				{
					ValuesDictionary dict = new ValuesDictionary();
					if (isJson)
					{
						StreamReader reader = new StreamReader(stream);
						string jsonText = reader.ReadToEnd();
						reader.Dispose();
						byte[] data;
						dict.ApplyOverridesUseJson(jsonText, out data);
					}
					else
					{
						byte[] data2 = new byte[stream.Length];
						stream.Read(data2, 0, data2.Length);
						dict.ApplyOverridesUseMessagePack(data2);
					}
					ValuesDictionary playerDataDict = dict.GetValue<ValuesDictionary>("Data");
					if (playerDataDict != null)
					{
						string playerName = playerDataDict.GetValue<string>("Name", "");
						if (!string.IsNullOrEmpty(playerName))
						{
							return playerName;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log.Warning("从文件 " + filePath + " 加载玩家名称时发生错误: " + ex.Message);
			}
			return "";
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x00148910 File Offset: 0x00146B10
		public void AcceptAclient(string token, NetNode netNode, StringBuilder ConnectionError, bool useExternalPassword = false, string saveKey = "")
		{
			Guid guid = Guid.Empty;
			if (!string.IsNullOrEmpty(token))
			{
				guid = new Guid(token);
			}
			string pwd2 = ProjectNet.subsystemGameInfo.WorldSettings.Password;
			List<ModEntity> mList = ModsManager.ModList;
			using (List<ModEntity>.Enumerator enumerator = this.modInfos.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ModEntity info = enumerator.Current;
					ModEntity find = mList.Find((ModEntity x) => x.Equals(info));
					if (find == null)
					{
						ConnectionError.AppendLine(string.Concat(new string[]
						{
							"服务器没有安装客户端Mod[",
							info.modInfo.Name,
							":",
							info.modInfo.Version,
							"]"
						}));
					}
					else if (find.ResourcesMd5 != info.ResourcesMd5 && info.modInfo.PackageName != "survivalcraft")
					{
						ConnectionError.AppendLine("资源包" + info.modInfo.Name + "校验不通过");
						ConnectionError.AppendLine("[服务端]" + find.ResourcesMd5);
						ConnectionError.AppendLine("[客户端]" + info.ResourcesMd5);
					}
				}
			}
			using (List<ModEntity>.Enumerator enumerator2 = mList.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ModEntity item = enumerator2.Current;
					if (this.modInfos.Find((ModEntity x) => x.Equals(item)) == null)
					{
						ConnectionError.AppendLine(string.Concat(new string[]
						{
							"客户端没有安装服务器Mod[",
							item.modInfo.Name,
							":",
							item.modInfo.Version,
							"]"
						}));
					}
				}
			}
			if (this.m_magic != 9421523)
			{
				netNode.SendWriterFromPackage(new ConnectionRejectPackage("无法识别的数据包头"), this.From.Request, true);
				Log.Information("无法识别的数据包头");
				return;
			}
			if (CommonLib.Net.Self.GUID == guid)
			{
				ConnectionError.AppendLine("客户端和服务器token相同");
				ShowTokenMatchDialogPackage showTokenMatchDialogPackage = new ShowTokenMatchDialogPackage(token);
				netNode.SendWriterFromPackage(showTokenMatchDialogPackage, this.From.Request, true);
			}
			else if (this.modInfos.Count != mList.Count)
			{
				ConnectionError.AppendLine("客户端Mod数量和服务器Mod数量不一致");
				if (mList.Count > 0)
				{
					int i = 1;
					using (List<ModEntity>.Enumerator enumerator3 = mList.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							ModEntity j = enumerator3.Current;
							ConnectionError.AppendLine(string.Format("[服务器]{0}.{1}:{2}", i++, j.modInfo.Name, j.modInfo.Version));
						}
						goto IL_329;
					}
				}
				ConnectionError.AppendLine("[服务器]无");
				IL_329:
				if (this.modInfos.Count > 0)
				{
					int k = 1;
					using (List<ModEntity>.Enumerator enumerator4 = this.modInfos.GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							ModEntity l = enumerator4.Current;
							ConnectionError.AppendLine(string.Format("[客户端]{0}.{1}:{2}", k++, l.modInfo.Name, l.modInfo.Version));
						}
						goto IL_4E6;
					}
				}
				ConnectionError.AppendLine("[客户端]无");
			}
			else if (netNode.Peers.FirstOrDefault((Client c) => c != this.From && (c.GUID == guid || c.TokenId == this.m_tmp_token)) != null)
			{
				ConnectionError.AppendLine("你的ID与服务器中某个在线玩家的ID相同");
			}
			else if (this.m_version != "x25.01.17")
			{
				ConnectionError.AppendLine("客户端和服务器版本不一致");
			}
			else if (ProjectNet.subsystemPlayers.BlackPlayerGuidList.ContainsKey(token.ToString()))
			{
				ConnectionError.AppendLine("你已被禁止加入服务器");
			}
			else if (netNode.ClientCount >= (int)ProjectNet.subsystemGameInfo.WorldSettings.MaxOnlinePlayerCount)
			{
				ConnectionError.AppendLine("在线人数达到最大，拒绝加入");
			}
			else if (!string.IsNullOrEmpty(pwd2))
			{
				string customErrorMessage;
				if (PasswordValidationEventManager.ValidatePassword(this.m_password, pwd2, useExternalPassword, this.nickname, this.communityAccountId, this.From.Request.RemoteEndPoint.Address.ToString(), netNode, this.From, out customErrorMessage))
				{
					if (!string.IsNullOrEmpty(customErrorMessage))
					{
						ConnectionError.AppendLine(customErrorMessage);
					}
				}
				else if (!useExternalPassword && this.m_password != pwd2)
				{
					ConnectionError.AppendLine("房间密码验证错误");
				}
			}
			else if (string.IsNullOrEmpty(token))
			{
				ConnectionError.AppendLine("身份信息验证错误");
			}
			IL_4E6:
			if (ConnectionError.Length > 0)
			{
				if (ModsManager.Configs.ContainsKey(saveKey))
				{
					ModsManager.Configs.Remove(saveKey);
				}
				netNode.SendWriterFromPackage(new ConnectionRejectPackage(ConnectionError.ToString()), this.From.Request, true);
				string str = "Received connection request from ";
				IPEndPoint ippoint = this.From.IPPoint;
				Log.Information(str + ((ippoint != null) ? ippoint.ToString() : null) + ", rejected -- " + ConnectionError.ToString());
				return;
			}
			netNode.pendingPeer = this.From.Request.Accept();
			Client AddClient = netNode.CreateClient(netNode.pendingPeer, this.m_tmp_token, guid, this.communityAccountId, this.nickname);
			ClientPackage clientPackage = new ClientPackage(AddClient.ID, AddClient.TokenId, AddClient.GUID, AddClient.CommunityAccountId, AddClient.Nickname);
			foreach (Client c2 in netNode.Peers)
			{
				netNode.agreeOnPendingPeer.Add(c2.ID);
				netNode.SendWriterFromPackage(clientPackage, c2.Peer, true);
			}
			string str2 = "Received connection request from ";
			IPEndPoint ippoint2 = this.From.IPPoint;
			Log.Information(str2 + ((ippoint2 != null) ? ippoint2.ToString() : null) + ", accepted");
			netNode.DeliveryEvent(null, null);
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x00149004 File Offset: 0x00147204
		public void ReadData(PackageStreamReader reader)
		{
			this.m_magic = reader.ReadInt32();
			this.m_version = reader.ReadString();
			this.m_password = reader.ReadString();
			this.m_user = reader.ReadString();
			this.m_tmp_token = reader.ReadGuid();
			this.m_token = reader.ReadString();
			byte count = reader.ReadByte();
			this.modInfos = new List<ModEntity>();
			for (int i = 0; i < (int)count; i++)
			{
				ModEntity modEntity = new ModEntity();
				modEntity.ResourcesMd5 = reader.ReadString();
				modEntity.modInfo = new ModInfo();
				modEntity.modInfo.Name = reader.ReadString();
				modEntity.modInfo.PackageName = reader.ReadString();
				modEntity.modInfo.Version = reader.ReadString();
				this.modInfos.Add(modEntity);
			}
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x001490D4 File Offset: 0x001472D4
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.m_magic);
			writer.Write(this.m_version);
			writer.Write(this.m_password);
			writer.Write(this.m_user);
			writer.Write(this.m_tmp_token);
			writer.Write(this.m_token);
			writer.Write((byte)this.modInfos.Count);
			foreach (ModEntity i in this.modInfos)
			{
				writer.Write(i.ResourcesMd5);
				writer.Write(i.modInfo.Name);
				writer.Write(i.modInfo.PackageName);
				writer.Write(i.modInfo.Version);
			}
		}

		// Token: 0x040019FF RID: 6655
		private const int verrifyMagic = 9421523;

		// Token: 0x04001A00 RID: 6656
		private int m_magic;

		// Token: 0x04001A01 RID: 6657
		private string m_version;

		// Token: 0x04001A02 RID: 6658
		private string m_password;

		// Token: 0x04001A03 RID: 6659
		private string m_user;

		// Token: 0x04001A04 RID: 6660
		private string m_token;

		// Token: 0x04001A05 RID: 6661
		private Guid m_tmp_token;

		// Token: 0x04001A06 RID: 6662
		private List<ModEntity> modInfos;

		// Token: 0x04001A07 RID: 6663
		private string nickname = string.Empty;

		// Token: 0x04001A08 RID: 6664
		private string communityAccountId = string.Empty;
	}
}
