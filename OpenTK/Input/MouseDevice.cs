using System;
using System.Drawing;

namespace OpenTK.Input
{
	// Token: 0x02000513 RID: 1299
	public sealed class MouseDevice : IInputDevice
	{
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06003D33 RID: 15667 RVA: 0x000A10CC File Offset: 0x0009F2CC
		// (set) Token: 0x06003D34 RID: 15668 RVA: 0x000A10D4 File Offset: 0x0009F2D4
		public string Description
		{
			get
			{
				return this.description;
			}
			internal set
			{
				this.description = value;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06003D35 RID: 15669 RVA: 0x000A10E0 File Offset: 0x0009F2E0
		public InputDeviceType DeviceType
		{
			get
			{
				return InputDeviceType.Mouse;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06003D36 RID: 15670 RVA: 0x000A10E4 File Offset: 0x0009F2E4
		// (set) Token: 0x06003D37 RID: 15671 RVA: 0x000A10EC File Offset: 0x0009F2EC
		public int NumberOfButtons
		{
			get
			{
				return this.numButtons;
			}
			internal set
			{
				this.numButtons = value;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06003D38 RID: 15672 RVA: 0x000A10F8 File Offset: 0x0009F2F8
		// (set) Token: 0x06003D39 RID: 15673 RVA: 0x000A1100 File Offset: 0x0009F300
		public int NumberOfWheels
		{
			get
			{
				return this.numWheels;
			}
			internal set
			{
				this.numWheels = value;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06003D3A RID: 15674 RVA: 0x000A110C File Offset: 0x0009F30C
		// (set) Token: 0x06003D3B RID: 15675 RVA: 0x000A1114 File Offset: 0x0009F314
		public IntPtr DeviceID
		{
			get
			{
				return this.id;
			}
			internal set
			{
				this.id = value;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06003D3C RID: 15676 RVA: 0x000A1120 File Offset: 0x0009F320
		public int Wheel
		{
			get
			{
				return this.state.Wheel;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06003D3D RID: 15677 RVA: 0x000A1130 File Offset: 0x0009F330
		public float WheelPrecise
		{
			get
			{
				return this.state.WheelPrecise;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06003D3E RID: 15678 RVA: 0x000A1140 File Offset: 0x0009F340
		public int X
		{
			get
			{
				return this.state.X;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06003D3F RID: 15679 RVA: 0x000A1150 File Offset: 0x0009F350
		public int Y
		{
			get
			{
				return this.state.Y;
			}
		}

		// Token: 0x1700027D RID: 637
		public bool this[MouseButton button]
		{
			get
			{
				return this.state[button];
			}
			internal set
			{
				this.state[button] = value;
			}
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x000A1180 File Offset: 0x0009F380
		internal void HandleMouseDown(object sender, MouseButtonEventArgs e)
		{
			this.state = e.Mouse;
			this.ButtonDown(this, e);
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x000A119C File Offset: 0x0009F39C
		internal void HandleMouseUp(object sender, MouseButtonEventArgs e)
		{
			this.state = e.Mouse;
			this.ButtonUp(this, e);
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x000A11B8 File Offset: 0x0009F3B8
		internal void HandleMouseMove(object sender, MouseMoveEventArgs e)
		{
			this.state = e.Mouse;
			this.Move(this, e);
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x000A11D4 File Offset: 0x0009F3D4
		internal void HandleMouseWheel(object sender, MouseWheelEventArgs e)
		{
			this.state = e.Mouse;
			this.WheelChanged(this, e);
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06003D46 RID: 15686 RVA: 0x000A11F0 File Offset: 0x0009F3F0
		// (remove) Token: 0x06003D47 RID: 15687 RVA: 0x000A1228 File Offset: 0x0009F428
		public event EventHandler<MouseMoveEventArgs> Move = delegate(object param0, MouseMoveEventArgs param1)
		{
		};

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06003D48 RID: 15688 RVA: 0x000A1260 File Offset: 0x0009F460
		// (remove) Token: 0x06003D49 RID: 15689 RVA: 0x000A1298 File Offset: 0x0009F498
		public event EventHandler<MouseButtonEventArgs> ButtonDown = delegate(object param0, MouseButtonEventArgs param1)
		{
		};

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06003D4A RID: 15690 RVA: 0x000A12D0 File Offset: 0x0009F4D0
		// (remove) Token: 0x06003D4B RID: 15691 RVA: 0x000A1308 File Offset: 0x0009F508
		public event EventHandler<MouseButtonEventArgs> ButtonUp = delegate(object param0, MouseButtonEventArgs param1)
		{
		};

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06003D4C RID: 15692 RVA: 0x000A1340 File Offset: 0x0009F540
		// (remove) Token: 0x06003D4D RID: 15693 RVA: 0x000A1378 File Offset: 0x0009F578
		public event EventHandler<MouseWheelEventArgs> WheelChanged = delegate(object param0, MouseWheelEventArgs param1)
		{
		};

		// Token: 0x06003D4E RID: 15694 RVA: 0x000A13B0 File Offset: 0x0009F5B0
		public override int GetHashCode()
		{
			return this.numButtons ^ this.numWheels ^ this.id.GetHashCode() ^ this.description.GetHashCode();
		}

		// Token: 0x06003D4F RID: 15695 RVA: 0x000A13E0 File Offset: 0x0009F5E0
		public override string ToString()
		{
			return string.Format("ID: {0} ({1}). Buttons: {2}, Wheels: {3}", new object[]
			{
				this.DeviceID,
				this.Description,
				this.NumberOfButtons,
				this.NumberOfWheels
			});
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06003D50 RID: 15696 RVA: 0x000A1434 File Offset: 0x0009F634
		[Obsolete("WheelDelta is only defined for a single WheelChanged event.  Use the OpenTK.Input.MouseWheelEventArgs::Delta property with the OpenTK.Input.MouseDevice::WheelChanged event.", false)]
		public int WheelDelta
		{
			get
			{
				int result = (int)Math.Round((double)(this.state.WheelPrecise - (float)this.wheel_last_accessed), MidpointRounding.AwayFromZero);
				this.wheel_last_accessed = this.state.Wheel;
				return result;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06003D51 RID: 15697 RVA: 0x000A1470 File Offset: 0x0009F670
		[Obsolete("XDelta is only defined for a single Move event.  Use the OpenTK.Input.MouseMoveEventArgs::Delta property with the OpenTK.Input.MouseDevice::Move event.", false)]
		public int XDelta
		{
			get
			{
				int result = this.state.X - this.pos_last_accessed.X;
				this.pos_last_accessed.X = this.state.X;
				return result;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06003D52 RID: 15698 RVA: 0x000A14AC File Offset: 0x0009F6AC
		[Obsolete("YDelta is only defined for a single Move event.  Use the OpenTK.Input.MouseMoveEventArgs::Delta property with the OpenTK.Input.MouseDevice::Move event.", false)]
		public int YDelta
		{
			get
			{
				int result = this.state.Y - this.pos_last_accessed.Y;
				this.pos_last_accessed.Y = this.state.Y;
				return result;
			}
		}

		// Token: 0x04004CF9 RID: 19705
		private string description;

		// Token: 0x04004CFA RID: 19706
		private IntPtr id;

		// Token: 0x04004CFB RID: 19707
		private int numButtons;

		// Token: 0x04004CFC RID: 19708
		private int numWheels;

		// Token: 0x04004CFD RID: 19709
		private MouseState state;

		// Token: 0x04004CFE RID: 19710
		private int wheel_last_accessed;

		// Token: 0x04004CFF RID: 19711
		private Point pos_last_accessed = default(Point);
	}
}
