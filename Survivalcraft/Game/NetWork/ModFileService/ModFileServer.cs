using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using Engine;
using Newtonsoft.Json;

namespace Game.NetWork.ModFileService
{
	// Token: 0x02000498 RID: 1176
	public static class ModFileServer
	{
		// Token: 0x0600296A RID: 10602 RVA: 0x0015306C File Offset: 0x0015126C
		public static void StartServer(string address)
		{
			ModFileServer.listener.Start();
			ModFileServer.listener.Prefixes.Add(address);
			foreach (ModInfoData modInfo in ModFileServer.ServerModInfoList)
			{
				ModFileServer.listener.Prefixes.Add(address + modInfo.modMd5 + "/");
			}
			ThreadPool.QueueUserWorkItem(delegate(object o)
			{
				ModFileServer.Listen(address);
			});
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x0015311C File Offset: 0x0015131C
		private static void Listen(string address)
		{
			while (ModFileServer.listener.IsListening)
			{
				ThreadPool.QueueUserWorkItem(delegate(object c)
				{
					HttpListenerContext context = c as HttpListenerContext;
					try
					{
						string requestUrl = context.Request.Url.AbsolutePath;
						if (requestUrl == string.Empty || requestUrl == "/")
						{
							byte[] buffer = Encoding.UTF8.GetBytes(ModFileServer.ServerModInfoData);
							context.Response.ContentLength64 = (long)buffer.Length;
							context.Response.OutputStream.Write(buffer, 0, buffer.Length);
						}
						else
						{
							string modMd5 = requestUrl.Split(new char[]
							{
								'/'
							})[1];
							ModInfoData modInfo = ModFileServer.ServerModInfoList.FirstOrDefault((ModInfoData m) => m.modMd5 == modMd5);
							if (modInfo != null)
							{
								string filePath = Path.Combine(Utils.ModFileDirectory, modInfo.modName);
								if (File.Exists(filePath))
								{
									try
									{
										context.Response.ContentType = "application/zip";
										string encodedFileName = Uri.EscapeDataString(modInfo.modName);
										context.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + encodedFileName + "\"; filename*=UTF-8''" + encodedFileName);
										using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
										{
											byte[] buffer2 = new byte[16384];
											int read;
											while ((read = fs.Read(buffer2, 0, buffer2.Length)) > 0)
											{
												context.Response.OutputStream.Write(buffer2, 0, read);
											}
										}
										goto IL_1BB;
									}
									catch (Exception ex)
									{
										Log.Error("发送文件时发生异常: " + ex.Message);
										context.Response.StatusCode = 500;
										goto IL_1BB;
									}
								}
								context.Response.StatusCode = 404;
								Log.Error("未找到文件");
							}
							else
							{
								context.Response.StatusCode = 404;
								Log.Error("未找到文件");
							}
						}
						IL_1BB:;
					}
					catch (Exception ex2)
					{
						Log.Error(ex2.Message);
					}
					finally
					{
						context.Response.OutputStream.Close();
						context.Response.Close();
					}
				}, ModFileServer.listener.GetContext());
			}
		}

		// Token: 0x04001B77 RID: 7031
		public static HttpListener listener = new HttpListener();

		// Token: 0x04001B78 RID: 7032
		public static List<ModInfoData> ServerModInfoList = Utils.GetModInfoDatas();

		// Token: 0x04001B79 RID: 7033
		public static string ServerModInfoData = JsonConvert.SerializeObject(ModFileServer.ServerModInfoList);
	}
}
