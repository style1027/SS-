using System;
using System.Runtime.InteropServices;
using OpenTK.Platform.SDL2;
using OpenTK.Platform.X11;

namespace OpenTK
{
	// Token: 0x0200005A RID: 90
	public sealed class Configuration
	{
		// Token: 0x0600067E RID: 1662 RVA: 0x000176D4 File Offset: 0x000158D4
		private Configuration()
		{
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x000176DC File Offset: 0x000158DC
		public static bool RunningOnWindows
		{
			get
			{
				return Configuration.runningOnWindows;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x000176E4 File Offset: 0x000158E4
		public static bool RunningOnX11
		{
			get
			{
				return Configuration.runningOnX11;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x000176EC File Offset: 0x000158EC
		public static bool RunningOnUnix
		{
			get
			{
				return Configuration.runningOnUnix;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x000176F4 File Offset: 0x000158F4
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x000176FC File Offset: 0x000158FC
		public static bool RunningOnSdl2 { get; private set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x00017704 File Offset: 0x00015904
		public static bool RunningOnLinux
		{
			get
			{
				return Configuration.runningOnLinux;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0001770C File Offset: 0x0001590C
		public static bool RunningOnMacOS
		{
			get
			{
				return Configuration.runningOnMacOS;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00017714 File Offset: 0x00015914
		public static bool RunningOnMono
		{
			get
			{
				return Configuration.runningOnMono;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0001771C File Offset: 0x0001591C
		public static bool RunningOnAndroid
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00017720 File Offset: 0x00015920
		private static string DetectUnixKernel()
		{
			Configuration.utsname utsname = default(Configuration.utsname);
			Configuration.uname(out utsname);
			return utsname.sysname.ToString();
		}

		// Token: 0x06000689 RID: 1673
		[DllImport("libc")]
		private static extern void uname(out Configuration.utsname uname_struct);

		// Token: 0x0600068A RID: 1674 RVA: 0x00017748 File Offset: 0x00015948
		private static bool DetectMono()
		{
			Type type = Type.GetType("Mono.Runtime");
			return type != null;
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00017768 File Offset: 0x00015968
		private static bool DetectSdl2()
		{
			bool result = false;
			OpenTK.Platform.SDL2.Version version = default(OpenTK.Platform.SDL2.Version);
			try
			{
				if (SDL.Version.Number >= 2000)
				{
					if (SDL.WasInit(SystemFlags.Default))
					{
						result = true;
					}
					else
					{
						SystemFlags flags = SystemFlags.TIMER | SystemFlags.VIDEO;
						if (SDL.Init(flags) == 0)
						{
							result = true;
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return result;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x000177C4 File Offset: 0x000159C4
		private static void DetectUnix(out bool unix, out bool linux, out bool macos)
		{
			unix = (linux = (macos = false));
			string text = Configuration.DetectUnixKernel();
			string a;
			if ((a = text) == null || a == "")
			{
				throw new PlatformNotSupportedException("Unknown platform. Please file a bug report at http://www.opentk.com");
			}
			if (a == "Linux")
			{
				linux = (unix = true);
				return;
			}
			if (!(a == "Darwin"))
			{
				unix = true;
				return;
			}
			macos = (unix = true);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00017838 File Offset: 0x00015A38
		private static bool DetectWindows()
		{
			return Environment.OSVersion.Platform == PlatformID.Win32NT || Environment.OSVersion.Platform == PlatformID.Win32S || Environment.OSVersion.Platform == PlatformID.Win32Windows || Environment.OSVersion.Platform == PlatformID.WinCE;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00017870 File Offset: 0x00015A70
		private static bool DetectX11()
		{
			bool result;
			try
			{
				result = (API.DefaultDisplay != IntPtr.Zero);
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x000178A8 File Offset: 0x00015AA8
		internal static void Init(ToolkitOptions options)
		{
			lock (Configuration.InitLock)
			{
				if (!Configuration.initialized)
				{
					Configuration.runningOnMono = Configuration.DetectMono();
					Configuration.runningOnWindows = Configuration.DetectWindows();
					if (!Configuration.runningOnWindows)
					{
						Configuration.DetectUnix(out Configuration.runningOnUnix, out Configuration.runningOnLinux, out Configuration.runningOnMacOS);
					}
					if (options.Backend == PlatformBackend.Default)
					{
						Configuration.RunningOnSdl2 = Configuration.DetectSdl2();
					}
					if ((Configuration.runningOnLinux && !Configuration.RunningOnSdl2) || options.Backend == PlatformBackend.PreferX11)
					{
						Configuration.runningOnX11 = Configuration.DetectX11();
					}
					Configuration.initialized = true;
				}
			}
		}

		// Token: 0x040001B4 RID: 436
		private static bool runningOnWindows;

		// Token: 0x040001B5 RID: 437
		private static bool runningOnUnix;

		// Token: 0x040001B6 RID: 438
		private static bool runningOnX11;

		// Token: 0x040001B7 RID: 439
		private static bool runningOnMacOS;

		// Token: 0x040001B8 RID: 440
		private static bool runningOnLinux;

		// Token: 0x040001B9 RID: 441
		private static bool runningOnMono;

		// Token: 0x040001BA RID: 442
		private static volatile bool initialized;

		// Token: 0x040001BB RID: 443
		private static readonly object InitLock = new object();

		// Token: 0x0200005B RID: 91
		private struct utsname
		{
			// Token: 0x040001BD RID: 445
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string sysname;

			// Token: 0x040001BE RID: 446
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string nodename;

			// Token: 0x040001BF RID: 447
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string release;

			// Token: 0x040001C0 RID: 448
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string version;

			// Token: 0x040001C1 RID: 449
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string machine;

			// Token: 0x040001C2 RID: 450
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 1024)]
			public string extraJustInCase;
		}
	}
}
