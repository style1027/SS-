using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B22 RID: 2850
	internal static class NSApplication
	{
		// Token: 0x06005A88 RID: 23176 RVA: 0x000F609C File Offset: 0x000F429C
		internal static void Initialize()
		{
		}

		// Token: 0x06005A89 RID: 23177 RVA: 0x000F60A0 File Offset: 0x000F42A0
		static NSApplication()
		{
			NSApplication.Quit = delegate(object param0, CancelEventArgs param1)
			{
			};
			NSApplication.OnQuitHandler = new NSApplication.OnQuitDelegate(NSApplication.OnQuit);
			Cocoa.Initialize();
			NSApplication.AutoreleasePool = Cocoa.SendIntPtr(Cocoa.SendIntPtr(Class.NSAutoreleasePool, Selector.Alloc), Selector.Init);
			IntPtr intPtr = Class.Get("NSApplication");
			Class.RegisterMethod(intPtr, NSApplication.OnQuitHandler, "quit", "v@:");
			NSApplication.Handle = Cocoa.SendIntPtr(intPtr, Selector.Get("sharedApplication"));
			Cocoa.SendBool(NSApplication.Handle, Selector.Get("setActivationPolicy:"), 0);
			Cocoa.SendVoid(NSApplication.Handle, Selector.Get("activateIgnoringOtherApps:"), true);
			IntPtr intPtr2 = Cocoa.SendIntPtr(Class.Get("NSMenu"), Selector.Alloc);
			IntPtr intPtr3 = Cocoa.SendIntPtr(Class.Get("NSMenuItem"), Selector.Alloc);
			Cocoa.SendIntPtr(intPtr2, Selector.Get("addItem:"), intPtr3);
			Cocoa.SendIntPtr(NSApplication.Handle, Selector.Get("setMainMenu:"), intPtr2);
			IntPtr intPtr4 = Cocoa.SendIntPtr(Class.Get("NSMenu"), Selector.Alloc);
			IntPtr intPtr5 = Cocoa.SendIntPtr(Cocoa.SendIntPtr(Class.Get("NSMenuItem"), Selector.Alloc), Selector.Get("initWithTitle:action:keyEquivalent:"), Cocoa.ToNSString("Quit"), NSApplication.selQuit, Cocoa.ToNSString("q"));
			Cocoa.SendIntPtr(intPtr4, Selector.Get("addItem:"), intPtr5);
			Cocoa.SendIntPtr(intPtr3, Selector.Get("setSubmenu:"), intPtr4);
			Cocoa.SendVoid(NSApplication.Handle, Selector.Get("finishLaunching"));
			IntPtr intPtr6 = Cocoa.SendIntPtr(Class.NSDictionary, Selector.Alloc);
			IntPtr intPtr7 = Cocoa.SendIntPtr(Class.NSNumber, Selector.Get("numberWithBool:"), false);
			intPtr6 = Cocoa.SendIntPtr(intPtr6, Selector.Get("initWithObjectsAndKeys:"), intPtr7, Cocoa.ToNSString("ApplePressAndHoldEnabled"), IntPtr.Zero);
			Cocoa.SendVoid(Cocoa.SendIntPtr(Class.NSUserDefaults, Selector.Get("standardUserDefaults")), Selector.Get("registerDefaults:"), intPtr6);
			Cocoa.SendVoid(intPtr6, Selector.Release);
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06005A8A RID: 23178 RVA: 0x000F62DC File Offset: 0x000F44DC
		internal static bool IsUIThread
		{
			get
			{
				int managedThreadId = Thread.CurrentThread.ManagedThreadId;
				return managedThreadId == NSApplication.ThreadId;
			}
		}

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06005A8B RID: 23179 RVA: 0x000F6300 File Offset: 0x000F4500
		// (remove) Token: 0x06005A8C RID: 23180 RVA: 0x000F6334 File Offset: 0x000F4534
		internal static event EventHandler<CancelEventArgs> Quit;

		// Token: 0x06005A8D RID: 23181 RVA: 0x000F6368 File Offset: 0x000F4568
		private static void OnQuit(IntPtr self, IntPtr cmd)
		{
			CancelEventArgs cancelEventArgs = new CancelEventArgs();
			NSApplication.Quit(null, cancelEventArgs);
			if (!cancelEventArgs.Cancel)
			{
				Cocoa.SendVoid(NSApplication.Handle, Selector.Get("terminate:"), NSApplication.Handle);
			}
		}

		// Token: 0x0400B561 RID: 46433
		internal static IntPtr Handle;

		// Token: 0x0400B562 RID: 46434
		internal static IntPtr AutoreleasePool;

		// Token: 0x0400B563 RID: 46435
		private static readonly IntPtr selQuit = Selector.Get("quit");

		// Token: 0x0400B564 RID: 46436
		private static readonly int ThreadId = Thread.CurrentThread.ManagedThreadId;

		// Token: 0x0400B566 RID: 46438
		private static NSApplication.OnQuitDelegate OnQuitHandler;

		// Token: 0x02000B23 RID: 2851
		// (Invoke) Token: 0x06005A90 RID: 23184
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate void OnQuitDelegate(IntPtr self, IntPtr cmd);
	}
}
