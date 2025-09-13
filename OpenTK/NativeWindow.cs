using System;
using System.ComponentModel;
using System.Drawing;
using OpenTK.Graphics;
using OpenTK.Input;
using OpenTK.Platform;

namespace OpenTK
{
	// Token: 0x02000051 RID: 81
	public class NativeWindow : INativeWindow, IDisposable
	{
		// Token: 0x0600056F RID: 1391 RVA: 0x00014CD0 File Offset: 0x00012ED0
		public NativeWindow() : this(640, 480, "OpenTK Native Window", GameWindowFlags.Default, GraphicsMode.Default, DisplayDevice.Default)
		{
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00014CF4 File Offset: 0x00012EF4
		public NativeWindow(int width, int height, string title, GameWindowFlags options, GraphicsMode mode, DisplayDevice device) : this((device != null) ? (device.Bounds.Left + (device.Bounds.Width - width) / 2) : 0, (device != null) ? (device.Bounds.Top + (device.Bounds.Height - height) / 2) : 0, width, height, title, options, mode, device)
		{
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00014D64 File Offset: 0x00012F64
		public NativeWindow(int x, int y, int width, int height, string title, GameWindowFlags options, GraphicsMode mode, DisplayDevice device)
		{
			if (width < 1)
			{
				throw new ArgumentOutOfRangeException("width", "Must be greater than zero.");
			}
			if (height < 1)
			{
				throw new ArgumentOutOfRangeException("height", "Must be greater than zero.");
			}
			if (mode == null)
			{
				throw new ArgumentNullException("mode");
			}
			this.options = options;
			this.device = device;
			IPlatformFactory @default = Factory.Default;
			this.implementation = @default.CreateNativeWindow(x, y, width, height, title, mode, options, this.device);
			@default.RegisterResource(this);
			if ((options & GameWindowFlags.Fullscreen) != GameWindowFlags.Default)
			{
				if (this.device != null)
				{
					this.device.ChangeResolution(width, height, mode.ColorFormat.BitsPerPixel, 0f);
				}
				this.WindowState = WindowState.Fullscreen;
			}
			if ((options & GameWindowFlags.FixedWindow) != GameWindowFlags.Default)
			{
				this.WindowBorder = WindowBorder.Fixed;
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x000150F8 File Offset: 0x000132F8
		public void Close()
		{
			this.EnsureUndisposed();
			this.implementation.Close();
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001510C File Offset: 0x0001330C
		public Point PointToClient(Point point)
		{
			return this.implementation.PointToClient(point);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0001511C File Offset: 0x0001331C
		public Point PointToScreen(Point point)
		{
			return this.implementation.PointToScreen(point);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001512C File Offset: 0x0001332C
		public void ProcessEvents()
		{
			this.ProcessEvents(false);
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00015138 File Offset: 0x00013338
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x0001514C File Offset: 0x0001334C
		public Rectangle Bounds
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.Bounds;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.Bounds = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x00015160 File Offset: 0x00013360
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x00015174 File Offset: 0x00013374
		public Rectangle ClientRectangle
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.ClientRectangle;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.ClientRectangle = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x00015188 File Offset: 0x00013388
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x0001519C File Offset: 0x0001339C
		public Size ClientSize
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.ClientSize;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.ClientSize = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x000151B0 File Offset: 0x000133B0
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x000151C4 File Offset: 0x000133C4
		public MouseCursor Cursor
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.Cursor;
			}
			set
			{
				this.EnsureUndisposed();
				if (value == null)
				{
					value = MouseCursor.Empty;
				}
				this.implementation.Cursor = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x000151E4 File Offset: 0x000133E4
		public bool Exists
		{
			get
			{
				return !this.IsDisposed && this.implementation.Exists;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x000151FC File Offset: 0x000133FC
		public bool Focused
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.Focused;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x00015210 File Offset: 0x00013410
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x00015224 File Offset: 0x00013424
		public int Height
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.Height;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.Height = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x00015238 File Offset: 0x00013438
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x0001524C File Offset: 0x0001344C
		public Icon Icon
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.Icon;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.Icon = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x00015260 File Offset: 0x00013460
		[Obsolete]
		public IInputDriver InputDriver
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.InputDriver;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x00015274 File Offset: 0x00013474
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x00015288 File Offset: 0x00013488
		public Point Location
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.Location;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.Location = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0001529C File Offset: 0x0001349C
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x000152B0 File Offset: 0x000134B0
		public Size Size
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.Size;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.Size = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x000152C4 File Offset: 0x000134C4
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x000152D8 File Offset: 0x000134D8
		public string Title
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.Title;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.Title = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x000152EC File Offset: 0x000134EC
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x00015300 File Offset: 0x00013500
		public bool Visible
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.Visible;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.Visible = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00015314 File Offset: 0x00013514
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x00015328 File Offset: 0x00013528
		public int Width
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.Width;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.Width = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0001533C File Offset: 0x0001353C
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x0001534C File Offset: 0x0001354C
		public WindowBorder WindowBorder
		{
			get
			{
				return this.implementation.WindowBorder;
			}
			set
			{
				this.implementation.WindowBorder = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0001535C File Offset: 0x0001355C
		public IWindowInfo WindowInfo
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.WindowInfo;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00015370 File Offset: 0x00013570
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x00015380 File Offset: 0x00013580
		public virtual WindowState WindowState
		{
			get
			{
				return this.implementation.WindowState;
			}
			set
			{
				this.implementation.WindowState = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00015390 File Offset: 0x00013590
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x000153A4 File Offset: 0x000135A4
		public int X
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.X;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.X = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x000153B8 File Offset: 0x000135B8
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x000153CC File Offset: 0x000135CC
		public int Y
		{
			get
			{
				this.EnsureUndisposed();
				return this.implementation.Y;
			}
			set
			{
				this.EnsureUndisposed();
				this.implementation.Y = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x000153E0 File Offset: 0x000135E0
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x000153E8 File Offset: 0x000135E8
		public bool CursorVisible
		{
			get
			{
				return this.cursor_visible;
			}
			set
			{
				this.cursor_visible = value;
				this.implementation.CursorVisible = value;
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x0600059A RID: 1434 RVA: 0x00015400 File Offset: 0x00013600
		// (remove) Token: 0x0600059B RID: 1435 RVA: 0x00015438 File Offset: 0x00013638
		public event EventHandler<EventArgs> Closed = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x0600059C RID: 1436 RVA: 0x00015470 File Offset: 0x00013670
		// (remove) Token: 0x0600059D RID: 1437 RVA: 0x000154A8 File Offset: 0x000136A8
		public event EventHandler<CancelEventArgs> Closing = delegate(object param0, CancelEventArgs param1)
		{
		};

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x0600059E RID: 1438 RVA: 0x000154E0 File Offset: 0x000136E0
		// (remove) Token: 0x0600059F RID: 1439 RVA: 0x00015518 File Offset: 0x00013718
		public event EventHandler<EventArgs> Disposed = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060005A0 RID: 1440 RVA: 0x00015550 File Offset: 0x00013750
		// (remove) Token: 0x060005A1 RID: 1441 RVA: 0x00015588 File Offset: 0x00013788
		public event EventHandler<EventArgs> FocusedChanged = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060005A2 RID: 1442 RVA: 0x000155C0 File Offset: 0x000137C0
		// (remove) Token: 0x060005A3 RID: 1443 RVA: 0x000155F8 File Offset: 0x000137F8
		public event EventHandler<EventArgs> IconChanged = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060005A4 RID: 1444 RVA: 0x00015630 File Offset: 0x00013830
		// (remove) Token: 0x060005A5 RID: 1445 RVA: 0x00015668 File Offset: 0x00013868
		public event EventHandler<KeyboardKeyEventArgs> KeyDown = delegate(object param0, KeyboardKeyEventArgs param1)
		{
		};

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060005A6 RID: 1446 RVA: 0x000156A0 File Offset: 0x000138A0
		// (remove) Token: 0x060005A7 RID: 1447 RVA: 0x000156D8 File Offset: 0x000138D8
		public event EventHandler<KeyPressEventArgs> KeyPress = delegate(object param0, KeyPressEventArgs param1)
		{
		};

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060005A8 RID: 1448 RVA: 0x00015710 File Offset: 0x00013910
		// (remove) Token: 0x060005A9 RID: 1449 RVA: 0x00015748 File Offset: 0x00013948
		public event EventHandler<KeyboardKeyEventArgs> KeyUp = delegate(object param0, KeyboardKeyEventArgs param1)
		{
		};

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x060005AA RID: 1450 RVA: 0x00015780 File Offset: 0x00013980
		// (remove) Token: 0x060005AB RID: 1451 RVA: 0x000157B8 File Offset: 0x000139B8
		public event EventHandler<EventArgs> Move = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x060005AC RID: 1452 RVA: 0x000157F0 File Offset: 0x000139F0
		// (remove) Token: 0x060005AD RID: 1453 RVA: 0x00015828 File Offset: 0x00013A28
		public event EventHandler<EventArgs> MouseEnter = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x060005AE RID: 1454 RVA: 0x00015860 File Offset: 0x00013A60
		// (remove) Token: 0x060005AF RID: 1455 RVA: 0x00015898 File Offset: 0x00013A98
		public event EventHandler<EventArgs> MouseLeave = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x060005B0 RID: 1456 RVA: 0x000158D0 File Offset: 0x00013AD0
		// (remove) Token: 0x060005B1 RID: 1457 RVA: 0x00015908 File Offset: 0x00013B08
		public event EventHandler<EventArgs> Resize = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x060005B2 RID: 1458 RVA: 0x00015940 File Offset: 0x00013B40
		// (remove) Token: 0x060005B3 RID: 1459 RVA: 0x00015978 File Offset: 0x00013B78
		public event EventHandler<EventArgs> TitleChanged = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060005B4 RID: 1460 RVA: 0x000159B0 File Offset: 0x00013BB0
		// (remove) Token: 0x060005B5 RID: 1461 RVA: 0x000159E8 File Offset: 0x00013BE8
		public event EventHandler<EventArgs> VisibleChanged = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060005B6 RID: 1462 RVA: 0x00015A20 File Offset: 0x00013C20
		// (remove) Token: 0x060005B7 RID: 1463 RVA: 0x00015A58 File Offset: 0x00013C58
		public event EventHandler<EventArgs> WindowBorderChanged = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060005B8 RID: 1464 RVA: 0x00015A90 File Offset: 0x00013C90
		// (remove) Token: 0x060005B9 RID: 1465 RVA: 0x00015AC8 File Offset: 0x00013CC8
		public event EventHandler<EventArgs> WindowStateChanged = delegate(object param0, EventArgs param1)
		{
		};

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060005BA RID: 1466 RVA: 0x00015B00 File Offset: 0x00013D00
		// (remove) Token: 0x060005BB RID: 1467 RVA: 0x00015B38 File Offset: 0x00013D38
		public event EventHandler<MouseButtonEventArgs> MouseDown = delegate(object param0, MouseButtonEventArgs param1)
		{
		};

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060005BC RID: 1468 RVA: 0x00015B70 File Offset: 0x00013D70
		// (remove) Token: 0x060005BD RID: 1469 RVA: 0x00015BA8 File Offset: 0x00013DA8
		public event EventHandler<MouseButtonEventArgs> MouseUp = delegate(object param0, MouseButtonEventArgs param1)
		{
		};

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060005BE RID: 1470 RVA: 0x00015BE0 File Offset: 0x00013DE0
		// (remove) Token: 0x060005BF RID: 1471 RVA: 0x00015C18 File Offset: 0x00013E18
		public event EventHandler<MouseMoveEventArgs> MouseMove = delegate(object param0, MouseMoveEventArgs param1)
		{
		};

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060005C0 RID: 1472 RVA: 0x00015C50 File Offset: 0x00013E50
		// (remove) Token: 0x060005C1 RID: 1473 RVA: 0x00015C88 File Offset: 0x00013E88
		public event EventHandler<MouseWheelEventArgs> MouseWheel = delegate(object param0, MouseWheelEventArgs param1)
		{
		};

		// Token: 0x060005C2 RID: 1474 RVA: 0x00015CC0 File Offset: 0x00013EC0
		public virtual void Dispose()
		{
			if (!this.IsDisposed)
			{
				if ((this.options & GameWindowFlags.Fullscreen) != GameWindowFlags.Default && this.device != null)
				{
					this.device.RestoreResolution();
				}
				this.implementation.Dispose();
				GC.SuppressFinalize(this);
				this.IsDisposed = true;
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00015D00 File Offset: 0x00013F00
		protected void EnsureUndisposed()
		{
			if (this.IsDisposed)
			{
				throw new ObjectDisposedException(base.GetType().Name);
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00015D1C File Offset: 0x00013F1C
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x00015D24 File Offset: 0x00013F24
		protected bool IsDisposed
		{
			get
			{
				return this.disposed;
			}
			set
			{
				this.disposed = value;
			}
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00015D30 File Offset: 0x00013F30
		protected virtual void OnClosed(EventArgs e)
		{
			this.Closed(this, e);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00015D40 File Offset: 0x00013F40
		protected virtual void OnClosing(CancelEventArgs e)
		{
			this.Closing(this, e);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00015D50 File Offset: 0x00013F50
		protected virtual void OnDisposed(EventArgs e)
		{
			this.Disposed(this, e);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00015D60 File Offset: 0x00013F60
		protected virtual void OnFocusedChanged(EventArgs e)
		{
			if (!this.Focused)
			{
				this.previous_cursor_visible = this.CursorVisible;
				this.CursorVisible = true;
			}
			else if (!this.previous_cursor_visible)
			{
				this.previous_cursor_visible = true;
				this.CursorVisible = false;
			}
			this.FocusedChanged(this, e);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00015DB0 File Offset: 0x00013FB0
		protected virtual void OnIconChanged(EventArgs e)
		{
			this.IconChanged(this, e);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00015DC0 File Offset: 0x00013FC0
		protected virtual void OnKeyDown(KeyboardKeyEventArgs e)
		{
			this.KeyDown(this, e);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00015DD0 File Offset: 0x00013FD0
		protected virtual void OnKeyPress(KeyPressEventArgs e)
		{
			this.KeyPress(this, e);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00015DE0 File Offset: 0x00013FE0
		protected virtual void OnKeyUp(KeyboardKeyEventArgs e)
		{
			this.KeyUp(this, e);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00015DF0 File Offset: 0x00013FF0
		protected virtual void OnMove(EventArgs e)
		{
			this.Move(this, e);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00015E00 File Offset: 0x00014000
		protected virtual void OnMouseEnter(EventArgs e)
		{
			this.MouseEnter(this, e);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00015E10 File Offset: 0x00014010
		protected virtual void OnMouseLeave(EventArgs e)
		{
			this.MouseLeave(this, e);
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00015E20 File Offset: 0x00014020
		protected virtual void OnMouseDown(MouseButtonEventArgs e)
		{
			this.MouseDown(this, e);
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00015E30 File Offset: 0x00014030
		protected virtual void OnMouseUp(MouseButtonEventArgs e)
		{
			this.MouseUp(this, e);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00015E40 File Offset: 0x00014040
		protected virtual void OnMouseMove(MouseMoveEventArgs e)
		{
			this.MouseMove(this, e);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00015E50 File Offset: 0x00014050
		protected virtual void OnMouseWheel(MouseWheelEventArgs e)
		{
			this.MouseWheel(this, e);
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00015E60 File Offset: 0x00014060
		protected virtual void OnResize(EventArgs e)
		{
			this.Resize(this, e);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00015E70 File Offset: 0x00014070
		protected virtual void OnTitleChanged(EventArgs e)
		{
			this.TitleChanged(this, e);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00015E80 File Offset: 0x00014080
		protected virtual void OnVisibleChanged(EventArgs e)
		{
			this.VisibleChanged(this, e);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00015E90 File Offset: 0x00014090
		protected virtual void OnWindowBorderChanged(EventArgs e)
		{
			this.WindowBorderChanged(this, e);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00015EA0 File Offset: 0x000140A0
		protected virtual void OnWindowStateChanged(EventArgs e)
		{
			this.WindowStateChanged(this, e);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00015EB0 File Offset: 0x000140B0
		protected void ProcessEvents(bool retainEvents)
		{
			this.EnsureUndisposed();
			if (!retainEvents && !this.events)
			{
				this.Events = true;
			}
			this.implementation.ProcessEvents();
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00015ED8 File Offset: 0x000140D8
		private void OnClosedInternal(object sender, EventArgs e)
		{
			this.OnClosed(e);
			this.Events = false;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00015EE8 File Offset: 0x000140E8
		private void OnClosingInternal(object sender, CancelEventArgs e)
		{
			this.OnClosing(e);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00015EF4 File Offset: 0x000140F4
		private void OnDisposedInternal(object sender, EventArgs e)
		{
			this.OnDisposed(e);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00015F00 File Offset: 0x00014100
		private void OnFocusedChangedInternal(object sender, EventArgs e)
		{
			this.OnFocusedChanged(e);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00015F0C File Offset: 0x0001410C
		private void OnIconChangedInternal(object sender, EventArgs e)
		{
			this.OnIconChanged(e);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00015F18 File Offset: 0x00014118
		private void OnKeyDownInternal(object sender, KeyboardKeyEventArgs e)
		{
			this.OnKeyDown(e);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00015F24 File Offset: 0x00014124
		private void OnKeyPressInternal(object sender, KeyPressEventArgs e)
		{
			this.OnKeyPress(e);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00015F30 File Offset: 0x00014130
		private void OnKeyUpInternal(object sender, KeyboardKeyEventArgs e)
		{
			this.OnKeyUp(e);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00015F3C File Offset: 0x0001413C
		private void OnMouseEnterInternal(object sender, EventArgs e)
		{
			this.OnMouseEnter(e);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00015F48 File Offset: 0x00014148
		private void OnMouseLeaveInternal(object sender, EventArgs e)
		{
			this.OnMouseLeave(e);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00015F54 File Offset: 0x00014154
		private void OnMouseDownInternal(object sender, MouseButtonEventArgs e)
		{
			this.OnMouseDown(e);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00015F60 File Offset: 0x00014160
		private void OnMouseUpInternal(object sender, MouseButtonEventArgs e)
		{
			this.OnMouseUp(e);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00015F6C File Offset: 0x0001416C
		private void OnMouseMoveInternal(object sender, MouseMoveEventArgs e)
		{
			this.OnMouseMove(e);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00015F78 File Offset: 0x00014178
		private void OnMouseWheelInternal(object sender, MouseWheelEventArgs e)
		{
			this.OnMouseWheel(e);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00015F84 File Offset: 0x00014184
		private void OnMoveInternal(object sender, EventArgs e)
		{
			this.OnMove(e);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00015F90 File Offset: 0x00014190
		private void OnResizeInternal(object sender, EventArgs e)
		{
			this.OnResize(e);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00015F9C File Offset: 0x0001419C
		private void OnTitleChangedInternal(object sender, EventArgs e)
		{
			this.OnTitleChanged(e);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00015FA8 File Offset: 0x000141A8
		private void OnVisibleChangedInternal(object sender, EventArgs e)
		{
			this.OnVisibleChanged(e);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00015FB4 File Offset: 0x000141B4
		private void OnWindowBorderChangedInternal(object sender, EventArgs e)
		{
			this.OnWindowBorderChanged(e);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00015FC0 File Offset: 0x000141C0
		private void OnWindowStateChangedInternal(object sender, EventArgs e)
		{
			this.OnWindowStateChanged(e);
		}

		// Token: 0x17000134 RID: 308
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x00015FCC File Offset: 0x000141CC
		private bool Events
		{
			set
			{
				if (value)
				{
					if (this.events)
					{
						throw new InvalidOperationException("Event propagation is already enabled.");
					}
					this.implementation.Closed += this.OnClosedInternal;
					this.implementation.Closing += this.OnClosingInternal;
					this.implementation.Disposed += this.OnDisposedInternal;
					this.implementation.FocusedChanged += this.OnFocusedChangedInternal;
					this.implementation.IconChanged += this.OnIconChangedInternal;
					this.implementation.KeyDown += this.OnKeyDownInternal;
					this.implementation.KeyPress += this.OnKeyPressInternal;
					this.implementation.KeyUp += this.OnKeyUpInternal;
					this.implementation.MouseEnter += this.OnMouseEnterInternal;
					this.implementation.MouseLeave += this.OnMouseLeaveInternal;
					this.implementation.MouseDown += this.OnMouseDownInternal;
					this.implementation.MouseUp += this.OnMouseUpInternal;
					this.implementation.MouseMove += this.OnMouseMoveInternal;
					this.implementation.MouseWheel += this.OnMouseWheelInternal;
					this.implementation.Move += this.OnMoveInternal;
					this.implementation.Resize += this.OnResizeInternal;
					this.implementation.TitleChanged += this.OnTitleChangedInternal;
					this.implementation.VisibleChanged += this.OnVisibleChangedInternal;
					this.implementation.WindowBorderChanged += this.OnWindowBorderChangedInternal;
					this.implementation.WindowStateChanged += this.OnWindowStateChangedInternal;
					this.events = true;
					return;
				}
				else
				{
					if (this.events)
					{
						this.implementation.Closed -= this.OnClosedInternal;
						this.implementation.Closing -= this.OnClosingInternal;
						this.implementation.Disposed -= this.OnDisposedInternal;
						this.implementation.FocusedChanged -= this.OnFocusedChangedInternal;
						this.implementation.IconChanged -= this.OnIconChangedInternal;
						this.implementation.KeyDown -= this.OnKeyDownInternal;
						this.implementation.KeyPress -= this.OnKeyPressInternal;
						this.implementation.KeyUp -= this.OnKeyUpInternal;
						this.implementation.MouseEnter -= this.OnMouseEnterInternal;
						this.implementation.MouseLeave -= this.OnMouseLeaveInternal;
						this.implementation.MouseDown -= this.OnMouseDownInternal;
						this.implementation.MouseUp -= this.OnMouseUpInternal;
						this.implementation.MouseMove -= this.OnMouseMoveInternal;
						this.implementation.MouseWheel -= this.OnMouseWheelInternal;
						this.implementation.Move -= this.OnMoveInternal;
						this.implementation.Resize -= this.OnResizeInternal;
						this.implementation.TitleChanged -= this.OnTitleChangedInternal;
						this.implementation.VisibleChanged -= this.OnVisibleChangedInternal;
						this.implementation.WindowBorderChanged -= this.OnWindowBorderChangedInternal;
						this.implementation.WindowStateChanged -= this.OnWindowStateChangedInternal;
						this.events = false;
						return;
					}
					throw new InvalidOperationException("Event propagation is already disabled.");
				}
			}
		}

		// Token: 0x04000159 RID: 345
		private readonly GameWindowFlags options;

		// Token: 0x0400015A RID: 346
		private readonly DisplayDevice device;

		// Token: 0x0400015B RID: 347
		private readonly INativeWindow implementation;

		// Token: 0x0400015C RID: 348
		private bool disposed;

		// Token: 0x0400015D RID: 349
		private bool events;

		// Token: 0x0400015E RID: 350
		private bool cursor_visible = true;

		// Token: 0x0400015F RID: 351
		private bool previous_cursor_visible = true;
	}
}
