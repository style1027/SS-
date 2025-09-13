using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Engine;
using Engine.Graphics;
using Engine.Input;
using Game.NetWork;
using Game.Server;
using LiteNetLib;

namespace Game
{
	// Token: 0x0200032C RID: 812
	public static class Program
	{
		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001AFC RID: 6908 RVA: 0x000F97B0 File Offset: 0x000F79B0
		// (set) Token: 0x06001AFD RID: 6909 RVA: 0x000F97B7 File Offset: 0x000F79B7
		public static float LastFrameTime { get; set; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x000F97BF File Offset: 0x000F79BF
		// (set) Token: 0x06001AFF RID: 6911 RVA: 0x000F97C6 File Offset: 0x000F79C6
		public static float LastCpuFrameTime { get; set; }

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06001B00 RID: 6912 RVA: 0x000F97D0 File Offset: 0x000F79D0
		// (remove) Token: 0x06001B01 RID: 6913 RVA: 0x000F9804 File Offset: 0x000F7A04
		public static event Action<Program.HandleUriItem> HandleUri;

		// Token: 0x06001B02 RID: 6914 RVA: 0x000F9838 File Offset: 0x000F7A38
		[STAThread]
		public static void Main(string[] args = null)
		{
			if (args != null)
			{
				foreach (string c in args)
				{
					if (c.StartsWith("com.candy.survivalcraft"))
					{
						Program.HandleUriHandler(new Uri(c));
					}
				}
			}
			NetDebug.Logger = new Program.LiteNetLog();
			CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
			CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			Log.AddLogSink(new GameLogSink());
			Window.HandleUri += Program.HandleUriHandler;
			Window.Deactivated += Program.DeactivatedHandler;
			Window.Frame += Program.FrameHandler;
			Window.Closed += Program.Closed;
			Program.RamDataChangeException = (Action<string, string>)Delegate.Combine(Program.RamDataChangeException, new Action<string, string>(delegate(string name, string prop)
			{
				string modPath = Storage.GetSystemPath(ModsManager.ModsPath);
				if (Directory.Exists(modPath) && Directory.GetFiles(modPath).Length != 0)
				{
					return;
				}
				Log.Warning("no zuo no die");
				try
				{
					if (GameManager.Project != null)
					{
						ComponentPlayer player = GameManager.Project.FindSubsystem<SubsystemPlayers>().MainPlayer;
						if (player != null)
						{
							player.ComponentHealth.Injure(1f, null, true, "尝试作弊被审判死神带走");
						}
					}
				}
				catch
				{
				}
				Environment.Exit(0);
			}));
			Display.DeviceReset += ContentManager.Display_DeviceReset;
			Window.UnhandledException += delegate(UnhandledExceptionInfo e)
			{
				DialogsManager.Alert("未处理的异常" + e.Exception.Message, e.Exception.StackTrace, null);
				Log.Error(e.Exception.Message);
				e.IsHandled = true;
			};
			ScreensManager.OnEnterScreen += AutoEnterServer.EnterServer;
			Window.Run(600, 1400, WindowMode.Resizable, "[NOGUI]生存战争2.4联机x25.01.17");
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x000F9978 File Offset: 0x000F7B78
		public static void HandleUriHandler(Uri uri)
		{
			Program.m_urisToHandle.Add(new Program.HandleUriItem(uri));
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x000F998A File Offset: 0x000F7B8A
		public static void DeactivatedHandler()
		{
			GC.Collect();
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x000F9994 File Offset: 0x000F7B94
		public static void FrameHandler()
		{
			if (Time.FrameIndex < 0)
			{
				Display.Clear(new Vector4?(Vector4.Zero), new float?(1f), null);
				return;
			}
			if (Time.FrameIndex == 0)
			{
				Program.Initialize();
				return;
			}
			Program.Run();
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x000F99E0 File Offset: 0x000F7BE0
		public static void Closed()
		{
			try
			{
				Log.Information("应用正在关闭，执行清理工作...");
				RoomManager.CleanupFrpManager();
				ConsoleManager.Cleanup();
				Log.Information("应用清理工作完成");
			}
			catch (Exception ex)
			{
				Log.Error("应用关闭清理时发生错误: " + ex.Message);
			}
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x000F9A38 File Offset: 0x000F7C38
		public static void Initialize()
		{
			Log.Information(string.Format("Survivalcraft starting up at {0}, Version={1}, BuildConfiguration={2}, Platform={3}, Storage.AvailableFreeSpace={4}MB, ApproximateScreenDpi={5:0.0}, ApproxScreenInches={6:0.0}, ScreenResolution={7}, ProcessorsCount={8}, RAM={9}MB, 64bit={10}", new object[]
			{
				DateTime.Now,
				VersionsManager.Version,
				VersionsManager.BuildConfiguration,
				VersionsManager.Platform,
				Storage.FreeSpace / 1024L / 1024L,
				ScreenResolutionManager.ApproximateScreenDpi,
				ScreenResolutionManager.ApproximateScreenInches,
				Window.Size,
				Environment.ProcessorCount,
				Utilities.GetTotalAvailableMemory() / 1024 / 1024,
				Marshal.SizeOf<IntPtr>() == 8
			}));
			SettingsManager.Initialize();
			LogDisplayManager.Initialize();
			ConsoleManager.Initialize();
			Log.Information("游戏初始化完成");
			Log.Warning("这是一条测试警告");
			Log.Error("这是一条测试错误（仅用于测试显示）");
			ConsoleManager.OutputTestLogs();
			AnalyticsManager.Initialize();
			VersionsManager.Initialize();
			ExternalContentManager.Initialize();
			ContentManager.Initialize();
			ScreensManager.Initialize();
			ServerManager.Initialize();
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x000F9B54 File Offset: 0x000F7D54
		public static void Run()
		{
			double realTime = Time.RealTime;
			Program.LastFrameTime = (float)(realTime - Program.m_frameBeginTime);
			Program.LastCpuFrameTime = (float)(Program.m_cpuEndTime - Program.m_frameBeginTime);
			Program.m_frameBeginTime = realTime;
			if (Keyboard.IsKeyDown(Key.F11))
			{
				SettingsManager.WindowMode = ((SettingsManager.WindowMode == WindowMode.Fullscreen) ? WindowMode.Resizable : WindowMode.Fullscreen);
			}
			Window.PresentationInterval = ((!VrManager.IsVrStarted) ? SettingsManager.PresentationInterval : 0);
			try
			{
				if (ExceptionManager.Error == null)
				{
					if (Program.m_urisToHandle.Count > 0)
					{
						List<Program.HandleUriItem> list = new List<Program.HandleUriItem>();
						foreach (Program.HandleUriItem obj in Program.m_urisToHandle)
						{
							Action<Program.HandleUriItem> handleUri = Program.HandleUri;
							if (handleUri != null)
							{
								handleUri(obj);
							}
							if (obj.IsHandle)
							{
								list.Add(obj);
							}
						}
						foreach (Program.HandleUriItem obj2 in list)
						{
							Program.m_urisToHandle.Remove(obj2);
						}
					}
					PerformanceManager.Update();
					MotdManager.Update();
					MusicManager.Update();
					ScreensManager.Update();
					DialogsManager.Update();
					AsyncDispatcher.Update();
				}
				else
				{
					ExceptionManager.UpdateExceptionScreen();
				}
			}
			catch (Exception e)
			{
				ExceptionManager.ReportExceptionToUser(null, e);
				ScreensManager.SwitchScreen("MainMenu", Array.Empty<object>());
			}
			try
			{
				Display.RenderTarget = null;
				if (ExceptionManager.Error == null)
				{
					ScreensManager.Draw();
					PerformanceManager.Draw();
					LogDisplayManager.Draw();
					ScreenCaptureManager.Run();
				}
				else
				{
					ExceptionManager.DrawExceptionScreen();
				}
				Program.m_cpuEndTime = Time.RealTime;
			}
			catch (Exception e2)
			{
				ExceptionManager.ReportExceptionToUser(null, e2);
				ScreensManager.SwitchScreen("MainMenu", Array.Empty<object>());
			}
		}

		// Token: 0x040012D4 RID: 4820
		public static double m_frameBeginTime;

		// Token: 0x040012D5 RID: 4821
		public static double m_cpuEndTime;

		// Token: 0x040012D6 RID: 4822
		public static List<Program.HandleUriItem> m_urisToHandle = new List<Program.HandleUriItem>();

		// Token: 0x040012DA RID: 4826
		public static Action<string, string> RamDataChangeException;

		// Token: 0x040012DB RID: 4827
		public const string Scheme = "com.candy.survivalcraft";

		// Token: 0x020006BB RID: 1723
		public class HandleUriItem
		{
			// Token: 0x0600302D RID: 12333 RVA: 0x0016647A File Offset: 0x0016467A
			public HandleUriItem(Uri uri)
			{
				this.m_uri = uri;
				this.IsHandle = false;
			}

			// Token: 0x04002290 RID: 8848
			public Uri m_uri;

			// Token: 0x04002291 RID: 8849
			public bool IsHandle;
		}

		// Token: 0x020006BC RID: 1724
		private class LiteNetLog : INetLogger
		{
			// Token: 0x0600302E RID: 12334 RVA: 0x00166490 File Offset: 0x00164690
			public void WriteNet(NetLogLevel level, string str, params object[] args)
			{
				string s = level.ToString();
				if (SettingsManager.LiteNetLibLogLevel.Split(new char[]
				{
					','
				}, StringSplitOptions.None).Contains(s))
				{
					StringBuilder builder = new StringBuilder();
					builder.Append("[LiteNetLib]");
					builder.Append(s);
					builder.Append(str);
					foreach (object obj in args)
					{
						if (obj != null)
						{
							builder.Append(obj.ToString());
							builder.Append(' ');
						}
					}
					Log.Information(builder.ToString());
				}
			}
		}
	}
}
