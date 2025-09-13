using System;
using System.IO;
using Engine;
using Newtonsoft.Json;

namespace Game.Server.Plugins
{
	// Token: 0x02000411 RID: 1041
	public static class LimitCore
	{
		// Token: 0x06002426 RID: 9254 RVA: 0x0013DD0F File Offset: 0x0013BF0F
		public static void Initialize()
		{
			if (!Directory.Exists(Directory.GetCurrentDirectory() + "/Plugins"))
			{
				Directory.CreateDirectory(Directory.GetCurrentDirectory() + "/Plugins");
			}
			LimitCore.LoadConfig();
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x0013DD44 File Offset: 0x0013BF44
		public static void LoadConfig()
		{
			if (!File.Exists(LimitCore.ConfigFilePath))
			{
				return;
			}
			using (StreamReader file = File.OpenText(LimitCore.ConfigFilePath))
			{
				string jsonText = file.ReadToEnd();
				try
				{
					LimitCore.DataDictionary = JsonConvert.DeserializeObject<LimitCore.LimitData>(jsonText);
				}
				catch
				{
					Log.Error("限制插件数据格式化错误，请重新进行设置即可");
				}
			}
		}

		// Token: 0x06002428 RID: 9256 RVA: 0x0013DDB0 File Offset: 0x0013BFB0
		public static void SaveConfig()
		{
			string jsonText = JsonConvert.SerializeObject(LimitCore.DataDictionary);
			using (FileStream fileStream = File.Open(LimitCore.ConfigFilePath, FileMode.Create))
			{
				using (StreamWriter fileWrite = new StreamWriter(fileStream))
				{
					fileWrite.Write(jsonText);
				}
			}
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x0013DE14 File Offset: 0x0013C014
		public static void Load()
		{
			LimitCore.StartLimit();
			LimitCore.SetWaterRange(LimitCore.DataDictionary.WaterLength);
			LimitCore.SetMagmaRange(LimitCore.DataDictionary.MagmaLength);
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x0013DE3C File Offset: 0x0013C03C
		public static void StartLimit()
		{
			if (LimitCore.DataDictionary.LimitBlockBreak && !LimitCore.IsLimit)
			{
				LimitCore.IsLimit = true;
				LimitCore.blockLevel[3] = BlocksManager.m_blocks[3].RequiredToolLevel;
				LimitCore.blockLevel[5] = BlocksManager.m_blocks[5].RequiredToolLevel;
				LimitCore.blockLevel[7] = BlocksManager.m_blocks[7].RequiredToolLevel;
				LimitCore.blockLevel[67] = BlocksManager.m_blocks[67].RequiredToolLevel;
				BlocksManager.m_blocks[3].RequiredToolLevel = 1;
				BlocksManager.m_blocks[5].RequiredToolLevel = 1;
				BlocksManager.m_blocks[7].RequiredToolLevel = 1;
				BlocksManager.m_blocks[67].RequiredToolLevel = 1;
				Log.Information("开启方块限制");
			}
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x0013DEF8 File Offset: 0x0013C0F8
		public static void StopLimit()
		{
			if (LimitCore.IsLimit)
			{
				LimitCore.IsLimit = false;
				BlocksManager.m_blocks[3].RequiredToolLevel = LimitCore.blockLevel[3];
				BlocksManager.m_blocks[5].RequiredToolLevel = LimitCore.blockLevel[5];
				BlocksManager.m_blocks[7].RequiredToolLevel = LimitCore.blockLevel[7];
				BlocksManager.m_blocks[67].RequiredToolLevel = LimitCore.blockLevel[67];
				Log.Information("关闭方块限制");
			}
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x0013DF6C File Offset: 0x0013C16C
		public static void SetWaterRange(int length)
		{
			LimitCore.DataDictionary.WaterLength = length;
			WaterBlock waterBlock = BlocksManager.m_blocks[18] as WaterBlock;
			waterBlock.MaxLevel = length;
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x0013DF9C File Offset: 0x0013C19C
		public static void SetMagmaRange(int length)
		{
			LimitCore.DataDictionary.MagmaLength = length;
			MagmaBlock magmaBlock = BlocksManager.m_blocks[92] as MagmaBlock;
			magmaBlock.MaxLevel = length;
		}

		// Token: 0x040018C9 RID: 6345
		public const string Version = "1.0.0";

		// Token: 0x040018CA RID: 6346
		private static string ConfigFilePath = Directory.GetCurrentDirectory() + "/Plugins/Limit.json";

		// Token: 0x040018CB RID: 6347
		public static LimitCore.LimitData DataDictionary = new LimitCore.LimitData();

		// Token: 0x040018CC RID: 6348
		private static bool IsLimit = false;

		// Token: 0x040018CD RID: 6349
		public static int[] blockLevel = new int[1024];

		// Token: 0x02000734 RID: 1844
		public class LimitData
		{
			// Token: 0x170007FF RID: 2047
			// (get) Token: 0x060031B9 RID: 12729 RVA: 0x00169FA9 File Offset: 0x001681A9
			// (set) Token: 0x060031BA RID: 12730 RVA: 0x00169FB1 File Offset: 0x001681B1
			public int WaterLength { get; set; }

			// Token: 0x17000800 RID: 2048
			// (get) Token: 0x060031BB RID: 12731 RVA: 0x00169FBA File Offset: 0x001681BA
			// (set) Token: 0x060031BC RID: 12732 RVA: 0x00169FC2 File Offset: 0x001681C2
			public int MagmaLength { get; set; }

			// Token: 0x17000801 RID: 2049
			// (get) Token: 0x060031BD RID: 12733 RVA: 0x00169FCB File Offset: 0x001681CB
			// (set) Token: 0x060031BE RID: 12734 RVA: 0x00169FD3 File Offset: 0x001681D3
			public bool LimitBlockBreak { get; set; }

			// Token: 0x17000802 RID: 2050
			// (get) Token: 0x060031BF RID: 12735 RVA: 0x00169FDC File Offset: 0x001681DC
			// (set) Token: 0x060031C0 RID: 12736 RVA: 0x00169FE4 File Offset: 0x001681E4
			public bool LimitExplode { get; set; }

			// Token: 0x17000803 RID: 2051
			// (get) Token: 0x060031C1 RID: 12737 RVA: 0x00169FED File Offset: 0x001681ED
			// (set) Token: 0x060031C2 RID: 12738 RVA: 0x00169FF5 File Offset: 0x001681F5
			public bool LimitView { get; set; }

			// Token: 0x17000804 RID: 2052
			// (get) Token: 0x060031C3 RID: 12739 RVA: 0x00169FFE File Offset: 0x001681FE
			// (set) Token: 0x060031C4 RID: 12740 RVA: 0x0016A006 File Offset: 0x00168206
			public int LimitViewLength { get; set; }

			// Token: 0x060031C5 RID: 12741 RVA: 0x0016A00F File Offset: 0x0016820F
			public LimitData()
			{
				this.WaterLength = WaterBlock.WaterMaxLevel;
				this.MagmaLength = MagmaBlock.MagmaMaxLevel;
				this.LimitBlockBreak = true;
				this.LimitExplode = false;
				this.LimitView = false;
				this.LimitViewLength = 4;
			}
		}
	}
}
