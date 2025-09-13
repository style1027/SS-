using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Engine;

namespace Game
{
	// Token: 0x0200015F RID: 351
	public static class FrpDownloadDialog
	{
		// Token: 0x06000731 RID: 1841 RVA: 0x0002C188 File Offset: 0x0002A388
		public static Task<bool> ShowAndDownloadAsync()
		{
			FrpDownloadDialog.<ShowAndDownloadAsync>d__2 <ShowAndDownloadAsync>d__;
			<ShowAndDownloadAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ShowAndDownloadAsync>d__.<>1__state = -1;
			<ShowAndDownloadAsync>d__.<>t__builder.Start<FrpDownloadDialog.<ShowAndDownloadAsync>d__2>(ref <ShowAndDownloadAsync>d__);
			return <ShowAndDownloadAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0002C1C4 File Offset: 0x0002A3C4
		private static void OnDownloadProgressChanged(int percentage)
		{
			if (FrpDownloadDialog.m_busyDialog != null)
			{
				Dispatcher.Dispatch(delegate
				{
					FrpDownloadDialog.m_busyDialog.LargeMessage = string.Format("正在下载FRP工具 {0}%", percentage);
				}, false);
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0002C1F8 File Offset: 0x0002A3F8
		private static void OnDownloadStatusChanged(string status)
		{
			if (FrpDownloadDialog.m_busyDialog != null)
			{
				Dispatcher.Dispatch(delegate
				{
					FrpDownloadDialog.m_busyDialog.SmallMessage = status;
				}, false);
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0002C22C File Offset: 0x0002A42C
		private static void OnDownloadDetailChanged(long bytesReceived, long totalBytes, double speed)
		{
			if (FrpDownloadDialog.m_busyDialog != null)
			{
				Dispatcher.Dispatch(delegate
				{
					string sizeInfo = FrpDownloadDialog.FormatBytes(bytesReceived) + " / " + FrpDownloadDialog.FormatBytes(totalBytes);
					string speedInfo = (speed > 0.0) ? (" (" + FrpDownloadDialog.FormatBytes((long)speed) + "/s)") : "";
					FrpDownloadDialog.m_busyDialog.SmallMessage = sizeInfo + speedInfo;
				}, false);
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0002C270 File Offset: 0x0002A470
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

		// Token: 0x0400035C RID: 860
		private static BusyDialog m_busyDialog;

		// Token: 0x0400035D RID: 861
		private static TaskCompletionSource<bool> m_downloadTask;
	}
}
