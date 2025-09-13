using System;
using Engine;

namespace Game
{
	// Token: 0x02000166 RID: 358
	public static class ServerDisplayHelper
	{
		// Token: 0x06000797 RID: 1943 RVA: 0x0002E0C8 File Offset: 0x0002C2C8
		public static string TruncateServerName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return "";
			}
			int maxLength = 16;
			int currentLength = 0;
			string result = "";
			foreach (char c in name)
			{
				int charLength = (c > '\u007f') ? 2 : 1;
				if (currentLength + charLength > maxLength)
				{
					result += "...";
					break;
				}
				result += c.ToString();
				currentLength += charLength;
			}
			return result;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0002E14C File Offset: 0x0002C34C
		public static string GetSeasonText(Season season, float timeOfSeason)
		{
			string seasonName;
			switch (season)
			{
			case Season.Summer:
				seasonName = ((timeOfSeason < 0.33f) ? "立夏" : ((timeOfSeason < 0.67f) ? "盛夏" : "末夏"));
				break;
			case Season.Autumn:
				seasonName = ((timeOfSeason < 0.33f) ? "初秋" : ((timeOfSeason < 0.67f) ? "桂秋" : "深秋"));
				break;
			case Season.Winter:
				seasonName = ((timeOfSeason < 0.33f) ? "开冬" : ((timeOfSeason < 0.67f) ? "仲冬" : "腊冬"));
				break;
			case Season.Spring:
				seasonName = ((timeOfSeason < 0.33f) ? "新春" : ((timeOfSeason < 0.67f) ? "春半" : "暮春"));
				break;
			default:
				seasonName = "未知";
				break;
			}
			return LanguageControl.Get(new string[]
			{
				"SubsystemSeasons",
				seasonName
			});
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0002E22C File Offset: 0x0002C42C
		public static string FormatServerInfo(SimpleServer server, bool isNarrowScreen)
		{
			if (server.State == ServerState.Online)
			{
				string playerInfo = string.Format("{0:D2}/{1:D2}", server.PlayerCount, server.MaxPlayerCount);
				string gameModeText = LanguageControl.Get(new string[]
				{
					"GameMode",
					server.GameMode.ToString()
				});
				if (isNarrowScreen)
				{
					return string.Format("玩家 {0} | 模式: {1} | 延迟: {2}ms", playerInfo, gameModeText, server.Ping);
				}
				string timeOfDay = SubsystemTimeOfDay.GetTimeOfDayText(server.TimeOfDay);
				string seasonText = ServerDisplayHelper.GetSeasonText(server.Season, server.TimeOfSeason);
				return string.Format("玩家 {0} | 模式: {1} | {2} | 季节: {3} | 延迟: {4}ms", new object[]
				{
					playerInfo,
					gameModeText,
					timeOfDay,
					seasonText,
					server.Ping
				});
			}
			else
			{
				if (server.State == ServerState.Checking)
				{
					return "检查连接中...";
				}
				if (server.State == ServerState.Offline)
				{
					return "连接失败";
				}
				return "等待检查";
			}
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0002E320 File Offset: 0x0002C520
		public static string GetStatusText(SimpleServer server, bool isNarrowScreen)
		{
			if (server.IsFavorite)
			{
				switch (server.State)
				{
				case ServerState.Checking:
					return "检查中";
				case ServerState.Online:
					return "在线";
				case ServerState.Offline:
					return "离线";
				default:
					return "收藏";
				}
			}
			else
			{
				switch (server.State)
				{
				case ServerState.Checking:
					return "检查中";
				case ServerState.Online:
					return "在线";
				case ServerState.Offline:
					return "离线";
				default:
					return "未知";
				}
			}
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0002E3A0 File Offset: 0x0002C5A0
		public static Color GetStatusColor(SimpleServer server)
		{
			if (server.IsFavorite)
			{
				return new Color(255, 215, 0);
			}
			if (server.IsLocalDiscovered)
			{
				return new Color(0, 215, 255);
			}
			switch (server.State)
			{
			case ServerState.Checking:
				return Color.Yellow;
			case ServerState.Online:
				return Color.Green;
			case ServerState.Offline:
				return Color.Red;
			default:
				return Color.Gray;
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0002E413 File Offset: 0x0002C613
		public static string FormatPlayerCount(ushort playerCount, ushort maxPlayerCount)
		{
			return string.Format("{0:D2}/{1:D2}", playerCount, maxPlayerCount);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0002E42B File Offset: 0x0002C62B
		public static bool IsNarrowScreen(float screenWidth)
		{
			return screenWidth < 800f;
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0002E435 File Offset: 0x0002C635
		public static string GetGameModeText(GameMode gameMode)
		{
			return LanguageControl.Get(new string[]
			{
				"GameMode",
				gameMode.ToString()
			});
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0002E45A File Offset: 0x0002C65A
		public static string GetTimeOfDayText(float timeOfDay)
		{
			return SubsystemTimeOfDay.GetTimeOfDayText(timeOfDay);
		}
	}
}
