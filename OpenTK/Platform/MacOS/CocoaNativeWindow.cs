using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using OpenTK.Graphics;
using OpenTK.Input;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B0F RID: 2831
	internal class CocoaNativeWindow : NativeWindowBase
	{
		// Token: 0x060059CA RID: 22986 RVA: 0x000F3EC4 File Offset: 0x000F20C4
		static CocoaNativeWindow()
		{
			Cocoa.Initialize();
			NSApplication.Initialize();
			CocoaNativeWindow.NSDefaultRunLoopMode = Cocoa.GetStringConstant(Cocoa.FoundationLibrary, "NSDefaultRunLoopMode");
			CocoaNativeWindow.NSCursor = Class.Get("NSCursor");
			CocoaNativeWindow.NSImage = Class.Get("NSImage");
			CocoaNativeWindow.NSBitmapImageRep = Class.Get("NSBitmapImageRep");
		}

		// Token: 0x060059CB RID: 22987 RVA: 0x000F4274 File Offset: 0x000F2474
		public CocoaNativeWindow(int x, int y, int width, int height, string title, GraphicsMode mode, GameWindowFlags options, DisplayDevice device)
		{
			this.WindowKeyDownHandler = new CocoaNativeWindow.WindowKeyDownDelegate(this.WindowKeyDown);
			this.WindowDidResizeHandler = new CocoaNativeWindow.WindowDidResizeDelegate(this.WindowDidResize);
			this.WindowDidMoveHandler = new CocoaNativeWindow.WindowDidMoveDelegate(this.WindowDidMove);
			this.WindowDidBecomeKeyHandler = new CocoaNativeWindow.WindowDidBecomeKeyDelegate(this.WindowDidBecomeKey);
			this.WindowDidResignKeyHandler = new CocoaNativeWindow.WindowDidResignKeyDelegate(this.WindowDidResignKey);
			this.WindowWillMiniaturizeHandler = new CocoaNativeWindow.WindowWillMiniaturizeDelegate(this.WindowWillMiniaturize);
			this.WindowDidMiniaturizeHandler = new CocoaNativeWindow.WindowDidMiniaturizeDelegate(this.WindowDidMiniaturize);
			this.WindowDidDeminiaturizeHandler = new CocoaNativeWindow.WindowDidDeminiaturizeDelegate(this.WindowDidDeminiaturize);
			this.WindowShouldZoomToFrameHandler = new CocoaNativeWindow.WindowShouldZoomToFrameDelegate(this.WindowShouldZoomToFrame);
			this.WindowShouldCloseHandler = new CocoaNativeWindow.WindowShouldCloseDelegate(this.WindowShouldClose);
			this.AcceptsFirstResponderHandler = new CocoaNativeWindow.AcceptsFirstResponderDelegate(this.AcceptsFirstResponder);
			this.CanBecomeKeyWindowHandler = new CocoaNativeWindow.CanBecomeKeyWindowDelegate(this.CanBecomeKeyWindow);
			this.CanBecomeMainWindowHandler = new CocoaNativeWindow.CanBecomeMainWindowDelegate(this.CanBecomeMainWindow);
			this.ResetCursorRectsHandler = new CocoaNativeWindow.ResetCursorRectsDelegate(this.ResetCursorRects);
			int num = Interlocked.Increment(ref CocoaNativeWindow.UniqueId);
			this.windowClass = Class.AllocateClass("OpenTK_GameWindow" + num, "NSWindow");
			Class.RegisterMethod(this.windowClass, this.WindowKeyDownHandler, "keyDown:", "v@:@");
			Class.RegisterMethod(this.windowClass, this.WindowDidResizeHandler, "windowDidResize:", "v@:@");
			Class.RegisterMethod(this.windowClass, this.WindowDidMoveHandler, "windowDidMove:", "v@:@");
			Class.RegisterMethod(this.windowClass, this.WindowDidBecomeKeyHandler, "windowDidBecomeKey:", "v@:@");
			Class.RegisterMethod(this.windowClass, this.WindowDidResignKeyHandler, "windowDidResignKey:", "v@:@");
			Class.RegisterMethod(this.windowClass, this.WindowWillMiniaturizeHandler, "windowWillMiniaturize:", "v@:@");
			Class.RegisterMethod(this.windowClass, this.WindowDidMiniaturizeHandler, "windowDidMiniaturize:", "v@:@");
			Class.RegisterMethod(this.windowClass, this.WindowDidDeminiaturizeHandler, "windowDidDeminiaturize:", "v@:@");
			Class.RegisterMethod(this.windowClass, this.WindowShouldZoomToFrameHandler, "windowShouldZoom:toFrame:", "b@:@{NSRect={NSPoint=ff}{NSSize=ff}}");
			Class.RegisterMethod(this.windowClass, this.WindowShouldCloseHandler, "windowShouldClose:", "b@:@");
			Class.RegisterMethod(this.windowClass, this.AcceptsFirstResponderHandler, "acceptsFirstResponder", "b@:");
			Class.RegisterMethod(this.windowClass, this.CanBecomeKeyWindowHandler, "canBecomeKeyWindow", "b@:");
			Class.RegisterMethod(this.windowClass, this.CanBecomeMainWindowHandler, "canBecomeMainWindow", "b@:");
			Class.RegisterClass(this.windowClass);
			IntPtr intPtr = Class.AllocateClass("OpenTK_NSView" + num, "NSView");
			Class.RegisterMethod(intPtr, this.ResetCursorRectsHandler, "resetCursorRects", "v@:");
			Class.RegisterClass(intPtr);
			NSRect nsrect = Cocoa.SendRect(Cocoa.SendIntPtr(Cocoa.SendIntPtr(Class.Get("NSScreen"), Selector.Get("screens")), Selector.Get("objectAtIndex:"), 0UL), Selector.Get("frame"));
			RectangleF s = new RectangleF((float)x, nsrect.Height - (float)height - (float)y, (float)width, (float)height);
			NSWindowStyle styleMask = CocoaNativeWindow.GetStyleMask(this.windowBorder);
			NSBackingStore @int = NSBackingStore.Buffered;
			IntPtr intPtr2 = Cocoa.SendIntPtr(this.windowClass, Selector.Alloc);
			if (intPtr2 == IntPtr.Zero)
			{
				throw new PlatformException();
			}
			bool @bool = false;
			IntPtr intPtr3 = Cocoa.SendIntPtr(intPtr2, Selector.Get("initWithContentRect:styleMask:backing:defer:"), s, (int)styleMask, (int)@int, @bool);
			if (intPtr3 == IntPtr.Zero)
			{
				throw new PlatformException();
			}
			IntPtr intPtr4 = Cocoa.SendIntPtr(intPtr3, Selector.Get("contentView"));
			if (intPtr4 == IntPtr.Zero)
			{
				throw new PlatformException();
			}
			intPtr4 = Cocoa.SendIntPtr(Cocoa.SendIntPtr(intPtr, Selector.Alloc), Selector.Get("initWithFrame:"), Cocoa.SendRect(intPtr4, CocoaNativeWindow.selBounds));
			if (intPtr4 != IntPtr.Zero)
			{
				Cocoa.SendVoid(intPtr3, Selector.Get("setContentView:"), intPtr4);
				this.windowInfo = new CocoaWindowInfo(intPtr3);
				Cocoa.SendIntPtr(intPtr3, Selector.Get("setDelegate:"), intPtr3);
				Cocoa.SendVoid(intPtr3, Selector.Get("makeKeyWindow"));
				this.SetTitle(title, false);
				this.ResetTrackingArea();
				this.exists = true;
				NSApplication.Quit += this.ApplicationQuit;
				return;
			}
			throw new PlatformException();
		}

		// Token: 0x060059CC RID: 22988 RVA: 0x000F46FC File Offset: 0x000F28FC
		private void WindowKeyDown(IntPtr self, IntPtr cmd, IntPtr notification)
		{
		}

		// Token: 0x060059CD RID: 22989 RVA: 0x000F4700 File Offset: 0x000F2900
		private void WindowDidResize(IntPtr self, IntPtr cmd, IntPtr notification)
		{
			try
			{
				this.OnResize(true);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060059CE RID: 22990 RVA: 0x000F472C File Offset: 0x000F292C
		private void OnResize(bool resetTracking)
		{
			if (resetTracking)
			{
				this.ResetTrackingArea();
			}
			IGraphicsContext currentContext = GraphicsContext.CurrentContext;
			if (currentContext != null)
			{
				currentContext.Update(this.windowInfo);
			}
			if (this.suppressResize == 0)
			{
				base.OnResize(EventArgs.Empty);
			}
		}

		// Token: 0x060059CF RID: 22991 RVA: 0x000F476C File Offset: 0x000F296C
		private void ApplicationQuit(object sender, CancelEventArgs e)
		{
			try
			{
				bool flag = this.WindowShouldClose(this.windowInfo.Handle, IntPtr.Zero, IntPtr.Zero);
				e.Cancel |= !flag;
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060059D0 RID: 22992 RVA: 0x000F47BC File Offset: 0x000F29BC
		private void WindowDidMove(IntPtr self, IntPtr cmd, IntPtr notification)
		{
			try
			{
				base.OnMove(EventArgs.Empty);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060059D1 RID: 22993 RVA: 0x000F47EC File Offset: 0x000F29EC
		private void WindowDidBecomeKey(IntPtr self, IntPtr cmd, IntPtr notification)
		{
			try
			{
				base.OnFocusedChanged(EventArgs.Empty);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060059D2 RID: 22994 RVA: 0x000F481C File Offset: 0x000F2A1C
		private void WindowDidResignKey(IntPtr self, IntPtr cmd, IntPtr notification)
		{
			try
			{
				base.OnFocusedChanged(EventArgs.Empty);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060059D3 RID: 22995 RVA: 0x000F484C File Offset: 0x000F2A4C
		private void WindowWillMiniaturize(IntPtr self, IntPtr cmd, IntPtr notification)
		{
			try
			{
				this.RestoreWindowState();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060059D4 RID: 22996 RVA: 0x000F4874 File Offset: 0x000F2A74
		private void WindowDidMiniaturize(IntPtr self, IntPtr cmd, IntPtr notification)
		{
			try
			{
				this.windowState = WindowState.Minimized;
				base.OnWindowStateChanged(EventArgs.Empty);
				this.OnResize(false);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060059D5 RID: 22997 RVA: 0x000F48B0 File Offset: 0x000F2AB0
		private void WindowDidDeminiaturize(IntPtr self, IntPtr cmd, IntPtr notification)
		{
			try
			{
				this.windowState = WindowState.Normal;
				base.OnWindowStateChanged(EventArgs.Empty);
				this.OnResize(true);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060059D6 RID: 22998 RVA: 0x000F48EC File Offset: 0x000F2AEC
		private bool WindowShouldZoomToFrame(IntPtr self, IntPtr cmd, IntPtr nsWindow, RectangleF toFrame)
		{
			try
			{
				if (this.windowState == WindowState.Maximized)
				{
					this.WindowState = WindowState.Normal;
				}
				else
				{
					this.previousBounds = this.InternalBounds;
					this.previousWindowBorder = new WindowBorder?(this.WindowBorder);
					this.InternalBounds = toFrame;
					this.windowState = WindowState.Maximized;
					base.OnWindowStateChanged(EventArgs.Empty);
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x060059D7 RID: 22999 RVA: 0x000F4958 File Offset: 0x000F2B58
		private bool WindowShouldClose(IntPtr self, IntPtr cmd, IntPtr sender)
		{
			try
			{
				CancelEventArgs cancelEventArgs = new CancelEventArgs();
				base.OnClosing(cancelEventArgs);
				if (!cancelEventArgs.Cancel)
				{
					base.OnClosed(EventArgs.Empty);
					return true;
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x060059D8 RID: 23000 RVA: 0x000F49A4 File Offset: 0x000F2BA4
		private bool AcceptsFirstResponder(IntPtr self, IntPtr cmd)
		{
			return true;
		}

		// Token: 0x060059D9 RID: 23001 RVA: 0x000F49A8 File Offset: 0x000F2BA8
		private bool CanBecomeKeyWindow(IntPtr self, IntPtr cmd)
		{
			return true;
		}

		// Token: 0x060059DA RID: 23002 RVA: 0x000F49AC File Offset: 0x000F2BAC
		private bool CanBecomeMainWindow(IntPtr self, IntPtr cmd)
		{
			return true;
		}

		// Token: 0x060059DB RID: 23003 RVA: 0x000F49B0 File Offset: 0x000F2BB0
		private void ResetTrackingArea()
		{
			try
			{
				IntPtr viewHandle = this.windowInfo.ViewHandle;
				if (this.trackingArea != IntPtr.Zero)
				{
					Cocoa.SendVoid(viewHandle, CocoaNativeWindow.selRemoveTrackingArea, this.trackingArea);
					Cocoa.SendVoid(this.trackingArea, Selector.Release);
				}
				NSRect rectangle = Cocoa.SendRect(viewHandle, CocoaNativeWindow.selBounds);
				int @int = 39;
				this.trackingArea = Cocoa.SendIntPtr(Cocoa.SendIntPtr(Class.Get("NSTrackingArea"), Selector.Alloc), CocoaNativeWindow.selInitWithRect, rectangle, @int, viewHandle, IntPtr.Zero);
				Cocoa.SendVoid(viewHandle, CocoaNativeWindow.selAddTrackingArea, this.trackingArea);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060059DC RID: 23004 RVA: 0x000F4A60 File Offset: 0x000F2C60
		public override void Close()
		{
			this.shouldClose = true;
		}

		// Token: 0x060059DD RID: 23005 RVA: 0x000F4A6C File Offset: 0x000F2C6C
		private KeyModifiers GetModifiers(NSEventModifierMask mask)
		{
			KeyModifiers keyModifiers = (KeyModifiers)0;
			if ((mask & NSEventModifierMask.ControlKeyMask) != (NSEventModifierMask)0U)
			{
				keyModifiers |= KeyModifiers.Control;
			}
			if ((mask & NSEventModifierMask.ShiftKeyMask) != (NSEventModifierMask)0U)
			{
				keyModifiers |= KeyModifiers.Shift;
			}
			if ((mask & NSEventModifierMask.AlternateKeyMask) != (NSEventModifierMask)0U)
			{
				keyModifiers |= KeyModifiers.Alt;
			}
			return keyModifiers;
		}

		// Token: 0x060059DE RID: 23006 RVA: 0x000F4AA8 File Offset: 0x000F2CA8
		private MouseButton GetMouseButton(int cocoaButtonIndex)
		{
			if (cocoaButtonIndex == 0)
			{
				return MouseButton.Left;
			}
			if (cocoaButtonIndex == 1)
			{
				return MouseButton.Right;
			}
			if (cocoaButtonIndex == 2)
			{
				return MouseButton.Middle;
			}
			if (cocoaButtonIndex >= 12)
			{
				return MouseButton.LastButton;
			}
			return (MouseButton)cocoaButtonIndex;
		}

		// Token: 0x060059DF RID: 23007 RVA: 0x000F4AC4 File Offset: 0x000F2CC4
		public override void ProcessEvents()
		{
			base.ProcessEvents();
			for (;;)
			{
				IntPtr intPtr = Cocoa.SendIntPtr(NSApplication.Handle, CocoaNativeWindow.selNextEventMatchingMask, uint.MaxValue, IntPtr.Zero, CocoaNativeWindow.NSDefaultRunLoopMode, true);
				if (intPtr == IntPtr.Zero)
				{
					break;
				}
				switch (Cocoa.SendInt(intPtr, CocoaNativeWindow.selType))
				{
				case 1:
				case 3:
				case 25:
				{
					int cocoaButtonIndex = Cocoa.SendInt(intPtr, CocoaNativeWindow.selButtonNumber);
					base.OnMouseDown(this.GetMouseButton(cocoaButtonIndex));
					break;
				}
				case 2:
				case 4:
				case 26:
				{
					int cocoaButtonIndex2 = Cocoa.SendInt(intPtr, CocoaNativeWindow.selButtonNumber);
					base.OnMouseUp(this.GetMouseButton(cocoaButtonIndex2));
					break;
				}
				case 5:
				case 6:
				case 7:
				case 27:
				{
					Point point = new Point(this.MouseState.X, this.MouseState.Y);
					if (this.CursorVisible)
					{
						NSPoint nspoint = Cocoa.SendPoint(intPtr, CocoaNativeWindow.selLocationInWindowOwner);
						NSRect nsrect = Cocoa.SendRect(this.windowInfo.Handle, CocoaNativeWindow.selConvertRectToBacking, new RectangleF(nspoint.X, nspoint.Y, 0f, 0f));
						point = new Point(MathHelper.Clamp((int)Math.Round(nsrect.X), 0, base.Width), MathHelper.Clamp((int)Math.Round((double)((float)base.Height - nsrect.Y)), 0, base.Height));
					}
					else
					{
						float num = Cocoa.SendFloat(intPtr, CocoaNativeWindow.selDeltaX);
						float num2 = Cocoa.SendFloat(intPtr, CocoaNativeWindow.selDeltaY);
						point = new Point(MathHelper.Clamp((int)Math.Round((double)((float)point.X + num)), 0, base.Width), MathHelper.Clamp((int)Math.Round((double)((float)point.Y + num2)), 0, base.Height));
					}
					if (this.MouseState.X != point.X || this.MouseState.Y != point.Y)
					{
						base.OnMouseMove(point.X, point.Y);
					}
					break;
				}
				case 8:
				{
					IntPtr receiver = Cocoa.SendIntPtr(intPtr, CocoaNativeWindow.selTrackingArea);
					IntPtr value = Cocoa.SendIntPtr(receiver, CocoaNativeWindow.selOwner);
					if (value == this.windowInfo.ViewHandle)
					{
						MouseCursor mouseCursor = this.selectedCursor;
						MouseCursor @default = MouseCursor.Default;
						base.OnMouseEnter(EventArgs.Empty);
					}
					break;
				}
				case 9:
				{
					IntPtr receiver2 = Cocoa.SendIntPtr(intPtr, CocoaNativeWindow.selTrackingArea);
					IntPtr value2 = Cocoa.SendIntPtr(receiver2, CocoaNativeWindow.selOwner);
					if (value2 == this.windowInfo.ViewHandle)
					{
						MouseCursor mouseCursor2 = this.selectedCursor;
						MouseCursor default2 = MouseCursor.Default;
						base.OnMouseLeave(EventArgs.Empty);
					}
					break;
				}
				case 10:
				{
					MacOSKeyCode code = (MacOSKeyCode)Cocoa.SendUshort(intPtr, CocoaNativeWindow.selKeyCode);
					bool repeat = Cocoa.SendBool(intPtr, CocoaNativeWindow.selIsARepeat);
					Key key = MacOSKeyMap.GetKey(code);
					base.OnKeyDown(key, repeat);
					string text = Cocoa.FromNSString(Cocoa.SendIntPtr(intPtr, CocoaNativeWindow.selCharactersIgnoringModifiers));
					foreach (char c in text)
					{
						int num3 = (int)c;
						if (!char.IsControl(c) && (num3 < 63232 || num3 > 63235))
						{
							base.OnKeyPress(c);
						}
					}
					break;
				}
				case 11:
				{
					MacOSKeyCode code2 = (MacOSKeyCode)Cocoa.SendUshort(intPtr, CocoaNativeWindow.selKeyCode);
					Key key2 = MacOSKeyMap.GetKey(code2);
					base.OnKeyUp(key2);
					break;
				}
				case 12:
				{
					NSEventModifierMask mask = (NSEventModifierMask)Cocoa.SendUint(intPtr, CocoaNativeWindow.selModifierFlags);
					base.UpdateModifierFlags(this.GetModifiers(mask));
					break;
				}
				case 22:
				{
					float num4;
					float num5;
					if (Cocoa.SendBool(intPtr, CocoaNativeWindow.selHasPreciseScrollingDeltas))
					{
						num4 = Cocoa.SendFloat(intPtr, CocoaNativeWindow.selScrollingDeltaX) * 0.1f;
						num5 = Cocoa.SendFloat(intPtr, CocoaNativeWindow.selScrollingDeltaY) * 0.1f;
					}
					else
					{
						num4 = Cocoa.SendFloat(intPtr, CocoaNativeWindow.selDeltaX);
						num5 = Cocoa.SendFloat(intPtr, CocoaNativeWindow.selDeltaY);
					}
					if (num4 != 0f || num5 != 0f)
					{
						base.OnMouseWheel(-num4, num5);
					}
					break;
				}
				}
				Cocoa.SendVoid(NSApplication.Handle, CocoaNativeWindow.selSendEvent, intPtr);
			}
			if (this.shouldClose)
			{
				this.shouldClose = false;
				this.CloseWindow(false);
			}
		}

		// Token: 0x060059E0 RID: 23008 RVA: 0x000F4F38 File Offset: 0x000F3138
		public override Point PointToClient(Point point)
		{
			NSRect nsrect = Cocoa.SendRect(this.windowInfo.ViewHandle, CocoaNativeWindow.selConvertRectToBacking, Cocoa.SendRect(this.windowInfo.Handle, CocoaNativeWindow.selConvertRectFromScreen, new RectangleF((float)point.X, this.GetCurrentScreenFrame().Height - (float)point.Y, 0f, 0f)));
			return new Point((int)nsrect.X, (int)((float)base.Height - nsrect.Y));
		}

		// Token: 0x060059E1 RID: 23009 RVA: 0x000F4FCC File Offset: 0x000F31CC
		public override Point PointToScreen(Point point)
		{
			NSRect nsrect = Cocoa.SendRect(this.windowInfo.Handle, CocoaNativeWindow.selConvertRectToScreen, Cocoa.SendRect(this.windowInfo.ViewHandle, CocoaNativeWindow.selConvertRectFromBacking, new RectangleF((float)point.X, (float)(base.Height - point.Y), 0f, 0f)));
			return new Point((int)nsrect.X, (int)(this.GetCurrentScreenFrame().Height - nsrect.Y));
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060059E2 RID: 23010 RVA: 0x000F5060 File Offset: 0x000F3260
		// (set) Token: 0x060059E3 RID: 23011 RVA: 0x000F5068 File Offset: 0x000F3268
		public override Icon Icon
		{
			get
			{
				return this.icon;
			}
			set
			{
				if (value != null && value != this.icon)
				{
					IntPtr intPtr = IntPtr.Zero;
					using (Image image = value.ToBitmap())
					{
						intPtr = Cocoa.ToNSImage(image);
						if (!(intPtr != IntPtr.Zero))
						{
							return;
						}
						Cocoa.SendVoid(NSApplication.Handle, CocoaNativeWindow.selSetApplicationIconImage, intPtr);
					}
					if (this.current_icon_handle != IntPtr.Zero)
					{
						Cocoa.SendVoid(this.current_icon_handle, Selector.Release);
					}
					this.current_icon_handle = intPtr;
					this.icon = value;
					base.OnIconChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060059E4 RID: 23012 RVA: 0x000F5110 File Offset: 0x000F3310
		// (set) Token: 0x060059E5 RID: 23013 RVA: 0x000F512C File Offset: 0x000F332C
		public override string Title
		{
			get
			{
				return Cocoa.FromNSString(Cocoa.SendIntPtr(this.windowInfo.Handle, CocoaNativeWindow.selTitle));
			}
			set
			{
				this.SetTitle(value, true);
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060059E6 RID: 23014 RVA: 0x000F5138 File Offset: 0x000F3338
		public override bool Focused
		{
			get
			{
				return Cocoa.SendBool(this.windowInfo.Handle, CocoaNativeWindow.selIsKeyWindow);
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060059E7 RID: 23015 RVA: 0x000F5150 File Offset: 0x000F3350
		// (set) Token: 0x060059E8 RID: 23016 RVA: 0x000F5168 File Offset: 0x000F3368
		public override bool Visible
		{
			get
			{
				return Cocoa.SendBool(this.windowInfo.Handle, CocoaNativeWindow.selIsVisible);
			}
			set
			{
				Cocoa.SendVoid(this.windowInfo.Handle, CocoaNativeWindow.selSetIsVisible, value);
				base.OnVisibleChanged(EventArgs.Empty);
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060059E9 RID: 23017 RVA: 0x000F518C File Offset: 0x000F338C
		public override bool Exists
		{
			get
			{
				return this.exists;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060059EA RID: 23018 RVA: 0x000F5194 File Offset: 0x000F3394
		public override IWindowInfo WindowInfo
		{
			get
			{
				return this.windowInfo;
			}
		}

		// Token: 0x060059EB RID: 23019 RVA: 0x000F519C File Offset: 0x000F339C
		private void RestoreWindowState()
		{
			this.suppressResize++;
			if (this.windowState == WindowState.Fullscreen)
			{
				this.SetMenuVisible(true);
				if (MacOSFactory.ExclusiveFullscreen)
				{
					CG.DisplayReleaseAll();
					Cocoa.SendVoid(this.windowInfo.Handle, CocoaNativeWindow.selSetLevel, this.normalLevel);
				}
				this.RestoreBorder();
				this.InternalBounds = this.previousBounds;
			}
			else if (this.windowState == WindowState.Maximized)
			{
				this.RestoreBorder();
				this.InternalBounds = this.previousBounds;
			}
			else if (this.windowState == WindowState.Minimized)
			{
				Cocoa.SendVoid(this.windowInfo.Handle, CocoaNativeWindow.selDeminiaturize, this.windowInfo.Handle);
			}
			this.windowState = WindowState.Normal;
			this.suppressResize--;
		}

		// Token: 0x060059EC RID: 23020 RVA: 0x000F5260 File Offset: 0x000F3460
		private void HideBorder()
		{
			this.suppressResize++;
			this.SetWindowBorder(WindowBorder.Hidden);
			this.ProcessEvents();
			this.suppressResize--;
		}

		// Token: 0x060059ED RID: 23021 RVA: 0x000F528C File Offset: 0x000F348C
		private void RestoreBorder()
		{
			this.suppressResize++;
			this.SetWindowBorder((this.deferredWindowBorder != null) ? this.deferredWindowBorder.Value : ((this.previousWindowBorder != null) ? this.previousWindowBorder.Value : this.windowBorder));
			this.ProcessEvents();
			this.suppressResize--;
			this.deferredWindowBorder = null;
			this.previousWindowBorder = null;
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060059EE RID: 23022 RVA: 0x000F5314 File Offset: 0x000F3514
		// (set) Token: 0x060059EF RID: 23023 RVA: 0x000F531C File Offset: 0x000F351C
		public override WindowState WindowState
		{
			get
			{
				return this.windowState;
			}
			set
			{
				WindowState windowState = this.windowState;
				if (windowState == value)
				{
					return;
				}
				this.RestoreWindowState();
				if (value == WindowState.Fullscreen)
				{
					if (MacOSFactory.ExclusiveFullscreen)
					{
						this.normalLevel = Cocoa.SendInt(this.windowInfo.Handle, CocoaNativeWindow.selLevel);
						uint @uint = CG.ShieldingWindowLevel();
						CG.CaptureAllDisplays();
						Cocoa.SendVoid(this.windowInfo.Handle, CocoaNativeWindow.selSetLevel, @uint);
					}
					this.previousBounds = this.InternalBounds;
					this.previousWindowBorder = new WindowBorder?(this.WindowBorder);
					this.SetMenuVisible(false);
					this.HideBorder();
					this.InternalBounds = this.GetCurrentScreenFrame();
					this.windowState = value;
					base.OnWindowStateChanged(EventArgs.Empty);
					return;
				}
				if (value == WindowState.Maximized)
				{
					this.WindowShouldZoomToFrame(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, this.GetCurrentScreenVisibleFrame());
					return;
				}
				if (value == WindowState.Minimized)
				{
					Cocoa.SendVoid(this.windowInfo.Handle, CocoaNativeWindow.selMiniaturize, this.windowInfo.Handle);
					return;
				}
				if (value == WindowState.Normal)
				{
					this.windowState = value;
					base.OnWindowStateChanged(EventArgs.Empty);
					base.OnResize(EventArgs.Empty);
				}
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060059F0 RID: 23024 RVA: 0x000F5438 File Offset: 0x000F3638
		// (set) Token: 0x060059F1 RID: 23025 RVA: 0x000F5440 File Offset: 0x000F3640
		public override WindowBorder WindowBorder
		{
			get
			{
				return this.windowBorder;
			}
			set
			{
				if (this.windowState == WindowState.Fullscreen || this.windowState == WindowState.Maximized)
				{
					this.deferredWindowBorder = new WindowBorder?(value);
					return;
				}
				if (this.windowBorder == value)
				{
					return;
				}
				this.SetWindowBorder(value);
				base.OnWindowBorderChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060059F2 RID: 23026 RVA: 0x000F5480 File Offset: 0x000F3680
		private void SetWindowBorder(WindowBorder windowBorder)
		{
			this.windowBorder = windowBorder;
			this.UpdateWindowBorder();
		}

		// Token: 0x060059F3 RID: 23027 RVA: 0x000F5490 File Offset: 0x000F3690
		private static NSWindowStyle GetStyleMask(WindowBorder windowBorder)
		{
			switch (windowBorder)
			{
			case WindowBorder.Resizable:
				return NSWindowStyle.Titled | NSWindowStyle.Closable | NSWindowStyle.Miniaturizable | NSWindowStyle.Resizable;
			case WindowBorder.Fixed:
				return NSWindowStyle.Titled | NSWindowStyle.Closable | NSWindowStyle.Miniaturizable;
			case WindowBorder.Hidden:
				return NSWindowStyle.Borderless;
			default:
				return NSWindowStyle.Borderless;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060059F4 RID: 23028 RVA: 0x000F54BC File Offset: 0x000F36BC
		// (set) Token: 0x060059F5 RID: 23029 RVA: 0x000F5538 File Offset: 0x000F3738
		public override Rectangle Bounds
		{
			get
			{
				NSRect nsrect = Cocoa.SendRect(this.windowInfo.Handle, CocoaNativeWindow.selFrame);
				return new Rectangle((int)nsrect.X, (int)(this.GetCurrentScreenFrame().Height - nsrect.Y - nsrect.Height), (int)nsrect.Width, (int)nsrect.Height);
			}
			set
			{
				Cocoa.SendVoid(this.windowInfo.Handle, CocoaNativeWindow.selSetFrame, new RectangleF((float)value.X, this.GetCurrentScreenFrame().Height - (float)value.Y - (float)value.Height, (float)value.Width, (float)value.Height), true);
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060059F6 RID: 23030 RVA: 0x000F55A0 File Offset: 0x000F37A0
		// (set) Token: 0x060059F7 RID: 23031 RVA: 0x000F55BC File Offset: 0x000F37BC
		private RectangleF InternalBounds
		{
			get
			{
				return Cocoa.SendRect(this.windowInfo.Handle, CocoaNativeWindow.selFrame);
			}
			set
			{
				Cocoa.SendVoid(this.windowInfo.Handle, CocoaNativeWindow.selSetFrame, value, true);
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060059F8 RID: 23032 RVA: 0x000F55DC File Offset: 0x000F37DC
		// (set) Token: 0x060059F9 RID: 23033 RVA: 0x000F5638 File Offset: 0x000F3838
		public override Size ClientSize
		{
			get
			{
				NSRect rect = Cocoa.SendRect(this.windowInfo.ViewHandle, CocoaNativeWindow.selBounds);
				NSRect nsrect = Cocoa.SendRect(this.windowInfo.Handle, CocoaNativeWindow.selConvertRectToBacking, rect);
				return new Size((int)nsrect.Width, (int)nsrect.Height);
			}
			set
			{
				NSRect rect = Cocoa.SendRect(this.windowInfo.Handle, CocoaNativeWindow.selConvertRectFromBacking, new RectangleF(PointF.Empty, value));
				NSRect nsrect = Cocoa.SendRect(this.windowInfo.Handle, CocoaNativeWindow.selFrameRectForContentRect, rect);
				this.Size = new Size((int)nsrect.Width, (int)nsrect.Height);
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060059FA RID: 23034 RVA: 0x000F56AC File Offset: 0x000F38AC
		// (set) Token: 0x060059FB RID: 23035 RVA: 0x000F56B4 File Offset: 0x000F38B4
		public override MouseCursor Cursor
		{
			get
			{
				return this.selectedCursor;
			}
			set
			{
				this.selectedCursor = value;
				this.InvalidateCursorRects();
			}
		}

		// Token: 0x060059FC RID: 23036 RVA: 0x000F56C4 File Offset: 0x000F38C4
		private static IntPtr ToNSCursor(MouseCursor cursor)
		{
			IntPtr intPtr = Cocoa.SendIntPtr(Cocoa.SendIntPtr(CocoaNativeWindow.NSBitmapImageRep, Selector.Alloc), CocoaNativeWindow.selInitWithBitmapDataPlanes, IntPtr.Zero, cursor.Width, cursor.Height, 8, 4, 1, 0, CocoaNativeWindow.NSDeviceRGBColorSpace, NSBitmapFormat.AlphaFirst, 4 * cursor.Width, 32);
			if (intPtr == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			int num = 0;
			IntPtr ptr = Cocoa.SendIntPtr(intPtr, CocoaNativeWindow.selBitmapData);
			for (int i = 0; i < cursor.Height; i++)
			{
				for (int j = 0; j < cursor.Width; j++)
				{
					uint num2 = (uint)BitConverter.ToInt32(cursor.Data, num);
					if (BitConverter.IsLittleEndian)
					{
						num2 = ((num2 & 255U) << 24 | (num2 & 65280U) << 8 | (num2 & 16711680U) >> 8 | (num2 & 4278190080U) >> 24);
					}
					Marshal.WriteInt32(ptr, num, (int)num2);
					num += 4;
				}
			}
			IntPtr intPtr2 = Cocoa.SendIntPtr(Cocoa.SendIntPtr(CocoaNativeWindow.NSImage, Selector.Alloc), CocoaNativeWindow.selInitWithSize, new SizeF((float)cursor.Width, (float)cursor.Height));
			if (intPtr2 == IntPtr.Zero)
			{
				Cocoa.SendVoid(intPtr, Selector.Release);
				return IntPtr.Zero;
			}
			Cocoa.SendVoid(intPtr2, CocoaNativeWindow.selAddRepresentation, intPtr);
			IntPtr result = Cocoa.SendIntPtr(Cocoa.SendIntPtr(CocoaNativeWindow.NSCursor, Selector.Alloc), CocoaNativeWindow.selInitWithImageHotSpot, intPtr2, new PointF((float)cursor.X, (float)cursor.Y));
			Cocoa.SendVoid(intPtr, Selector.Release);
			Cocoa.SendVoid(intPtr2, Selector.Release);
			return result;
		}

		// Token: 0x060059FD RID: 23037 RVA: 0x000F5858 File Offset: 0x000F3A58
		private void ResetCursorRects(IntPtr sender, IntPtr cmd)
		{
			NSRect rect = Cocoa.SendRect(this.windowInfo.ViewHandle, CocoaNativeWindow.selBounds);
			IntPtr intPtr = IntPtr.Zero;
			if (this.selectedCursor == MouseCursor.Default)
			{
				intPtr = Cocoa.SendIntPtr(CocoaNativeWindow.NSCursor, CocoaNativeWindow.selArrowCursor);
			}
			else
			{
				intPtr = CocoaNativeWindow.ToNSCursor(this.selectedCursor);
			}
			if (intPtr != IntPtr.Zero)
			{
				Cocoa.SendVoid(sender, CocoaNativeWindow.selAddCursorRect, rect, intPtr);
			}
		}

		// Token: 0x060059FE RID: 23038 RVA: 0x000F58C8 File Offset: 0x000F3AC8
		private void InvalidateCursorRects()
		{
			Cocoa.SendVoid(this.windowInfo.Handle, CocoaNativeWindow.selInvalidateCursorRectsForView, this.windowInfo.ViewHandle);
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060059FF RID: 23039 RVA: 0x000F58EC File Offset: 0x000F3AEC
		// (set) Token: 0x06005A00 RID: 23040 RVA: 0x000F58F4 File Offset: 0x000F3AF4
		public override bool CursorVisible
		{
			get
			{
				return this.cursorVisible;
			}
			set
			{
				if (value && !this.cursorVisible)
				{
					this.SetCursorVisible(true);
				}
				else if (!value && this.cursorVisible)
				{
					this.SetCursorVisible(false);
				}
				this.cursorVisible = value;
			}
		}

		// Token: 0x06005A01 RID: 23041 RVA: 0x000F5924 File Offset: 0x000F3B24
		protected override void Dispose(bool disposing)
		{
			if (this.disposed)
			{
				return;
			}
			if (!NSApplication.IsUIThread)
			{
				return;
			}
			NSApplication.Quit -= this.ApplicationQuit;
			if (disposing)
			{
				this.CursorVisible = true;
				if (this.exists)
				{
					this.CloseWindow(true);
				}
				if (this.trackingArea != IntPtr.Zero)
				{
					Cocoa.SendVoid(this.windowInfo.ViewHandle, CocoaNativeWindow.selRemoveTrackingArea, this.trackingArea);
					Cocoa.SendVoid(this.trackingArea, Selector.Release);
					this.trackingArea = IntPtr.Zero;
				}
				this.windowInfo.Dispose();
			}
			this.disposed = true;
			base.OnDisposed(EventArgs.Empty);
		}

		// Token: 0x06005A02 RID: 23042 RVA: 0x000F59D4 File Offset: 0x000F3BD4
		public static IntPtr GetView(IntPtr windowHandle)
		{
			return Cocoa.SendIntPtr(windowHandle, CocoaNativeWindow.selContentView);
		}

		// Token: 0x06005A03 RID: 23043 RVA: 0x000F59E4 File Offset: 0x000F3BE4
		private RectangleF GetContentViewFrame()
		{
			return Cocoa.SendRect(this.windowInfo.ViewHandle, CocoaNativeWindow.selFrame);
		}

		// Token: 0x06005A04 RID: 23044 RVA: 0x000F5A00 File Offset: 0x000F3C00
		private IntPtr GetCurrentScreen()
		{
			return Cocoa.SendIntPtr(this.windowInfo.Handle, CocoaNativeWindow.selScreen);
		}

		// Token: 0x06005A05 RID: 23045 RVA: 0x000F5A18 File Offset: 0x000F3C18
		private RectangleF GetCurrentScreenFrame()
		{
			return Cocoa.SendRect(this.GetCurrentScreen(), CocoaNativeWindow.selFrame);
		}

		// Token: 0x06005A06 RID: 23046 RVA: 0x000F5A30 File Offset: 0x000F3C30
		private RectangleF GetCurrentScreenVisibleFrame()
		{
			return Cocoa.SendRect(this.GetCurrentScreen(), CocoaNativeWindow.selVisibleFrame);
		}

		// Token: 0x06005A07 RID: 23047 RVA: 0x000F5A48 File Offset: 0x000F3C48
		private void SetCursorVisible(bool visible)
		{
			if (!visible && !this.Bounds.Contains(new Point(this.MouseState.X, this.MouseState.Y)))
			{
				Mouse.SetPosition((double)((this.Bounds.Left + this.Bounds.Right) / 2), (double)((this.Bounds.Top + this.Bounds.Bottom) / 2));
			}
			else if (visible)
			{
				Point point = this.PointToScreen(new Point(this.MouseState.X, this.MouseState.Y));
				Mouse.SetPosition((double)point.X, (double)point.Y);
			}
			CG.AssociateMouseAndMouseCursorPosition(visible);
			Cocoa.SendVoid(CocoaNativeWindow.NSCursor, visible ? CocoaNativeWindow.selUnhide : CocoaNativeWindow.selHide);
		}

		// Token: 0x06005A08 RID: 23048 RVA: 0x000F5B28 File Offset: 0x000F3D28
		private void SetMenuVisible(bool visible)
		{
			NSApplicationPresentationOptions nsapplicationPresentationOptions = (NSApplicationPresentationOptions)Cocoa.SendInt(NSApplication.Handle, CocoaNativeWindow.selPresentationOptions);
			NSApplicationPresentationOptions nsapplicationPresentationOptions2 = (NSApplicationPresentationOptions)10;
			if (!visible)
			{
				nsapplicationPresentationOptions |= nsapplicationPresentationOptions2;
			}
			else
			{
				nsapplicationPresentationOptions &= ~nsapplicationPresentationOptions2;
			}
			Cocoa.SendVoid(NSApplication.Handle, CocoaNativeWindow.selSetPresentationOptions, (int)nsapplicationPresentationOptions);
		}

		// Token: 0x06005A09 RID: 23049 RVA: 0x000F5B68 File Offset: 0x000F3D68
		private void SetTitle(string newTitle, bool callEvent)
		{
			this.title = (newTitle ?? "");
			Cocoa.SendIntPtr(this.windowInfo.Handle, CocoaNativeWindow.selSetTitle, Cocoa.ToNSString(this.title));
			if (callEvent)
			{
				base.OnTitleChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06005A0A RID: 23050 RVA: 0x000F5BB4 File Offset: 0x000F3DB4
		private void UpdateWindowBorder()
		{
			Cocoa.SendVoid(this.windowInfo.Handle, CocoaNativeWindow.selSetStyleMask, (uint)CocoaNativeWindow.GetStyleMask(this.windowBorder));
			this.SetTitle(this.title, false);
		}

		// Token: 0x06005A0B RID: 23051 RVA: 0x000F5BE4 File Offset: 0x000F3DE4
		private NSWindowStyle GetStyleMask()
		{
			return (NSWindowStyle)Cocoa.SendUint(this.windowInfo.Handle, CocoaNativeWindow.selStyleMask);
		}

		// Token: 0x06005A0C RID: 23052 RVA: 0x000F5BFC File Offset: 0x000F3DFC
		private void CloseWindow(bool shutdown)
		{
			if (!this.Exists)
			{
				return;
			}
			this.exists = false;
			if (this.GetStyleMask() == NSWindowStyle.Borderless || shutdown)
			{
				if (this.WindowShouldClose(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero))
				{
					Cocoa.SendVoid(this.windowInfo.Handle, CocoaNativeWindow.selClose);
					return;
				}
			}
			else
			{
				Cocoa.SendVoid(this.windowInfo.Handle, CocoaNativeWindow.selPerformClose, this.windowInfo.Handle);
			}
		}

		// Token: 0x0400B4F1 RID: 46321
		private static int UniqueId;

		// Token: 0x0400B4F2 RID: 46322
		private static readonly IntPtr selNextEventMatchingMask = Selector.Get("nextEventMatchingMask:untilDate:inMode:dequeue:");

		// Token: 0x0400B4F3 RID: 46323
		private static readonly IntPtr selSendEvent = Selector.Get("sendEvent:");

		// Token: 0x0400B4F4 RID: 46324
		private static readonly IntPtr selContentView = Selector.Get("contentView");

		// Token: 0x0400B4F5 RID: 46325
		private static readonly IntPtr selConvertRectFromScreen = Selector.Get("convertRectFromScreen:");

		// Token: 0x0400B4F6 RID: 46326
		private static readonly IntPtr selConvertRectToScreen = Selector.Get("convertRectToScreen:");

		// Token: 0x0400B4F7 RID: 46327
		private static readonly IntPtr selPerformClose = Selector.Get("performClose:");

		// Token: 0x0400B4F8 RID: 46328
		private static readonly IntPtr selClose = Selector.Get("close");

		// Token: 0x0400B4F9 RID: 46329
		private static readonly IntPtr selTitle = Selector.Get("title");

		// Token: 0x0400B4FA RID: 46330
		private static readonly IntPtr selSetTitle = Selector.Get("setTitle:");

		// Token: 0x0400B4FB RID: 46331
		private static readonly IntPtr selSetApplicationIconImage = Selector.Get("setApplicationIconImage:");

		// Token: 0x0400B4FC RID: 46332
		private static readonly IntPtr selIsKeyWindow = Selector.Get("isKeyWindow");

		// Token: 0x0400B4FD RID: 46333
		private static readonly IntPtr selIsVisible = Selector.Get("isVisible");

		// Token: 0x0400B4FE RID: 46334
		private static readonly IntPtr selSetIsVisible = Selector.Get("setIsVisible:");

		// Token: 0x0400B4FF RID: 46335
		private static readonly IntPtr selFrame = Selector.Get("frame");

		// Token: 0x0400B500 RID: 46336
		private static readonly IntPtr selVisibleFrame = Selector.Get("visibleFrame");

		// Token: 0x0400B501 RID: 46337
		private static readonly IntPtr selBounds = Selector.Get("bounds");

		// Token: 0x0400B502 RID: 46338
		private static readonly IntPtr selScreen = Selector.Get("screen");

		// Token: 0x0400B503 RID: 46339
		private static readonly IntPtr selSetFrame = Selector.Get("setFrame:display:");

		// Token: 0x0400B504 RID: 46340
		private static readonly IntPtr selConvertRectToBacking = Selector.Get("convertRectToBacking:");

		// Token: 0x0400B505 RID: 46341
		private static readonly IntPtr selConvertRectFromBacking = Selector.Get("convertRectFromBacking:");

		// Token: 0x0400B506 RID: 46342
		private static readonly IntPtr selFrameRectForContentRect = Selector.Get("frameRectForContentRect:");

		// Token: 0x0400B507 RID: 46343
		private static readonly IntPtr selType = Selector.Get("type");

		// Token: 0x0400B508 RID: 46344
		private static readonly IntPtr selKeyCode = Selector.Get("keyCode");

		// Token: 0x0400B509 RID: 46345
		private static readonly IntPtr selModifierFlags = Selector.Get("modifierFlags");

		// Token: 0x0400B50A RID: 46346
		private static readonly IntPtr selIsARepeat = Selector.Get("isARepeat");

		// Token: 0x0400B50B RID: 46347
		private static readonly IntPtr selCharactersIgnoringModifiers = Selector.Get("charactersIgnoringModifiers");

		// Token: 0x0400B50C RID: 46348
		private static readonly IntPtr selAddTrackingArea = Selector.Get("addTrackingArea:");

		// Token: 0x0400B50D RID: 46349
		private static readonly IntPtr selRemoveTrackingArea = Selector.Get("removeTrackingArea:");

		// Token: 0x0400B50E RID: 46350
		private static readonly IntPtr selTrackingArea = Selector.Get("trackingArea");

		// Token: 0x0400B50F RID: 46351
		private static readonly IntPtr selInitWithSize = Selector.Get("initWithSize:");

		// Token: 0x0400B510 RID: 46352
		private static readonly IntPtr selInitWithRect = Selector.Get("initWithRect:options:owner:userInfo:");

		// Token: 0x0400B511 RID: 46353
		private static readonly IntPtr selOwner = Selector.Get("owner");

		// Token: 0x0400B512 RID: 46354
		private static readonly IntPtr selLocationInWindowOwner = Selector.Get("locationInWindow");

		// Token: 0x0400B513 RID: 46355
		private static readonly IntPtr selHide = Selector.Get("hide");

		// Token: 0x0400B514 RID: 46356
		private static readonly IntPtr selUnhide = Selector.Get("unhide");

		// Token: 0x0400B515 RID: 46357
		private static readonly IntPtr selScrollingDeltaX = Selector.Get("scrollingDeltaX");

		// Token: 0x0400B516 RID: 46358
		private static readonly IntPtr selScrollingDeltaY = Selector.Get("scrollingDeltaY");

		// Token: 0x0400B517 RID: 46359
		private static readonly IntPtr selDeltaX = Selector.Get("deltaX");

		// Token: 0x0400B518 RID: 46360
		private static readonly IntPtr selDeltaY = Selector.Get("deltaY");

		// Token: 0x0400B519 RID: 46361
		private static readonly IntPtr selButtonNumber = Selector.Get("buttonNumber");

		// Token: 0x0400B51A RID: 46362
		private static readonly IntPtr selSetStyleMask = Selector.Get("setStyleMask:");

		// Token: 0x0400B51B RID: 46363
		private static readonly IntPtr selStyleMask = Selector.Get("styleMask");

		// Token: 0x0400B51C RID: 46364
		private static readonly IntPtr selHasPreciseScrollingDeltas = Selector.Get("hasPreciseScrollingDeltas");

		// Token: 0x0400B51D RID: 46365
		private static readonly IntPtr selMiniaturize = Selector.Get("miniaturize:");

		// Token: 0x0400B51E RID: 46366
		private static readonly IntPtr selDeminiaturize = Selector.Get("deminiaturize:");

		// Token: 0x0400B51F RID: 46367
		private static readonly IntPtr selLevel = Selector.Get("level");

		// Token: 0x0400B520 RID: 46368
		private static readonly IntPtr selSetLevel = Selector.Get("setLevel:");

		// Token: 0x0400B521 RID: 46369
		private static readonly IntPtr selPresentationOptions = Selector.Get("presentationOptions");

		// Token: 0x0400B522 RID: 46370
		private static readonly IntPtr selSetPresentationOptions = Selector.Get("setPresentationOptions:");

		// Token: 0x0400B523 RID: 46371
		private static readonly IntPtr selArrowCursor = Selector.Get("arrowCursor");

		// Token: 0x0400B524 RID: 46372
		private static readonly IntPtr selAddCursorRect = Selector.Get("addCursorRect:cursor:");

		// Token: 0x0400B525 RID: 46373
		private static readonly IntPtr selInvalidateCursorRectsForView = Selector.Get("invalidateCursorRectsForView:");

		// Token: 0x0400B526 RID: 46374
		private static readonly IntPtr selInitWithBitmapDataPlanes = Selector.Get("initWithBitmapDataPlanes:pixelsWide:pixelsHigh:bitsPerSample:samplesPerPixel:hasAlpha:isPlanar:colorSpaceName:bitmapFormat:bytesPerRow:bitsPerPixel:");

		// Token: 0x0400B527 RID: 46375
		private static readonly IntPtr selBitmapData = Selector.Get("bitmapData");

		// Token: 0x0400B528 RID: 46376
		private static readonly IntPtr selAddRepresentation = Selector.Get("addRepresentation:");

		// Token: 0x0400B529 RID: 46377
		private static readonly IntPtr selInitWithImageHotSpot = Selector.Get("initWithImage:hotSpot:");

		// Token: 0x0400B52A RID: 46378
		private static readonly IntPtr NSDefaultRunLoopMode;

		// Token: 0x0400B52B RID: 46379
		private static readonly IntPtr NSCursor;

		// Token: 0x0400B52C RID: 46380
		private static readonly IntPtr NSImage;

		// Token: 0x0400B52D RID: 46381
		private static readonly IntPtr NSBitmapImageRep;

		// Token: 0x0400B52E RID: 46382
		private static readonly IntPtr NSDeviceRGBColorSpace = Cocoa.ToNSString("NSDeviceRGBColorSpace");

		// Token: 0x0400B52F RID: 46383
		private CocoaWindowInfo windowInfo;

		// Token: 0x0400B530 RID: 46384
		private IntPtr windowClass;

		// Token: 0x0400B531 RID: 46385
		private IntPtr trackingArea;

		// Token: 0x0400B532 RID: 46386
		private IntPtr current_icon_handle;

		// Token: 0x0400B533 RID: 46387
		private bool disposed;

		// Token: 0x0400B534 RID: 46388
		private bool exists;

		// Token: 0x0400B535 RID: 46389
		private bool cursorVisible = true;

		// Token: 0x0400B536 RID: 46390
		private Icon icon;

		// Token: 0x0400B537 RID: 46391
		private WindowBorder windowBorder;

		// Token: 0x0400B538 RID: 46392
		private WindowBorder? deferredWindowBorder;

		// Token: 0x0400B539 RID: 46393
		private WindowBorder? previousWindowBorder;

		// Token: 0x0400B53A RID: 46394
		private WindowState windowState;

		// Token: 0x0400B53B RID: 46395
		private string title;

		// Token: 0x0400B53C RID: 46396
		private RectangleF previousBounds;

		// Token: 0x0400B53D RID: 46397
		private int normalLevel;

		// Token: 0x0400B53E RID: 46398
		private bool shouldClose;

		// Token: 0x0400B53F RID: 46399
		private int suppressResize;

		// Token: 0x0400B540 RID: 46400
		private MouseCursor selectedCursor = MouseCursor.Default;

		// Token: 0x0400B541 RID: 46401
		private CocoaNativeWindow.WindowKeyDownDelegate WindowKeyDownHandler;

		// Token: 0x0400B542 RID: 46402
		private CocoaNativeWindow.WindowDidResizeDelegate WindowDidResizeHandler;

		// Token: 0x0400B543 RID: 46403
		private CocoaNativeWindow.WindowDidMoveDelegate WindowDidMoveHandler;

		// Token: 0x0400B544 RID: 46404
		private CocoaNativeWindow.WindowDidBecomeKeyDelegate WindowDidBecomeKeyHandler;

		// Token: 0x0400B545 RID: 46405
		private CocoaNativeWindow.WindowDidResignKeyDelegate WindowDidResignKeyHandler;

		// Token: 0x0400B546 RID: 46406
		private CocoaNativeWindow.WindowWillMiniaturizeDelegate WindowWillMiniaturizeHandler;

		// Token: 0x0400B547 RID: 46407
		private CocoaNativeWindow.WindowDidMiniaturizeDelegate WindowDidMiniaturizeHandler;

		// Token: 0x0400B548 RID: 46408
		private CocoaNativeWindow.WindowDidDeminiaturizeDelegate WindowDidDeminiaturizeHandler;

		// Token: 0x0400B549 RID: 46409
		private CocoaNativeWindow.WindowShouldZoomToFrameDelegate WindowShouldZoomToFrameHandler;

		// Token: 0x0400B54A RID: 46410
		private CocoaNativeWindow.WindowShouldCloseDelegate WindowShouldCloseHandler;

		// Token: 0x0400B54B RID: 46411
		private CocoaNativeWindow.AcceptsFirstResponderDelegate AcceptsFirstResponderHandler;

		// Token: 0x0400B54C RID: 46412
		private CocoaNativeWindow.CanBecomeKeyWindowDelegate CanBecomeKeyWindowHandler;

		// Token: 0x0400B54D RID: 46413
		private CocoaNativeWindow.CanBecomeMainWindowDelegate CanBecomeMainWindowHandler;

		// Token: 0x0400B54E RID: 46414
		private CocoaNativeWindow.ResetCursorRectsDelegate ResetCursorRectsHandler;

		// Token: 0x02000B10 RID: 2832
		// (Invoke) Token: 0x06005A0E RID: 23054
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate void WindowKeyDownDelegate(IntPtr self, IntPtr cmd, IntPtr notification);

		// Token: 0x02000B11 RID: 2833
		// (Invoke) Token: 0x06005A12 RID: 23058
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate void WindowDidResizeDelegate(IntPtr self, IntPtr cmd, IntPtr notification);

		// Token: 0x02000B12 RID: 2834
		// (Invoke) Token: 0x06005A16 RID: 23062
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate void WindowDidMoveDelegate(IntPtr self, IntPtr cmd, IntPtr notification);

		// Token: 0x02000B13 RID: 2835
		// (Invoke) Token: 0x06005A1A RID: 23066
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate void WindowDidBecomeKeyDelegate(IntPtr self, IntPtr cmd, IntPtr notification);

		// Token: 0x02000B14 RID: 2836
		// (Invoke) Token: 0x06005A1E RID: 23070
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate void WindowDidResignKeyDelegate(IntPtr self, IntPtr cmd, IntPtr notification);

		// Token: 0x02000B15 RID: 2837
		// (Invoke) Token: 0x06005A22 RID: 23074
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate void WindowWillMiniaturizeDelegate(IntPtr self, IntPtr cmd, IntPtr notification);

		// Token: 0x02000B16 RID: 2838
		// (Invoke) Token: 0x06005A26 RID: 23078
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate void WindowDidMiniaturizeDelegate(IntPtr self, IntPtr cmd, IntPtr notification);

		// Token: 0x02000B17 RID: 2839
		// (Invoke) Token: 0x06005A2A RID: 23082
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate void WindowDidDeminiaturizeDelegate(IntPtr self, IntPtr cmd, IntPtr notification);

		// Token: 0x02000B18 RID: 2840
		// (Invoke) Token: 0x06005A2E RID: 23086
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate bool WindowShouldZoomToFrameDelegate(IntPtr self, IntPtr cmd, IntPtr nsWindow, RectangleF toFrame);

		// Token: 0x02000B19 RID: 2841
		// (Invoke) Token: 0x06005A32 RID: 23090
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate bool WindowShouldCloseDelegate(IntPtr self, IntPtr cmd, IntPtr sender);

		// Token: 0x02000B1A RID: 2842
		// (Invoke) Token: 0x06005A36 RID: 23094
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate bool AcceptsFirstResponderDelegate(IntPtr self, IntPtr cmd);

		// Token: 0x02000B1B RID: 2843
		// (Invoke) Token: 0x06005A3A RID: 23098
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate bool CanBecomeKeyWindowDelegate(IntPtr self, IntPtr cmd);

		// Token: 0x02000B1C RID: 2844
		// (Invoke) Token: 0x06005A3E RID: 23102
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate bool CanBecomeMainWindowDelegate(IntPtr self, IntPtr cmd);

		// Token: 0x02000B1D RID: 2845
		// (Invoke) Token: 0x06005A42 RID: 23106
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate void ResetCursorRectsDelegate(IntPtr self, IntPtr cmd);
	}
}
