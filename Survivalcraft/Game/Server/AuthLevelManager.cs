using System;
using System.Collections.Generic;
using System.IO;
using Engine;
using Game.NetWork;
using Newtonsoft.Json;

namespace Game.Server
{
	// Token: 0x0200040A RID: 1034
	public static class AuthLevelManager
	{
		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x060023F8 RID: 9208 RVA: 0x0013D022 File Offset: 0x0013B222
		private static string ConfigPath
		{
			get
			{
				return Storage.GetSystemPath("app:/Configs");
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x060023F9 RID: 9209 RVA: 0x0013D02E File Offset: 0x0013B22E
		private static string LevelConfigFilePath
		{
			get
			{
				return AuthLevelManager.ConfigPath + "/LevelConfig.json";
			}
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x0013D03F File Offset: 0x0013B23F
		public static void Initialize()
		{
			if (!Directory.Exists(AuthLevelManager.ConfigPath))
			{
				Directory.CreateDirectory(AuthLevelManager.ConfigPath);
			}
			AuthLevelManager.LoadLevelConfig();
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x0013D060 File Offset: 0x0013B260
		public static void LoadLevelConfig()
		{
			if (!File.Exists(AuthLevelManager.LevelConfigFilePath))
			{
				return;
			}
			using (StreamReader file = File.OpenText(AuthLevelManager.LevelConfigFilePath))
			{
				string jsonText = file.ReadToEnd();
				AuthLevelManager.UserLevelDictionary = JsonConvert.DeserializeObject<Dictionary<string, int>>(jsonText);
			}
		}

		// Token: 0x060023FC RID: 9212 RVA: 0x0013D0B4 File Offset: 0x0013B2B4
		public static void SaveLevelConfig()
		{
			string jsonText = JsonConvert.SerializeObject(AuthLevelManager.UserLevelDictionary);
			using (FileStream fileStream = File.Open(AuthLevelManager.LevelConfigFilePath, FileMode.Create))
			{
				using (StreamWriter fileWrite = new StreamWriter(fileStream))
				{
					fileWrite.Write(jsonText);
				}
			}
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x0013D118 File Offset: 0x0013B318
		public static void SetUserLevel(string id, int level)
		{
			AuthLevelManager.UserLevelDictionary[id] = level;
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x0013D128 File Offset: 0x0013B328
		public static int GetUserLevel(Client client)
		{
			if (client == null)
			{
				return -1;
			}
			string id = client.CommunityAccountId;
			int level;
			if (!AuthLevelManager.UserLevelDictionary.TryGetValue(id, out level))
			{
				AuthLevelManager.UserLevelDictionary[id] = 0;
				level = 0;
			}
			if (level == 0 && client.PlayerData.ServerManager)
			{
				level = 10000;
			}
			return level;
		}

		// Token: 0x060023FF RID: 9215 RVA: 0x0013D17C File Offset: 0x0013B37C
		public static int GetUserLevel(string id)
		{
			int level;
			if (!AuthLevelManager.UserLevelDictionary.TryGetValue(id, out level))
			{
				AuthLevelManager.UserLevelDictionary[id] = 0;
				level = 0;
			}
			return level;
		}

		// Token: 0x040018C2 RID: 6338
		public static Dictionary<string, int> UserLevelDictionary = new Dictionary<string, int>();
	}
}
