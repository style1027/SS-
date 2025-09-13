using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Engine;

namespace Game.NetWork
{
	// Token: 0x02000461 RID: 1121
	public static class FrpResourceManager
	{
		// Token: 0x0600263A RID: 9786 RVA: 0x00144604 File Offset: 0x00142804
		public static Task<string> GetFrpcPathAsync()
		{
			FrpResourceManager.<GetFrpcPathAsync>d__2 <GetFrpcPathAsync>d__;
			<GetFrpcPathAsync>d__.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
			<GetFrpcPathAsync>d__.<>1__state = -1;
			<GetFrpcPathAsync>d__.<>t__builder.Start<FrpResourceManager.<GetFrpcPathAsync>d__2>(ref <GetFrpcPathAsync>d__);
			return <GetFrpcPathAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x00144640 File Offset: 0x00142840
		public static string GetFrpcPath()
		{
			object lockObject = FrpResourceManager._lockObject;
			string extractedFrpcPath;
			lock (lockObject)
			{
				if (FrpResourceManager._extractedFrpcPath != null && File.Exists(FrpResourceManager._extractedFrpcPath))
				{
					extractedFrpcPath = FrpResourceManager._extractedFrpcPath;
				}
				else
				{
					if (!FrpDownloadManager.IsCacheAvailable())
					{
						throw new FileNotFoundException("无法找到frpc.exe，需要从云端下载");
					}
					FrpResourceManager._extractedFrpcPath = FrpDownloadManager.CachedFrpcPath;
					Log.Information("使用缓存的FRPC: " + FrpResourceManager._extractedFrpcPath);
					extractedFrpcPath = FrpResourceManager._extractedFrpcPath;
				}
			}
			return extractedFrpcPath;
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x001446CC File Offset: 0x001428CC
		public static bool NeedsDownload()
		{
			return !FrpDownloadManager.IsCacheAvailable();
		}

		// Token: 0x04001988 RID: 6536
		private static string _extractedFrpcPath = null;

		// Token: 0x04001989 RID: 6537
		private static readonly object _lockObject = new object();
	}
}
