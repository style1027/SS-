using System;
using System.IO;

namespace Engine
{
	// Token: 0x0200009E RID: 158
	public class StreamLogSink : ILogSink
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00026DED File Offset: 0x00024FED
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x00026DF5 File Offset: 0x00024FF5
		public LogType MinimumLogType { get; set; }

		// Token: 0x0600070D RID: 1805 RVA: 0x00026DFE File Offset: 0x00024FFE
		public StreamLogSink(Stream stream)
		{
			this.m_writer = new StreamWriter(stream);
			stream.Position = stream.Length;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00026E24 File Offset: 0x00025024
		public void Log(LogType logType, string message)
		{
			bool flag = logType >= this.MinimumLogType;
			if (flag)
			{
				string str;
				switch (logType)
				{
				case LogType.Debug:
					str = "DEBUG: ";
					break;
				case LogType.Verbose:
					str = "INFO: ";
					break;
				case LogType.Information:
					str = "INFO: ";
					break;
				case LogType.Warning:
					str = "WARNING: ";
					break;
				case LogType.Error:
					str = "ERROR: ";
					break;
				default:
					str = string.Empty;
					break;
				}
				this.m_writer.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + str + message);
				this.m_writer.Flush();
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00026ECE File Offset: 0x000250CE
		public void Dispose()
		{
			this.m_writer.Dispose();
		}

		// Token: 0x0400037B RID: 891
		private StreamWriter m_writer;
	}
}
