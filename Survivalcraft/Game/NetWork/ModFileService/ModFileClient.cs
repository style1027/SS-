using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Game.NetWork.ModFileService
{
	// Token: 0x02000497 RID: 1175
	public static class ModFileClient
	{
		// Token: 0x06002964 RID: 10596 RVA: 0x00152E73 File Offset: 0x00151073
		public static void DownloadModAndJoinServer(string address, IPEndPoint ep, string pwd)
		{
			ModFileClient.BusyDialog.LargeMessage = "正在连接至模组服务器";
			ModFileClient.BusyDialog.SmallMessage = string.Empty;
			DialogsManager.ShowDialog(null, ModFileClient.BusyDialog);
			ModFileClient.StartClient(address, ep, pwd);
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x00152EA8 File Offset: 0x001510A8
		public static void StartClient(string address, IPEndPoint ep, string pwd)
		{
			ModFileClient.<StartClient>d__2 <StartClient>d__;
			<StartClient>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<StartClient>d__.address = address;
			<StartClient>d__.ep = ep;
			<StartClient>d__.pwd = pwd;
			<StartClient>d__.<>1__state = -1;
			<StartClient>d__.<>t__builder.Start<ModFileClient.<StartClient>d__2>(ref <StartClient>d__);
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x00152EF0 File Offset: 0x001510F0
		public static Task DownloadMod(HttpClient client, List<ModInfoData> modInfoDatas, int index, string serverAddress)
		{
			ModFileClient.<DownloadMod>d__3 <DownloadMod>d__;
			<DownloadMod>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<DownloadMod>d__.client = client;
			<DownloadMod>d__.modInfoDatas = modInfoDatas;
			<DownloadMod>d__.index = index;
			<DownloadMod>d__.serverAddress = serverAddress;
			<DownloadMod>d__.<>1__state = -1;
			<DownloadMod>d__.<>t__builder.Start<ModFileClient.<DownloadMod>d__3>(ref <DownloadMod>d__);
			return <DownloadMod>d__.<>t__builder.Task;
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x00152F4C File Offset: 0x0015114C
		public static Task MultithreadDownloadMod(HttpClient client, List<ModInfoData> modInfoDatas, int index, string serverAddress, int maxThread)
		{
			ModFileClient.<MultithreadDownloadMod>d__4 <MultithreadDownloadMod>d__;
			<MultithreadDownloadMod>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<MultithreadDownloadMod>d__.client = client;
			<MultithreadDownloadMod>d__.modInfoDatas = modInfoDatas;
			<MultithreadDownloadMod>d__.index = index;
			<MultithreadDownloadMod>d__.serverAddress = serverAddress;
			<MultithreadDownloadMod>d__.maxThread = maxThread;
			<MultithreadDownloadMod>d__.<>1__state = -1;
			<MultithreadDownloadMod>d__.<>t__builder.Start<ModFileClient.<MultithreadDownloadMod>d__4>(ref <MultithreadDownloadMod>d__);
			return <MultithreadDownloadMod>d__.<>t__builder.Task;
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x00152FB0 File Offset: 0x001511B0
		public static void UpdateDownloadProcess(List<ModInfoData> modInfoDatas, int index, long downloadedByteCount)
		{
			double downloadedM = (double)downloadedByteCount / 1048576.0;
			double fileSizeM = (double)modInfoDatas[index].modSize / 1048576.0;
			ModFileClient.BusyDialog.LargeMessage = "正在下载模组" + modInfoDatas[index].modName + string.Format("({0}/{1})", index, modInfoDatas.Count);
			ModFileClient.BusyDialog.SmallMessage = string.Format("{0:0.00}% - ", downloadedM / fileSizeM * 100.0) + string.Format("({0:0.00}MB/{1:0.00}MB)", downloadedM, fileSizeM);
		}

		// Token: 0x04001B76 RID: 7030
		public static BusyDialog BusyDialog = new BusyDialog(null, null);
	}
}
