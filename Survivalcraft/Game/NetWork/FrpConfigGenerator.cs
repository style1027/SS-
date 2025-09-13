using System;
using System.IO;
using Engine;

namespace Game.NetWork
{
	// Token: 0x0200045D RID: 1117
	public static class FrpConfigGenerator
	{
		// Token: 0x06002615 RID: 9749 RVA: 0x00143A7C File Offset: 0x00141C7C
		public static string GenerateConfig(FrpNode node, int localPort, string roomId)
		{
			return string.Format("[common]\r\nserver_addr = {0}\r\nserver_port = {1}\r\nlog_level = info\r\nlog_max_days = 3\r\n\r\n[{2}]\r\ntype = udp\r\nlocal_ip = 127.0.0.1\r\nlocal_port = {3}\r\nremote_port = 50000\r\nuse_encryption = true\r\nuse_compression = true", new object[]
			{
				node.ServerAddr,
				node.ServerPort,
				roomId,
				localPort
			});
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x00143AC0 File Offset: 0x00141CC0
		public static string CreateSecureConfig(FrpNode node, int localPort, string roomId)
		{
			string result;
			try
			{
				Directory.CreateDirectory(FrpConfigGenerator.ConfigDir);
				string fileName = string.Format("frpc_{0}_{1}.ini", roomId, DateTime.Now.Ticks);
				string configPath = Path.Combine(FrpConfigGenerator.ConfigDir, fileName);
				string configContent = FrpConfigGenerator.GenerateConfig(node, localPort, roomId);
				File.WriteAllText(configPath, configContent);
				Log.Information("FRP配置文件已创建: " + configPath);
				result = configPath;
			}
			catch (Exception ex)
			{
				Log.Error("创建FRP配置文件失败: " + ex.Message);
				throw;
			}
			return result;
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x00143B54 File Offset: 0x00141D54
		public static void CleanupConfig(string configPath)
		{
			try
			{
				if (File.Exists(configPath))
				{
					File.Delete(configPath);
					Log.Information("FRP配置文件已清理: " + configPath);
				}
			}
			catch (Exception ex)
			{
				Log.Warning("清理FRP配置文件失败: " + ex.Message);
			}
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x00143BAC File Offset: 0x00141DAC
		public static void CleanupOldConfigs()
		{
			try
			{
				if (Directory.Exists(FrpConfigGenerator.ConfigDir))
				{
					string[] files = Directory.GetFiles(FrpConfigGenerator.ConfigDir, "frpc_*.ini");
					DateTime cutoffTime = DateTime.Now.AddHours(-1.0);
					foreach (string file in files)
					{
						FileInfo fileInfo = new FileInfo(file);
						if (fileInfo.CreationTime < cutoffTime)
						{
							try
							{
								File.Delete(file);
								Log.Information("清理旧配置文件: " + file);
							}
							catch (Exception ex)
							{
								Log.Warning("清理旧配置文件失败 " + file + ": " + ex.Message);
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				Log.Warning("清理旧配置文件失败: " + ex2.Message);
			}
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x00143C98 File Offset: 0x00141E98
		public static bool ValidateConfig(string configPath)
		{
			bool result;
			try
			{
				if (!File.Exists(configPath))
				{
					result = false;
				}
				else
				{
					string content = File.ReadAllText(configPath);
					result = (content.Contains("[common]") && content.Contains("server_addr") && content.Contains("server_port"));
				}
			}
			catch (Exception ex)
			{
				Log.Warning("验证FRP配置文件失败: " + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x00143D10 File Offset: 0x00141F10
		public static string GetConfigDirectory()
		{
			return FrpConfigGenerator.ConfigDir;
		}

		// Token: 0x04001980 RID: 6528
		private static readonly string ConfigDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Survivalcraft", "FRP");
	}
}
