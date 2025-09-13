using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;
using Engine.Media;

namespace Game
{
	// Token: 0x020002FA RID: 762
	public static class LogDisplayManager
	{
		// Token: 0x060019D3 RID: 6611 RVA: 0x000EFBA8 File Offset: 0x000EDDA8
		static LogDisplayManager()
		{
			LogDisplayManager.m_primitivesRenderer = new PrimitivesRenderer2D();
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x000EFC47 File Offset: 0x000EDE47
		public static void Initialize()
		{
			if (LogDisplayManager.m_logSink == null)
			{
				LogDisplayManager.m_logSink = new LogDisplayManager.ScreenLogSink();
				Log.AddLogSink(LogDisplayManager.m_logSink);
				LogDisplayManager.AddLogEntry("日志显示系统已初始化", LogDisplayManager.LogLevel.Information);
			}
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x000EFC6F File Offset: 0x000EDE6F
		public static void Cleanup()
		{
			if (LogDisplayManager.m_logSink != null)
			{
				Log.RemoveLogSink(LogDisplayManager.m_logSink);
				LogDisplayManager.m_logSink = null;
			}
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x000EFC88 File Offset: 0x000EDE88
		public static void AddLogEntry(string message, LogDisplayManager.LogLevel level = LogDisplayManager.LogLevel.Information)
		{
			if (string.IsNullOrEmpty(message))
			{
				return;
			}
			LogDisplayManager.LogEntry entry = new LogDisplayManager.LogEntry
			{
				Message = message,
				Timestamp = DateTime.Now,
				Level = level,
				Color = LogDisplayManager.LevelColors[level]
			};
			object lockObject = LogDisplayManager.m_lockObject;
			lock (lockObject)
			{
				LogDisplayManager.m_logEntries.Enqueue(entry);
				while (LogDisplayManager.m_logEntries.Count > LogDisplayManager.MaxLogEntries)
				{
					LogDisplayManager.m_logEntries.Dequeue();
				}
			}
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x000EFD2C File Offset: 0x000EDF2C
		private static void UpdateDisplayText()
		{
			if (Time.RealTime - LogDisplayManager.m_lastUpdateTime < (double)LogDisplayManager.UpdateInterval)
			{
				return;
			}
			LogDisplayManager.m_lastUpdateTime = Time.RealTime;
			object lockObject = LogDisplayManager.m_lockObject;
			lock (lockObject)
			{
				DateTime currentTime = DateTime.Now;
				List<LogDisplayManager.LogEntry> tempList = new List<LogDisplayManager.LogEntry>();
				foreach (LogDisplayManager.LogEntry entry in LogDisplayManager.m_logEntries)
				{
					if ((currentTime - entry.Timestamp).TotalSeconds <= (double)LogDisplayManager.LogEntryLifetime)
					{
						tempList.Add(entry);
					}
				}
				LogDisplayManager.m_logEntries.Clear();
				foreach (LogDisplayManager.LogEntry entry2 in tempList)
				{
					LogDisplayManager.m_logEntries.Enqueue(entry2);
				}
				LogDisplayManager.LogEntry[] displayEntries = LogDisplayManager.m_logEntries.Skip(Math.Max(0, LogDisplayManager.m_logEntries.Count - LogDisplayManager.MaxDisplayLines)).ToArray<LogDisplayManager.LogEntry>();
				if (displayEntries.Length != 0)
				{
					List<string> lines = new List<string>();
					foreach (LogDisplayManager.LogEntry entry3 in displayEntries)
					{
						DateTime timestamp = entry3.Timestamp;
						string timeStr = timestamp.ToString("HH:mm:ss");
						string levelStr = LogDisplayManager.GetLevelPrefix(entry3.Level);
						lines.Add(string.Concat(new string[]
						{
							"[",
							timeStr,
							"] ",
							levelStr,
							" ",
							entry3.Message
						}));
					}
					LogDisplayManager.m_displayText = string.Join("\n", lines);
				}
				else
				{
					LogDisplayManager.m_displayText = string.Empty;
				}
			}
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x000EFF3C File Offset: 0x000EE13C
		private static string GetLevelPrefix(LogDisplayManager.LogLevel level)
		{
			switch (level)
			{
			case LogDisplayManager.LogLevel.Verbose:
				return "[V]";
			case LogDisplayManager.LogLevel.Information:
				return "[I]";
			case LogDisplayManager.LogLevel.Warning:
				return "[W]";
			case LogDisplayManager.LogLevel.Error:
				return "[E]";
			default:
				return "[?]";
			}
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x000EFF74 File Offset: 0x000EE174
		public static void Draw()
		{
			if (!SettingsManager.DisplayLogOnScreen)
			{
				return;
			}
			LogDisplayManager.UpdateDisplayText();
			if (string.IsNullOrEmpty(LogDisplayManager.m_displayText))
			{
				return;
			}
			Vector2 scale = new Vector2(MathUtils.Round(MathUtils.Clamp(ScreensManager.RootWidget.GlobalScale, 1f, 4f)));
			Viewport viewport = Display.Viewport;
			float rightMargin = 10f * scale.X;
			float topMargin = 10f * scale.Y;
			Vector2 position = new Vector2((float)viewport.Width - rightMargin, topMargin);
			FontBatch2D fontBatch = LogDisplayManager.m_primitivesRenderer.FontBatch(BitmapFont.DebugFont, 0, null, null, null, SamplerState.PointClamp);
			fontBatch.QueueText(LogDisplayManager.m_displayText, position, 0f, Color.White * 0.9f, TextAnchor.Right, scale, Vector2.Zero, 0f);
			LogDisplayManager.m_primitivesRenderer.Flush(true, int.MaxValue);
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x000F004C File Offset: 0x000EE24C
		public static void Clear()
		{
			object lockObject = LogDisplayManager.m_lockObject;
			lock (lockObject)
			{
				LogDisplayManager.m_logEntries.Clear();
				LogDisplayManager.m_displayText = string.Empty;
			}
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x000F009C File Offset: 0x000EE29C
		public static int GetLogCount()
		{
			object lockObject = LogDisplayManager.m_lockObject;
			int count;
			lock (lockObject)
			{
				count = LogDisplayManager.m_logEntries.Count;
			}
			return count;
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x000F00E4 File Offset: 0x000EE2E4
		public static void AddTestLogs()
		{
			LogDisplayManager.AddLogEntry("这是一条测试信息日志", LogDisplayManager.LogLevel.Information);
			LogDisplayManager.AddLogEntry("这是一条测试警告日志", LogDisplayManager.LogLevel.Warning);
			LogDisplayManager.AddLogEntry("这是一条测试错误日志", LogDisplayManager.LogLevel.Error);
			LogDisplayManager.AddLogEntry("这是一条测试详细日志", LogDisplayManager.LogLevel.Verbose);
		}

		// Token: 0x04001171 RID: 4465
		private static readonly Queue<LogDisplayManager.LogEntry> m_logEntries = new Queue<LogDisplayManager.LogEntry>();

		// Token: 0x04001172 RID: 4466
		private static readonly object m_lockObject = new object();

		// Token: 0x04001173 RID: 4467
		private static PrimitivesRenderer2D m_primitivesRenderer;

		// Token: 0x04001174 RID: 4468
		private static string m_displayText = string.Empty;

		// Token: 0x04001175 RID: 4469
		private static double m_lastUpdateTime = 0.0;

		// Token: 0x04001176 RID: 4470
		private static readonly int MaxLogEntries = 50;

		// Token: 0x04001177 RID: 4471
		private static readonly int MaxDisplayLines = 15;

		// Token: 0x04001178 RID: 4472
		private static readonly float UpdateInterval = 0.1f;

		// Token: 0x04001179 RID: 4473
		private static readonly float LogEntryLifetime = 30f;

		// Token: 0x0400117A RID: 4474
		private static readonly Dictionary<LogDisplayManager.LogLevel, Color> LevelColors = new Dictionary<LogDisplayManager.LogLevel, Color>
		{
			{
				LogDisplayManager.LogLevel.Verbose,
				Color.Gray
			},
			{
				LogDisplayManager.LogLevel.Information,
				Color.White
			},
			{
				LogDisplayManager.LogLevel.Warning,
				Color.Yellow
			},
			{
				LogDisplayManager.LogLevel.Error,
				Color.Red
			}
		};

		// Token: 0x0400117B RID: 4475
		private static LogDisplayManager.ScreenLogSink m_logSink;

		// Token: 0x02000691 RID: 1681
		public struct LogEntry
		{
			// Token: 0x04002210 RID: 8720
			public string Message;

			// Token: 0x04002211 RID: 8721
			public DateTime Timestamp;

			// Token: 0x04002212 RID: 8722
			public LogDisplayManager.LogLevel Level;

			// Token: 0x04002213 RID: 8723
			public Color Color;
		}

		// Token: 0x02000692 RID: 1682
		public enum LogLevel
		{
			// Token: 0x04002215 RID: 8725
			Verbose,
			// Token: 0x04002216 RID: 8726
			Information,
			// Token: 0x04002217 RID: 8727
			Warning,
			// Token: 0x04002218 RID: 8728
			Error
		}

		// Token: 0x02000693 RID: 1683
		private class ScreenLogSink : ILogSink
		{
			// Token: 0x170007EA RID: 2026
			// (get) Token: 0x06002FBD RID: 12221 RVA: 0x001651CB File Offset: 0x001633CB
			// (set) Token: 0x06002FBE RID: 12222 RVA: 0x001651D3 File Offset: 0x001633D3
			public LogType MinimumLogType { get; set; } = LogType.Verbose;

			// Token: 0x06002FBF RID: 12223 RVA: 0x001651DC File Offset: 0x001633DC
			public void Log(LogType logType, string message)
			{
				if (logType >= this.MinimumLogType)
				{
					LogDisplayManager.LogLevel level = this.ConvertLogType(logType);
					LogDisplayManager.AddLogEntry(message, level);
				}
			}

			// Token: 0x06002FC0 RID: 12224 RVA: 0x00165201 File Offset: 0x00163401
			private LogDisplayManager.LogLevel ConvertLogType(LogType logType)
			{
				switch (logType)
				{
				case LogType.Debug:
				case LogType.Verbose:
					return LogDisplayManager.LogLevel.Verbose;
				case LogType.Information:
					return LogDisplayManager.LogLevel.Information;
				case LogType.Warning:
					return LogDisplayManager.LogLevel.Warning;
				case LogType.Error:
					return LogDisplayManager.LogLevel.Error;
				default:
					return LogDisplayManager.LogLevel.Information;
				}
			}
		}
	}
}
