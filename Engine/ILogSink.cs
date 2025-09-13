using System;

namespace Engine
{
	// Token: 0x0200008D RID: 141
	public interface ILogSink
	{
		// Token: 0x06000581 RID: 1409
		void Log(LogType type, string message);
	}
}
