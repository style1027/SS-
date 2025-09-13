using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using Engine;

namespace Game.NetWork.ModFileService
{
	// Token: 0x0200049A RID: 1178
	public static class Utils
	{
		// Token: 0x0600296E RID: 10606 RVA: 0x001531AC File Offset: 0x001513AC
		public static List<ModInfoData> GetModInfoDatas()
		{
			List<ModEntity> modList = ModsManager.ModList;
			List<ModInfoData> modInfoData = new List<ModInfoData>();
			FastDebugModEntity fastDebugModEntity = (FastDebugModEntity)modList.Find((ModEntity px) => px.modInfo.PackageName == "com.fastdebug");
			foreach (KeyValuePair<string, FileInfo> modFlieInfo in fastDebugModEntity.FModFiles)
			{
				modInfoData.Add(new ModInfoData
				{
					modName = modFlieInfo.Value.Name,
					modMd5 = Utils.GetModMd5(modFlieInfo.Value),
					modSize = modFlieInfo.Value.Length
				});
			}
			return modInfoData;
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x00153274 File Offset: 0x00151474
		public static bool ModInfoListsHaveSameMd5s(List<ModInfoData> list1, List<ModInfoData> list2)
		{
			if (list1.Count != list2.Count)
			{
				return false;
			}
			List<ModInfoData> sortedList = (from mod in list1
			orderby mod.modMd5
			select mod).ToList<ModInfoData>();
			List<ModInfoData> sortedList2 = (from mod in list2
			orderby mod.modMd5
			select mod).ToList<ModInfoData>();
			for (int i = 0; i < sortedList.Count; i++)
			{
				if (sortedList[i].modMd5 != sortedList2[i].modMd5)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x0015331C File Offset: 0x0015151C
		public static string GetModMd5(FileInfo fileInfo)
		{
			string md;
			using (FileStream fileStream = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				byte[] data = new byte[fileStream.Length];
				fileStream.Read(data, 0, data.Length);
				md = ModsManager.GetMd5(data);
			}
			return md;
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x00153370 File Offset: 0x00151570
		public static void RemoveAllModFile()
		{
			if (Directory.Exists(Utils.ModFileDirectory))
			{
				Directory.Delete(Utils.ModFileDirectory, true);
			}
			Directory.CreateDirectory(Utils.ModFileDirectory);
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x00153394 File Offset: 0x00151594
		public static void CacheAllModFile()
		{
			if (!Directory.Exists(Utils.CacheModDirectory))
			{
				Directory.CreateDirectory(Utils.CacheModDirectory);
			}
			if (!Directory.Exists(Utils.ModFileDirectory))
			{
				Directory.CreateDirectory(Utils.ModFileDirectory);
			}
			string[] files = Directory.GetFiles(Utils.ModFileDirectory);
			foreach (string file in files)
			{
				string fileName = Path.GetFileName(file);
				string destinationPath = Path.Combine(Utils.CacheModDirectory, fileName);
				File.Copy(file, destinationPath, true);
			}
			Utils.RemoveAllModFile();
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x00153414 File Offset: 0x00151614
		public static bool CopyCachedMod(ModInfoData modInfoData)
		{
			foreach (string file in Directory.GetFiles(Utils.CacheModDirectory, "*.*", SearchOption.AllDirectories))
			{
				if (Path.GetFileName(file) == modInfoData.modName && Utils.GetModMd5(new FileInfo(file)) == modInfoData.modMd5)
				{
					string fileName = Path.GetFileName(file);
					string destinationPath = Path.Combine(Utils.ModFileDirectory, fileName);
					File.Copy(file, destinationPath, true);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x00153490 File Offset: 0x00151690
		public static void HandleModDataValidationMessage(string message)
		{
			if (message.Contains("资源包") && message.Contains("校验不通过"))
			{
				int serverStartIndex = message.IndexOf("[服务端]") + "[服务端]".Length;
				int serverEndIndex = message.IndexOf("[客户端]");
				if (string.IsNullOrWhiteSpace(message.Substring(serverStartIndex, serverEndIndex - serverStartIndex)))
				{
					int clientStartIndex = message.IndexOf("[客户端]") + "[客户端]".Length;
					int clientEndIndex = message.Length;
					if (!string.IsNullOrWhiteSpace(message.Substring(clientStartIndex, clientEndIndex - clientStartIndex)))
					{
						Utils.RestartGameDueToInvalidModData();
					}
				}
			}
			if (message.Contains("The resource package") && message.Contains("verification failed"))
			{
				int serverStartIndex2 = message.IndexOf("[Server]") + "[Server]".Length;
				int serverEndIndex2 = message.IndexOf("[Client]");
				if (string.IsNullOrWhiteSpace(message.Substring(serverStartIndex2, serverEndIndex2 - serverStartIndex2)))
				{
					int clientStartIndex2 = message.IndexOf("[Client]") + "[Client]".Length;
					int clientEndIndex2 = message.Length;
					if (!string.IsNullOrWhiteSpace(message.Substring(clientStartIndex2, clientEndIndex2 - clientStartIndex2)))
					{
						Utils.RestartGameDueToInvalidModData();
						return;
					}
				}
			}
			else if (message.Contains("Mod验证不通过。请去掉多余的mod或添加服务器所需要的mod") && Directory.GetFiles(Utils.ModFileDirectory).Length != 0)
			{
				Utils.RestartGameDueToInvalidModData();
			}
		}

		// Token: 0x06002975 RID: 10613 RVA: 0x001535D0 File Offset: 0x001517D0
		public static void RestartGameDueToInvalidModData()
		{
			Utils.CacheAllModFile();
			Screen m_gameLoadingScreen = ScreensManager.m_screens["GameLoading"];
			if (m_gameLoadingScreen != null)
			{
				Type type = typeof(GameLoadingScreen);
				BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
				FieldInfo proEpInfo = type.GetField("m_serverEndPoint", flags);
				FieldInfo proPwdInfo = type.GetField("m_password", flags);
				IPEndPoint serverEp = (IPEndPoint)proEpInfo.GetValue(m_gameLoadingScreen);
				string serverPwd = (string)proPwdInfo.GetValue(m_gameLoadingScreen);
				SettingsManager.WillEnterServer = serverEp.ToString();
				SettingsManager.WillEnterServerPwd = (serverPwd ?? string.Empty);
				SettingsManager.SaveSettings();
				GameRestarter.RestartGame();
			}
		}

		// Token: 0x04001B7F RID: 7039
		public static string ModFileDirectory = Storage.GetSystemPath(ModsManager.ModsPath);

		// Token: 0x04001B80 RID: 7040
		public static string CacheModDirectory = Storage.GetSystemPath("app:/ModsCache");
	}
}
