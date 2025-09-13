using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x02000165 RID: 357
	public static class ServerConfigParser
	{
		// Token: 0x06000792 RID: 1938 RVA: 0x0002DD6C File Offset: 0x0002BF6C
		[Obsolete("硬编码服务器列表已废弃，现在完全从云端获取服务器列表")]
		public static List<SimpleServer> GetHardcodedServers()
		{
			Log.Information("硬编码服务器列表已废弃，现在完全从云端获取服务器列表");
			return new List<SimpleServer>();
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0002DD80 File Offset: 0x0002BF80
		public static Tuple<string, string> ParseServerConfig(string json)
		{
			try
			{
				json = json.Trim();
				if (!json.StartsWith("{") || !json.EndsWith("}"))
				{
					Log.Error("JSON格式错误: " + json);
					return null;
				}
				json = json.Substring(1, json.Length - 2);
				string name = "";
				string address = "";
				string[] pairs = json.Split(new char[]
				{
					','
				});
				foreach (string pair in pairs)
				{
					string trimmedPair = pair.Trim();
					int colonIndex = trimmedPair.IndexOf(':');
					if (colonIndex > 0)
					{
						string key = trimmedPair.Substring(0, colonIndex).Trim().Trim(new char[]
						{
							'"'
						});
						string value = trimmedPair.Substring(colonIndex + 1).Trim().Trim(new char[]
						{
							'"'
						});
						if (key == "name")
						{
							name = value;
						}
						else if (key == "address")
						{
							address = value;
						}
					}
				}
				if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(address))
				{
					return new Tuple<string, string>(name, address);
				}
				Log.Error(string.Concat(new string[]
				{
					"解析失败: name='",
					name,
					"', address='",
					address,
					"'"
				}));
			}
			catch (Exception ex)
			{
				Log.Error("JSON解析错误: " + ex.Message);
			}
			return null;
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0002DF20 File Offset: 0x0002C120
		[Obsolete("硬编码服务器列表已废弃，现在完全从云端获取服务器列表")]
		public static bool IsServerInHardcodedList(string address)
		{
			return false;
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x0002DF24 File Offset: 0x0002C124
		public static List<Tuple<string, string>> ParseFavoriteServersJson(string json)
		{
			List<Tuple<string, string>> result = new List<Tuple<string, string>>();
			try
			{
				if (json.StartsWith("[") && json.EndsWith("]"))
				{
					json = json.Substring(1, json.Length - 2);
				}
				List<string> serverJsons = ServerConfigParser.SplitJsonArray(json);
				foreach (string serverJson in serverJsons)
				{
					Tuple<string, string> config = ServerConfigParser.ParseServerConfig(serverJson);
					if (config != null)
					{
						result.Add(config);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error("解析收藏服务器JSON失败: " + ex.Message);
			}
			return result;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0002DFE0 File Offset: 0x0002C1E0
		private static List<string> SplitJsonArray(string json)
		{
			List<string> result = new List<string>();
			string current = "";
			int braceCount = 0;
			bool inQuotes = false;
			bool escapeNext = false;
			foreach (char c in json)
			{
				if (escapeNext)
				{
					current += c.ToString();
					escapeNext = false;
				}
				else if (c == '\\')
				{
					current += c.ToString();
					escapeNext = true;
				}
				else
				{
					if (c == '"')
					{
						inQuotes = !inQuotes;
					}
					if (!inQuotes)
					{
						if (c == '{')
						{
							braceCount++;
						}
						else if (c == '}')
						{
							braceCount--;
						}
						else if (c == ',' && braceCount == 0)
						{
							if (!string.IsNullOrWhiteSpace(current))
							{
								result.Add(current.Trim());
							}
							current = "";
							goto IL_B2;
						}
					}
					current += c.ToString();
				}
				IL_B2:;
			}
			if (!string.IsNullOrWhiteSpace(current))
			{
				result.Add(current.Trim());
			}
			return result;
		}
	}
}
