using System;
using System.Diagnostics;
using System.Threading;
using Engine.Audio;
using Engine.Graphics;
using Engine.Input;

namespace Engine
{
	// Token: 0x020000A6 RID: 166
	public static class Window
	{
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x00029D68 File Offset: 0x00027F68
		public static Point2 ScreenSize
		{
			get
			{
				return Window.Size;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x00029D80 File Offset: 0x00027F80
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x00029D93 File Offset: 0x00027F93
		public static WindowMode WindowMode
		{
			get
			{
				return WindowMode.Fullscreen;
			}
			set
			{
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00029D98 File Offset: 0x00027F98
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x00029DAF File Offset: 0x00027FAF
		public static Point2 Position
		{
			get
			{
				return Point2.Zero;
			}
			set
			{
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x00029DB2 File Offset: 0x00027FB2
		// (set) Token: 0x060007CC RID: 1996 RVA: 0x00029DB9 File Offset: 0x00027FB9
		public static Point2 Size { get; set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x00029DC1 File Offset: 0x00027FC1
		// (set) Token: 0x060007CE RID: 1998 RVA: 0x00029DC8 File Offset: 0x00027FC8
		public static string Title { get; set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x00029DD0 File Offset: 0x00027FD0
		// (set) Token: 0x060007D0 RID: 2000 RVA: 0x00029E04 File Offset: 0x00028004
		public static int PresentationInterval
		{
			get
			{
				bool flag = Window.m_swapInterval == null;
				int result;
				if (flag)
				{
					result = 0;
				}
				else
				{
					result = Window.m_swapInterval.Value;
				}
				return result;
			}
			set
			{
				value = MathUtils.Clamp(value, 0, 4);
				bool flag = value != Window.PresentationInterval;
				if (flag)
				{
					Window.m_swapInterval = new int?(value);
				}
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00029E38 File Offset: 0x00028038
		public static bool IsCreated
		{
			get
			{
				return Window.m_state > Window.State.Uncreated;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00029E42 File Offset: 0x00028042
		public static bool IsActive
		{
			get
			{
				return Window.m_state == Window.State.Active;
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060007D3 RID: 2003 RVA: 0x00029E4C File Offset: 0x0002804C
		// (remove) Token: 0x060007D4 RID: 2004 RVA: 0x00029E80 File Offset: 0x00028080
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action Created;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060007D5 RID: 2005 RVA: 0x00029EB4 File Offset: 0x000280B4
		// (remove) Token: 0x060007D6 RID: 2006 RVA: 0x00029EE8 File Offset: 0x000280E8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action Resized;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060007D7 RID: 2007 RVA: 0x00029F1C File Offset: 0x0002811C
		// (remove) Token: 0x060007D8 RID: 2008 RVA: 0x00029F50 File Offset: 0x00028150
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action Activated;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060007D9 RID: 2009 RVA: 0x00029F84 File Offset: 0x00028184
		// (remove) Token: 0x060007DA RID: 2010 RVA: 0x00029FB8 File Offset: 0x000281B8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action Deactivated;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060007DB RID: 2011 RVA: 0x00029FEC File Offset: 0x000281EC
		// (remove) Token: 0x060007DC RID: 2012 RVA: 0x0002A020 File Offset: 0x00028220
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action Closed;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060007DD RID: 2013 RVA: 0x0002A054 File Offset: 0x00028254
		// (remove) Token: 0x060007DE RID: 2014 RVA: 0x0002A088 File Offset: 0x00028288
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action Frame;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060007DF RID: 2015 RVA: 0x0002A0BC File Offset: 0x000282BC
		// (remove) Token: 0x060007E0 RID: 2016 RVA: 0x0002A0F0 File Offset: 0x000282F0
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<UnhandledExceptionInfo> UnhandledException;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060007E1 RID: 2017 RVA: 0x0002A124 File Offset: 0x00028324
		// (remove) Token: 0x060007E2 RID: 2018 RVA: 0x0002A158 File Offset: 0x00028358
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<Uri> HandleUri;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060007E3 RID: 2019 RVA: 0x0002A18C File Offset: 0x0002838C
		// (remove) Token: 0x060007E4 RID: 2020 RVA: 0x0002A1C0 File Offset: 0x000283C0
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action LowMemory;

		// Token: 0x060007E5 RID: 2021 RVA: 0x0002A1F3 File Offset: 0x000283F3
		static Window()
		{
			Window.m_dpiScale = 1f;
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x0002A218 File Offset: 0x00028418
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x0002A220 File Offset: 0x00028420
		public static double UpdateFrequency
		{
			get
			{
				return Window._updateFrequency;
			}
			set
			{
				bool flag = value < 1.0;
				if (flag)
				{
					Window._updateFrequency = 0.0;
				}
				else
				{
					bool flag2 = value <= 500.0;
					if (flag2)
					{
						Window._updateFrequency = value;
					}
					else
					{
						Window._updateFrequency = 500.0;
					}
				}
			}
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0002A280 File Offset: 0x00028480
		public static void Run(int width = 0, int height = 0, WindowMode windowMode = WindowMode.Fixed, string title = "")
		{
			bool flag = (width != 0 || height != 0) && (width <= 0 || height <= 0);
			if (flag)
			{
				throw new ArgumentOutOfRangeException("size");
			}
			Window.Size = new Point2(width, height);
			Window.Title = title;
			AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs args)
			{
				Exception ex = args.ExceptionObject as Exception;
				bool flag3 = ex == null;
				if (flag3)
				{
					ex = new Exception(string.Format("Unknown exception. Additional information: {0}", args.ExceptionObject));
				}
				UnhandledExceptionInfo unhandledExceptionInfo = new UnhandledExceptionInfo(ex);
				bool flag4 = Window.UnhandledException != null;
				if (flag4)
				{
					Window.UnhandledException(unhandledExceptionInfo);
				}
				bool flag5 = !unhandledExceptionInfo.IsHandled;
				if (flag5)
				{
					Log.Error("Application terminating due to unhandled exception {0}", new object[]
					{
						unhandledExceptionInfo.Exception
					});
					Environment.Exit(1);
				}
			};
			Window.m_dpiScale = (float)Window.Size.X / 400f;
			width = ((width == 0) ? (Window.ScreenSize.X * 3 / 4) : width);
			height = ((height == 0) ? (Window.ScreenSize.Y * 3 / 4) : height);
			Window.WindowMode = windowMode;
			Window._watchUpdate.Start();
			Window.LoadHandler(null, null);
			Console.WriteLine("Initialized");
			for (;;)
			{
				Window._watchUpdate.Restart();
				Window.RenderFrameHandler(null, null);
				bool closing = Window.m_closing;
				if (closing)
				{
					break;
				}
				double elapsed = Window._watchUpdate.Elapsed.TotalSeconds;
				double updatePeriod = (Window.UpdateFrequency == 0.0) ? 0.0 : (1.0 / Window.UpdateFrequency);
				bool flag2 = elapsed < updatePeriod;
				if (flag2)
				{
					Thread.Sleep(MathUtils.Min(5, (int)((updatePeriod - elapsed) * 1000.0)));
				}
			}
			Window.ClosedHandler(null, null);
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0002A3F5 File Offset: 0x000285F5
		public static void Close()
		{
			Window.m_closing = true;
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0002A400 File Offset: 0x00028600
		private static void LoadHandler(object sender, EventArgs args)
		{
			Window.InitializeAll();
			Window.SubscribeToEvents();
			Window.m_state = Window.State.Inactive;
			bool flag = Window.Created != null;
			if (flag)
			{
				Window.Created();
			}
			bool flag2 = Window.m_state == Window.State.Inactive;
			if (flag2)
			{
				Window.m_state = Window.State.Active;
				bool flag3 = Window.Activated != null;
				if (flag3)
				{
					Window.Activated();
				}
			}
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0002A466 File Offset: 0x00028666
		private static void FocusedChangedHandler(object sender, EventArgs args)
		{
			Keyboard.Clear();
			Mouse.Clear();
			Touch.Clear();
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0002A47C File Offset: 0x0002867C
		private static void ClosedHandler(object sender, EventArgs args)
		{
			bool flag = Window.m_state == Window.State.Active;
			if (flag)
			{
				Window.m_state = Window.State.Inactive;
				bool flag2 = Window.Deactivated != null;
				if (flag2)
				{
					Window.Deactivated();
				}
			}
			bool flag3 = Window.m_state == Window.State.Inactive;
			if (flag3)
			{
				Window.m_state = Window.State.Uncreated;
				bool flag4 = Window.Closed != null;
				if (flag4)
				{
					Window.Closed();
				}
			}
			Window.UnsubscribeFromEvents();
			Window.DisposeAll();
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0002A4F0 File Offset: 0x000286F0
		private static void ResizeHandler(object sender, EventArgs args)
		{
			Display.Resize();
			bool flag = Window.Resized != null;
			if (flag)
			{
				Window.Resized();
			}
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0002A520 File Offset: 0x00028720
		private static void RenderFrameHandler(object sender, EventArgs args)
		{
			Window.BeforeFrameAll();
			bool flag = Window.Frame != null;
			if (flag)
			{
				Window.Frame();
			}
			Window.AfterFrameAll();
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0002A553 File Offset: 0x00028753
		private static void VerifyWindowOpened()
		{
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0002A556 File Offset: 0x00028756
		private static void SubscribeToEvents()
		{
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0002A559 File Offset: 0x00028759
		private static void UnsubscribeFromEvents()
		{
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0002A55C File Offset: 0x0002875C
		private static void InitializeAll()
		{
			Dispatcher.Initialize();
			Display.Initialize();
			Keyboard.Initialize();
			Mouse.Initialize();
			Touch.Initialize();
			GamePad.Initialize();
			Mixer.Initialize();
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0002A589 File Offset: 0x00028789
		private static void DisposeAll()
		{
			Dispatcher.Dispose();
			Display.Dispose();
			Keyboard.Dispose();
			Mouse.Dispose();
			Touch.Dispose();
			GamePad.Dispose();
			Mixer.Dispose();
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0002A5B6 File Offset: 0x000287B6
		private static void BeforeFrameAll()
		{
			Time.BeforeFrame();
			Dispatcher.BeforeFrame();
			Display.BeforeFrame();
			Keyboard.BeforeFrame();
			Mouse.BeforeFrame();
			Touch.BeforeFrame();
			GamePad.BeforeFrame();
			Mixer.BeforeFrame();
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0002A5E9 File Offset: 0x000287E9
		private static void AfterFrameAll()
		{
			Time.AfterFrame();
			Dispatcher.AfterFrame();
			Display.AfterFrame();
			Keyboard.AfterFrame();
			Mouse.AfterFrame();
			Touch.AfterFrame();
			GamePad.AfterFrame();
			Mixer.AfterFrame();
		}

		// Token: 0x040003A3 RID: 931
		private static bool m_closing;

		// Token: 0x040003A4 RID: 932
		private static float m_dpiScale;

		// Token: 0x040003A5 RID: 933
		private static int? m_swapInterval;

		// Token: 0x040003A6 RID: 934
		private static Window.State m_state;

		// Token: 0x040003B2 RID: 946
		private static readonly Stopwatch _watchUpdate = new Stopwatch();

		// Token: 0x040003B3 RID: 947
		private const double MaxFrequency = 500.0;

		// Token: 0x040003B4 RID: 948
		private static double _updateEpsilon;

		// Token: 0x040003B5 RID: 949
		private static double _updateFrequency = 60.0;

		// Token: 0x0200017B RID: 379
		private enum State
		{
			// Token: 0x040006A5 RID: 1701
			Uncreated,
			// Token: 0x040006A6 RID: 1702
			Inactive,
			// Token: 0x040006A7 RID: 1703
			Active
		}
	}
}
