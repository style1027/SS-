using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Engine
{
	// Token: 0x0200008F RID: 143
	public static class Log
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0001FA09 File Offset: 0x0001DC09
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x0001FA10 File Offset: 0x0001DC10
		public static LogType MinimumLogType { get; set; } = LogType.Debug;

		// Token: 0x06000590 RID: 1424 RVA: 0x0001FA18 File Offset: 0x0001DC18
		public static void AddLogMsg(string msg)
		{
			Action<string> msgAdded = Log.MsgAdded;
			if (msgAdded != null)
			{
				msgAdded(msg);
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0001FA4C File Offset: 0x0001DC4C
		public static void Write(LogType type, string message)
		{
			bool flag = Log.m_logSinks.Count > 0 && type >= Log.MinimumLogType;
			if (flag)
			{
				object @lock = Log.m_lock;
				lock (@lock)
				{
					foreach (ILogSink logSink in Log.m_logSinks)
					{
						try
						{
							logSink.Log(type, message);
						}
						catch
						{
						}
					}
				}
			}
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001FB0C File Offset: 0x0001DD0C
		[Conditional("DEBUG")]
		public static void Debug(object message)
		{
			Log.Write(LogType.Debug, (message != null) ? message.ToString() : "null");
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001FB26 File Offset: 0x0001DD26
		[Conditional("DEBUG")]
		public static void Debug(string message)
		{
			Log.Write(LogType.Debug, message);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001FB31 File Offset: 0x0001DD31
		[Conditional("DEBUG")]
		public static void Debug(string format, params object[] parameters)
		{
			Log.Write(LogType.Debug, string.Format(format, parameters));
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0001FB42 File Offset: 0x0001DD42
		public static void Verbose(object message)
		{
			Log.Write(LogType.Verbose, (message != null) ? message.ToString() : "null");
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0001FB5C File Offset: 0x0001DD5C
		public static void Verbose(string message)
		{
			Log.Write(LogType.Verbose, message);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0001FB67 File Offset: 0x0001DD67
		public static void Verbose(string format, params object[] parameters)
		{
			Log.Write(LogType.Verbose, string.Format(format, parameters));
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001FB78 File Offset: 0x0001DD78
		public static void Information(object message)
		{
			Log.Write(LogType.Information, (message != null) ? message.ToString() : "null");
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001FB92 File Offset: 0x0001DD92
		public static void Information(string message)
		{
			Log.Write(LogType.Information, message);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001FB9D File Offset: 0x0001DD9D
		public static void Information(string format, params object[] parameters)
		{
			Log.Write(LogType.Information, string.Format(format, parameters));
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001FBAE File Offset: 0x0001DDAE
		public static void Warning(object message)
		{
			Log.Write(LogType.Warning, (message != null) ? message.ToString() : "null");
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001FBC8 File Offset: 0x0001DDC8
		public static void Warning(string message)
		{
			Log.Write(LogType.Warning, message);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001FBD3 File Offset: 0x0001DDD3
		public static void Warning(string format, params object[] parameters)
		{
			Log.Write(LogType.Warning, string.Format(format, parameters));
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001FBE4 File Offset: 0x0001DDE4
		public static void Error(object message)
		{
			Log.Write(LogType.Error, (message != null) ? message.ToString() : "null");
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001FBFE File Offset: 0x0001DDFE
		public static void Error(string message)
		{
			Log.Write(LogType.Error, message);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001FC09 File Offset: 0x0001DE09
		public static void Error(string format, params object[] parameters)
		{
			Log.Write(LogType.Error, string.Format(format, parameters));
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001FC1C File Offset: 0x0001DE1C
		public static void AddLogSink(ILogSink logSink)
		{
			object @lock = Log.m_lock;
			lock (@lock)
			{
				bool flag2 = !Log.m_logSinks.Contains(logSink);
				if (flag2)
				{
					Log.m_logSinks.Add(logSink);
				}
			}
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001FC7C File Offset: 0x0001DE7C
		public static void RemoveLogSink(ILogSink logSink)
		{
			object @lock = Log.m_lock;
			lock (@lock)
			{
				Log.m_logSinks.Remove(logSink);
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001FCC8 File Offset: 0x0001DEC8
		public static void RemoveAllLogSinks()
		{
			object @lock = Log.m_lock;
			lock (@lock)
			{
				Log.m_logSinks.Clear();
			}
		}

		// Token: 0x04000331 RID: 817
		private static object m_lock = new object();

		// Token: 0x04000332 RID: 818
		private static List<ILogSink> m_logSinks = new List<ILogSink>();

		// Token: 0x04000334 RID: 820
		public static Action<string> MsgAdded;
	}
}
