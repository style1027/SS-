using System;

namespace Engine
{
	// Token: 0x02000089 RID: 137
	public class DebugLogSink : ILogSink
	{
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x0001EB67 File Offset: 0x0001CD67
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x0001EB6F File Offset: 0x0001CD6F
		public LogType MinimumLogType { get; set; }

		// Token: 0x06000557 RID: 1367 RVA: 0x0001EB78 File Offset: 0x0001CD78
		public void Log(LogType logType, string message)
		{
			bool flag = logType > this.MinimumLogType;
			if (flag)
			{
				if (logType > LogType.Error)
				{
					string empty = string.Empty;
				}
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001EBA7 File Offset: 0x0001CDA7
		public void Dispose()
		{
		}
	}
}
