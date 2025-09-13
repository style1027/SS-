using System;
using System.IO;
using System.Text;

namespace Engine
{
	// Token: 0x02000088 RID: 136
	public class ConsoleLogSink : ILogSink
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x0001EA42 File Offset: 0x0001CC42
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x0001EA4A File Offset: 0x0001CC4A
		public LogType MinimumLogType { get; set; }

		// Token: 0x06000552 RID: 1362 RVA: 0x0001EA54 File Offset: 0x0001CC54
		public void Log(LogType logType, string message)
		{
			TextWriter originalOut = Console.Out;
			StreamWriter utf8Output = new StreamWriter(Console.OpenStandardOutput(), Encoding.UTF8)
			{
				AutoFlush = true
			};
			Console.SetOut(utf8Output);
			bool flag = logType >= this.MinimumLogType;
			if (flag)
			{
				string value;
				TextWriter textWriter;
				switch (logType)
				{
				case LogType.Debug:
					value = "DEBUG: ";
					textWriter = Console.Out;
					break;
				case LogType.Verbose:
					value = "INFO: ";
					textWriter = Console.Out;
					break;
				case LogType.Information:
					value = "INFO: ";
					textWriter = Console.Out;
					break;
				case LogType.Warning:
					value = "WARNING: ";
					textWriter = Console.Out;
					break;
				case LogType.Error:
					value = "ERROR: ";
					textWriter = Console.Error;
					break;
				default:
					value = string.Empty;
					textWriter = Console.Out;
					break;
				}
				textWriter.Write(DateTime.Now.ToString("HH:mm:ss.fff"));
				textWriter.Write(" ");
				textWriter.Write(value);
				textWriter.WriteLine(message);
			}
			Console.SetOut(originalOut);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0001EB5B File Offset: 0x0001CD5B
		public void Dispose()
		{
		}
	}
}
