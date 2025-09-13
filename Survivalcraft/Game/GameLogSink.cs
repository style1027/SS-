using System;
using System.Collections.Generic;
using System.IO;
using Engine;

namespace Game
{
	// Token: 0x020002D8 RID: 728
	public class GameLogSink : ILogSink
	{
		// Token: 0x06001947 RID: 6471 RVA: 0x000EBE9C File Offset: 0x000EA09C
		public GameLogSink()
		{
			try
			{
				if (GameLogSink.m_stream != null)
				{
					throw new InvalidOperationException("GameLogSink already created.");
				}
				string path = Storage.CombinePaths(new string[]
				{
					"app:/Bugs",
					"Game.log"
				});
				Storage.CreateDirectory("app:/Bugs");
				GameLogSink.m_stream = Storage.OpenFile(path, OpenFileMode.CreateOrOpen);
				if (GameLogSink.m_stream.Length > 10485760L)
				{
					GameLogSink.m_stream.Dispose();
					GameLogSink.m_stream = Storage.OpenFile(path, OpenFileMode.Create);
				}
				GameLogSink.m_stream.Position = GameLogSink.m_stream.Length;
				GameLogSink.m_writer = new StreamWriter(GameLogSink.m_stream);
			}
			catch (Exception ex)
			{
				Engine.Log.Error("Error creating GameLogSink. Reason: {0}", new object[]
				{
					ex.Message
				});
			}
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x000EBF6C File Offset: 0x000EA16C
		public static string GetRecentLog(int bytesCount)
		{
			if (GameLogSink.m_stream == null)
			{
				return string.Empty;
			}
			Stream stream = GameLogSink.m_stream;
			string result;
			lock (stream)
			{
				try
				{
					GameLogSink.m_stream.Position = MathUtils.Max(GameLogSink.m_stream.Position - (long)bytesCount, 0L);
					result = new StreamReader(GameLogSink.m_stream).ReadToEnd();
				}
				finally
				{
					GameLogSink.m_stream.Position = GameLogSink.m_stream.Length;
				}
			}
			return result;
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x000EC004 File Offset: 0x000EA204
		public static List<string> GetRecentLogLines(int bytesCount)
		{
			if (GameLogSink.m_stream == null)
			{
				return new List<string>();
			}
			Stream stream = GameLogSink.m_stream;
			List<string> result;
			lock (stream)
			{
				try
				{
					GameLogSink.m_stream.Position = MathUtils.Max(GameLogSink.m_stream.Position - (long)bytesCount, 0L);
					StreamReader streamReader = new StreamReader(GameLogSink.m_stream);
					List<string> list = new List<string>();
					for (;;)
					{
						string text = streamReader.ReadLine();
						if (text == null)
						{
							break;
						}
						list.Add(text);
					}
					result = list;
				}
				finally
				{
					GameLogSink.m_stream.Position = GameLogSink.m_stream.Length;
				}
			}
			return result;
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x000EC0B8 File Offset: 0x000EA2B8
		public void Log(LogType type, string message)
		{
			if (GameLogSink.m_stream != null)
			{
				Stream stream = GameLogSink.m_stream;
				lock (stream)
				{
					string value;
					switch (type)
					{
					case LogType.Debug:
						value = "DEBUG: ";
						break;
					case LogType.Verbose:
						value = "INFO: ";
						break;
					case LogType.Information:
						value = "INFO: ";
						break;
					case LogType.Warning:
						value = "WARNING: ";
						break;
					case LogType.Error:
						value = "ERROR: ";
						break;
					default:
						value = string.Empty;
						break;
					}
					GameLogSink.m_writer.Write(DateTime.Now.ToString("HH:mm:ss.fff"));
					GameLogSink.m_writer.Write(" ");
					GameLogSink.m_writer.Write(value);
					GameLogSink.m_writer.WriteLine(message);
					GameLogSink.m_writer.Flush();
				}
			}
		}

		// Token: 0x04001119 RID: 4377
		public static Stream m_stream;

		// Token: 0x0400111A RID: 4378
		public static StreamWriter m_writer;
	}
}
