using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Engine;

namespace Game
{
	// Token: 0x02000296 RID: 662
	public static class ConsoleManager
	{
		// Token: 0x060017D6 RID: 6102
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool AllocConsole();

		// Token: 0x060017D7 RID: 6103
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool AttachConsole(int dwProcessId);

		// Token: 0x060017D8 RID: 6104
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool FreeConsole();

		// Token: 0x060017D9 RID: 6105
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr GetConsoleWindow();

		// Token: 0x060017DA RID: 6106
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool SetConsoleTitle(string lpConsoleTitle);

		// Token: 0x060017DB RID: 6107
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

		// Token: 0x060017DC RID: 6108
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

		// Token: 0x060017DD RID: 6109
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr GetStdHandle(int nStdHandle);

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060017DE RID: 6110 RVA: 0x000DFC17 File Offset: 0x000DDE17
		public static bool HasConsole
		{
			get
			{
				return ConsoleManager.m_isConsoleAttached || ConsoleManager.m_isConsoleAllocated;
			}
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x000DFC28 File Offset: 0x000DDE28
		public static void Initialize()
		{
			try
			{
				if (!(ConsoleManager.GetConsoleWindow() != IntPtr.Zero))
				{
					if (ConsoleManager.AttachConsole(-1))
					{
						ConsoleManager.m_isConsoleAttached = true;
						ConsoleManager.InitializeConsoleStreams();
						Console.WriteLine();
						Console.WriteLine("=== Survivalcraft 2.4 控制台日志 ===");
						Console.WriteLine(string.Format("启动时间: {0:yyyy-MM-dd HH:mm:ss}", DateTime.Now));
						Console.WriteLine("已附加到父进程控制台");
						if (SettingsManager.DisplayLogInConsole)
						{
							ConsoleManager.EnableConsoleLogging();
							Console.WriteLine("控制台日志已启用");
						}
						Console.WriteLine("=====================================");
					}
				}
				else
				{
					ConsoleManager.m_isConsoleAttached = true;
					ConsoleManager.InitializeConsoleStreams();
					if (SettingsManager.DisplayLogInConsole)
					{
						ConsoleManager.EnableConsoleLogging();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x000DFCDC File Offset: 0x000DDEDC
		private static void InitializeConsoleStreams()
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
				Console.InputEncoding = Encoding.UTF8;
				Stream stdout = Console.OpenStandardOutput();
				ConsoleManager.m_consoleOut = new StreamWriter(stdout, Encoding.UTF8)
				{
					AutoFlush = true
				};
				Console.SetOut(ConsoleManager.m_consoleOut);
				Stream stderr = Console.OpenStandardError();
				ConsoleManager.m_consoleError = new StreamWriter(stderr, Encoding.UTF8)
				{
					AutoFlush = true
				};
				Console.SetError(ConsoleManager.m_consoleError);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x000DFD60 File Offset: 0x000DDF60
		public static void EnableConsoleLogging()
		{
			if (!ConsoleManager.HasConsole)
			{
				Log.Warning("没有可用的控制台，无法启用控制台日志");
				return;
			}
			if (ConsoleManager.m_consoleLogSink == null && !ConsoleManager.HasExistingConsoleLogSink())
			{
				ConsoleManager.m_consoleLogSink = new ConsoleLogSink();
				Log.AddLogSink(ConsoleManager.m_consoleLogSink);
				Log.Information("控制台日志输出已启用");
				return;
			}
			ConsoleManager.HasExistingConsoleLogSink();
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x000DFDB4 File Offset: 0x000DDFB4
		private static bool HasExistingConsoleLogSink()
		{
			try
			{
				Type logType = typeof(Log);
				FieldInfo sinksField = logType.GetField("m_logSinks", BindingFlags.Static | BindingFlags.NonPublic);
				if (sinksField != null)
				{
					IList sinks = sinksField.GetValue(null) as IList;
					if (sinks != null)
					{
						foreach (object sink in sinks)
						{
							if (sink is ConsoleLogSink)
							{
								return true;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
			return false;
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x000DFE58 File Offset: 0x000DE058
		public static void DisableConsoleLogging()
		{
			if (ConsoleManager.m_consoleLogSink != null)
			{
				Log.RemoveLogSink(ConsoleManager.m_consoleLogSink);
				ConsoleManager.m_consoleLogSink = null;
				Log.Information("控制台日志输出已禁用");
			}
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x000DFE7C File Offset: 0x000DE07C
		public static void UpdateConsoleLogging()
		{
			if (SettingsManager.DisplayLogInConsole)
			{
				if (!ConsoleManager.HasConsole && ConsoleManager.GetConsoleWindow() == IntPtr.Zero && ConsoleManager.AllocConsole())
				{
					ConsoleManager.m_isConsoleAllocated = true;
					ConsoleManager.InitializeConsoleStreams();
					ConsoleManager.SetConsoleTitle("Survivalcraft 2.4 - 控制台日志");
					Console.WriteLine("=== Survivalcraft 2.4 控制台日志 ===");
					Console.WriteLine(string.Format("启动时间: {0:yyyy-MM-dd HH:mm:ss}", DateTime.Now));
					Console.WriteLine("用户启用控制台日志，已创建控制台窗口");
					Console.WriteLine("=====================================");
				}
				ConsoleManager.EnableConsoleLogging();
				return;
			}
			ConsoleManager.DisableConsoleLogging();
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x000DFF08 File Offset: 0x000DE108
		private static void SetupConsole()
		{
			try
			{
				Encoding encoding = Encoding.UTF8;
				Console.OutputEncoding = encoding;
				Console.InputEncoding = encoding;
				if (ConsoleManager.m_isConsoleAttached)
				{
					try
					{
						ConsoleManager.m_consoleOut = new StreamWriter(Console.OpenStandardOutput(), encoding)
						{
							AutoFlush = true
						};
						Console.SetOut(ConsoleManager.m_consoleOut);
					}
					catch (Exception ex)
					{
						Log.Warning("设置标准输出流失败: " + ex.Message);
					}
					try
					{
						ConsoleManager.m_consoleError = new StreamWriter(Console.OpenStandardError(), encoding)
						{
							AutoFlush = true
						};
						Console.SetError(ConsoleManager.m_consoleError);
					}
					catch (Exception ex2)
					{
						Log.Warning("设置标准错误流失败: " + ex2.Message);
					}
				}
				if (ConsoleManager.m_isConsoleAllocated)
				{
					ConsoleManager.SetConsoleTitle("Survivalcraft 2.4 - 控制台日志");
					Console.WriteLine("=== Survivalcraft 2.4 控制台日志 ===");
					Console.WriteLine(string.Format("初始化时间: {0:yyyy-MM-dd HH:mm:ss}", DateTime.Now));
					Console.WriteLine("控制台已准备就绪，日志将在此显示。");
					Console.WriteLine("=====================================");
				}
			}
			catch (Exception ex3)
			{
				Log.Error("设置控制台属性时发生错误: " + ex3.Message);
			}
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x000E0030 File Offset: 0x000DE230
		public static void WriteToConsole(string message, bool isError = false)
		{
			if (!ConsoleManager.HasConsole)
			{
				return;
			}
			try
			{
				if (isError)
				{
					Console.Error.WriteLine(message);
				}
				else
				{
					Console.WriteLine(message);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x000E0074 File Offset: 0x000DE274
		public static void Cleanup()
		{
			try
			{
				ConsoleManager.DisableConsoleLogging();
				if (ConsoleManager.m_isConsoleAttached && !ConsoleManager.m_isConsoleAllocated)
				{
					Console.WriteLine();
					Console.WriteLine("=== Survivalcraft 2.4 程序结束 ===");
					Console.WriteLine(string.Format("结束时间: {0:yyyy-MM-dd HH:mm:ss}", DateTime.Now));
					Console.WriteLine("程序已正常退出");
					Console.WriteLine("=====================================");
					Console.Out.Flush();
					Console.Error.Flush();
				}
				try
				{
					StreamWriter consoleOut = ConsoleManager.m_consoleOut;
					if (consoleOut != null)
					{
						consoleOut.Flush();
					}
					StreamWriter consoleOut2 = ConsoleManager.m_consoleOut;
					if (consoleOut2 != null)
					{
						consoleOut2.Dispose();
					}
					StreamWriter consoleError = ConsoleManager.m_consoleError;
					if (consoleError != null)
					{
						consoleError.Flush();
					}
					StreamWriter consoleError2 = ConsoleManager.m_consoleError;
					if (consoleError2 != null)
					{
						consoleError2.Dispose();
					}
				}
				catch (Exception ex)
				{
				}
				if (ConsoleManager.m_isConsoleAllocated)
				{
					Console.WriteLine("程序即将退出，控制台将关闭...");
					Thread.Sleep(1500);
					ConsoleManager.FreeConsole();
					ConsoleManager.m_isConsoleAllocated = false;
				}
				ConsoleManager.m_isConsoleAttached = false;
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x000E0178 File Offset: 0x000DE378
		public static void ShowConsole()
		{
			if (ConsoleManager.m_isConsoleAllocated)
			{
				IntPtr consoleWindow = ConsoleManager.GetConsoleWindow();
				if (consoleWindow != IntPtr.Zero)
				{
					Log.Information("控制台窗口已可见");
				}
			}
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x000E01AC File Offset: 0x000DE3AC
		public static void OutputTestLogs()
		{
			if (!ConsoleManager.HasConsole)
			{
				return;
			}
			try
			{
				Console.WriteLine();
				Console.WriteLine("=== 控制台日志测试开始 ===");
				Console.WriteLine(string.Format("测试时间: {0:yyyy-MM-dd HH:mm:ss}", DateTime.Now));
				Console.WriteLine(string.Format("控制台状态: 附加={0}, 分配={1}", ConsoleManager.m_isConsoleAttached, ConsoleManager.m_isConsoleAllocated));
				Console.WriteLine("日志输出器状态: " + ((ConsoleManager.m_consoleLogSink != null) ? "已启用" : "未启用"));
				Console.WriteLine();
				Console.WriteLine("[直接输出] 这是直接写入控制台的消息");
				if (ConsoleManager.m_consoleLogSink != null)
				{
					Console.WriteLine("[Log系统] 以下是通过Log系统输出的消息:");
					Log.Information("这是一条信息日志");
					Log.Warning("这是一条警告日志");
					Log.Error("这是一条错误日志（仅用于测试）");
					Log.Verbose("这是一条详细日志");
				}
				else
				{
					Console.WriteLine("[Log系统] 控制台日志输出器未启用");
				}
				Console.WriteLine();
				Console.WriteLine("=== 控制台日志测试完成 ===");
				Console.WriteLine();
				Console.Out.Flush();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000FCE RID: 4046
		private const int ATTACH_PARENT_PROCESS = -1;

		// Token: 0x04000FCF RID: 4047
		private const int STD_OUTPUT_HANDLE = -11;

		// Token: 0x04000FD0 RID: 4048
		private const int STD_ERROR_HANDLE = -12;

		// Token: 0x04000FD1 RID: 4049
		private const int STD_INPUT_HANDLE = -10;

		// Token: 0x04000FD2 RID: 4050
		private static bool m_isConsoleAttached;

		// Token: 0x04000FD3 RID: 4051
		private static bool m_isConsoleAllocated;

		// Token: 0x04000FD4 RID: 4052
		private static ConsoleLogSink m_consoleLogSink;

		// Token: 0x04000FD5 RID: 4053
		private static StreamWriter m_consoleOut;

		// Token: 0x04000FD6 RID: 4054
		private static StreamWriter m_consoleError;
	}
}
