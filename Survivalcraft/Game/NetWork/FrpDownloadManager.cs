using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Engine;

namespace Game.NetWork
{
	// Token: 0x02000462 RID: 1122
	public static class FrpDownloadManager
	{
		// Token: 0x1400002E RID: 46
		// (add) Token: 0x0600263E RID: 9790 RVA: 0x001446EC File Offset: 0x001428EC
		// (remove) Token: 0x0600263F RID: 9791 RVA: 0x00144720 File Offset: 0x00142920
		public static event Action<int> DownloadProgressChanged;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06002640 RID: 9792 RVA: 0x00144754 File Offset: 0x00142954
		// (remove) Token: 0x06002641 RID: 9793 RVA: 0x00144788 File Offset: 0x00142988
		public static event Action<string> DownloadStatusChanged;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06002642 RID: 9794 RVA: 0x001447BC File Offset: 0x001429BC
		// (remove) Token: 0x06002643 RID: 9795 RVA: 0x001447F0 File Offset: 0x001429F0
		public static event Action<long, long, double> DownloadDetailChanged;

		// Token: 0x06002644 RID: 9796 RVA: 0x00144824 File Offset: 0x00142A24
		public static bool IsCacheAvailable()
		{
			bool result;
			try
			{
				if (!File.Exists(FrpDownloadManager.CachedFrpcPath))
				{
					result = false;
				}
				else
				{
					FileInfo fileInfo = new FileInfo(FrpDownloadManager.CachedFrpcPath);
					if (fileInfo.Length < 5242880L)
					{
						Log.Warning(string.Format("缓存的frpc.exe文件过小: {0} bytes", fileInfo.Length));
						result = false;
					}
					else
					{
						Log.Information("找到有效的frpc.exe缓存: " + FrpDownloadManager.CachedFrpcPath);
						result = true;
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error("检查frpc.exe缓存失败: " + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x001448BC File Offset: 0x00142ABC
		public static Task<DownloadResult> DownloadFrpcAsync()
		{
			FrpDownloadManager.<DownloadFrpcAsync>d__15 <DownloadFrpcAsync>d__;
			<DownloadFrpcAsync>d__.<>t__builder = AsyncTaskMethodBuilder<DownloadResult>.Create();
			<DownloadFrpcAsync>d__.<>1__state = -1;
			<DownloadFrpcAsync>d__.<>t__builder.Start<FrpDownloadManager.<DownloadFrpcAsync>d__15>(ref <DownloadFrpcAsync>d__);
			return <DownloadFrpcAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x001448F8 File Offset: 0x00142AF8
		public static Task<DownloadResult> DownloadWithRetryAsync(int maxRetries = 3)
		{
			FrpDownloadManager.<DownloadWithRetryAsync>d__16 <DownloadWithRetryAsync>d__;
			<DownloadWithRetryAsync>d__.<>t__builder = AsyncTaskMethodBuilder<DownloadResult>.Create();
			<DownloadWithRetryAsync>d__.maxRetries = maxRetries;
			<DownloadWithRetryAsync>d__.<>1__state = -1;
			<DownloadWithRetryAsync>d__.<>t__builder.Start<FrpDownloadManager.<DownloadWithRetryAsync>d__16>(ref <DownloadWithRetryAsync>d__);
			return <DownloadWithRetryAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x0014493C File Offset: 0x00142B3C
		public static bool RestoreBackup()
		{
			try
			{
				if (File.Exists(FrpDownloadManager.BackupFrpcPath))
				{
					File.Copy(FrpDownloadManager.BackupFrpcPath, FrpDownloadManager.CachedFrpcPath, true);
					Log.Information("已恢复frpc.exe备份");
					return true;
				}
			}
			catch (Exception ex)
			{
				Log.Error("恢复备份失败: " + ex.Message);
			}
			return false;
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x001449A0 File Offset: 0x00142BA0
		public static void CleanCache()
		{
			try
			{
				if (Directory.Exists(FrpDownloadManager.CacheDirectory))
				{
					Directory.Delete(FrpDownloadManager.CacheDirectory, true);
					Log.Information("已清理frpc.exe缓存");
				}
			}
			catch (Exception ex)
			{
				Log.Warning("清理缓存失败: " + ex.Message);
			}
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x001449F8 File Offset: 0x00142BF8
		private static void SaveVersionInfo()
		{
			try
			{
				string versionInfo = string.Format("Downloaded: {0:yyyy-MM-dd HH:mm:ss}\nSource: {1}", DateTime.Now, FrpDownloadManager.DownloadUrl);
				File.WriteAllText(FrpDownloadManager.VersionFilePath, versionInfo);
			}
			catch (Exception ex)
			{
				Log.Warning("保存版本信息失败: " + ex.Message);
			}
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x00144A54 File Offset: 0x00142C54
		private static void OnDownloadProgressChanged(int percentage)
		{
			Action<int> downloadProgressChanged = FrpDownloadManager.DownloadProgressChanged;
			if (downloadProgressChanged == null)
			{
				return;
			}
			downloadProgressChanged(percentage);
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x00144A66 File Offset: 0x00142C66
		private static void OnDownloadStatusChanged(string status)
		{
			Action<string> downloadStatusChanged = FrpDownloadManager.DownloadStatusChanged;
			if (downloadStatusChanged == null)
			{
				return;
			}
			downloadStatusChanged(status);
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x00144A78 File Offset: 0x00142C78
		private static void OnDownloadDetailChanged(long bytesReceived, long totalBytes, double speed)
		{
			Action<long, long, double> downloadDetailChanged = FrpDownloadManager.DownloadDetailChanged;
			if (downloadDetailChanged == null)
			{
				return;
			}
			downloadDetailChanged(bytesReceived, totalBytes, speed);
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x00144A8C File Offset: 0x00142C8C
		private static string FormatBytes(long bytes)
		{
			if (bytes < 1024L)
			{
				return string.Format("{0} B", bytes);
			}
			if (bytes < 1048576L)
			{
				return string.Format("{0:F1} KB", (double)bytes / 1024.0);
			}
			if (bytes < 1073741824L)
			{
				return string.Format("{0:F1} MB", (double)bytes / 1048576.0);
			}
			return string.Format("{0:F1} GB", (double)bytes / 1073741824.0);
		}

		// Token: 0x0400198A RID: 6538
		public static readonly string DownloadUrl = "http://111.180.203.160:34340/frpc.exe";

		// Token: 0x0400198B RID: 6539
		public static readonly string CacheDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Survivalcraft", "FrpCache");

		// Token: 0x0400198C RID: 6540
		public static readonly string CachedFrpcPath = Path.Combine(FrpDownloadManager.CacheDirectory, "frpc.exe");

		// Token: 0x0400198D RID: 6541
		public static readonly string BackupFrpcPath = Path.Combine(FrpDownloadManager.CacheDirectory, "frpc_backup.exe");

		// Token: 0x0400198E RID: 6542
		public static readonly string VersionFilePath = Path.Combine(FrpDownloadManager.CacheDirectory, "version.txt");
	}
}
