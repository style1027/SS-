using System;

namespace LiteNetLib
{
	// Token: 0x02000016 RID: 22
	public static class NetDebug
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00003018 File Offset: 0x00001218
		private static void WriteLogic(NetLogLevel logLevel, string str, params object[] args)
		{
			object debugLogLock = NetDebug.DebugLogLock;
			lock (debugLogLock)
			{
				bool flag = NetDebug.Logger == null;
				if (flag)
				{
					Console.WriteLine(str, args);
				}
				else
				{
					NetDebug.Logger.WriteNet(logLevel, str, args);
				}
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003078 File Offset: 0x00001278
		internal static void Write(string str, params object[] args)
		{
			NetDebug.WriteLogic(NetLogLevel.Trace, str, args);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003084 File Offset: 0x00001284
		internal static void Write(NetLogLevel level, string str, params object[] args)
		{
			NetDebug.WriteLogic(level, str, args);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003090 File Offset: 0x00001290
		internal static void WriteForce(string str, params object[] args)
		{
			NetDebug.WriteLogic(NetLogLevel.Trace, str, args);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000309C File Offset: 0x0000129C
		internal static void WriteForce(NetLogLevel level, string str, params object[] args)
		{
			NetDebug.WriteLogic(level, str, args);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000030A8 File Offset: 0x000012A8
		internal static void WriteError(string str, params object[] args)
		{
			NetDebug.WriteLogic(NetLogLevel.Error, str, args);
		}

		// Token: 0x04000052 RID: 82
		public static INetLogger Logger = null;

		// Token: 0x04000053 RID: 83
		private static readonly object DebugLogLock = new object();
	}
}
