using System;

namespace OpenTK.Input
{
	// Token: 0x0200051D RID: 1309
	public abstract class JoystickDevice : IInputDevice
	{
		// Token: 0x06003D8B RID: 15755 RVA: 0x000A1AF0 File Offset: 0x0009FCF0
		internal JoystickDevice(int id, int axes, int buttons)
		{
			if (axes < 0)
			{
				throw new ArgumentOutOfRangeException("axes");
			}
			if (buttons < 0)
			{
				throw new ArgumentOutOfRangeException("buttons");
			}
			this.Id = id;
			this.axis_collection = new JoystickAxisCollection(axes);
			this.button_collection = new JoystickButtonCollection(buttons);
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06003D8C RID: 15756 RVA: 0x000A1BCC File Offset: 0x0009FDCC
		public JoystickAxisCollection Axis
		{
			get
			{
				return this.axis_collection;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06003D8D RID: 15757 RVA: 0x000A1BD4 File Offset: 0x0009FDD4
		public JoystickButtonCollection Button
		{
			get
			{
				return this.button_collection;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06003D8E RID: 15758 RVA: 0x000A1BDC File Offset: 0x0009FDDC
		// (set) Token: 0x06003D8F RID: 15759 RVA: 0x000A1BE4 File Offset: 0x0009FDE4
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

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06003D90 RID: 15760 RVA: 0x000A1BF0 File Offset: 0x0009FDF0
		public InputDeviceType DeviceType
		{
			get
			{
				return InputDeviceType.Hid;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06003D91 RID: 15761 RVA: 0x000A1BF4 File Offset: 0x0009FDF4
		// (set) Token: 0x06003D92 RID: 15762 RVA: 0x000A1BFC File Offset: 0x0009FDFC
		internal int Id
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		// Token: 0x06003D93 RID: 15763 RVA: 0x000A1C08 File Offset: 0x0009FE08
		internal void SetAxis(JoystickAxis axis, float value)
		{
			if (axis < (JoystickAxis)this.axis_collection.Count)
			{
				this.move_args.Axis = axis;
				this.move_args.Delta = this.move_args.Value - value;
				JoystickAxisCollection joystickAxisCollection = this.axis_collection;
				this.move_args.Value = value;
				joystickAxisCollection[axis] = value;
				this.Move(this, this.move_args);
			}
		}

		// Token: 0x06003D94 RID: 15764 RVA: 0x000A1C74 File Offset: 0x0009FE74
		internal void SetButton(JoystickButton button, bool value)
		{
			if (button < (JoystickButton)this.button_collection.Count && this.button_collection[button] != value)
			{
				this.button_args.Button = button;
				JoystickButtonCollection joystickButtonCollection = this.button_collection;
				this.button_args.Pressed = value;
				joystickButtonCollection[button] = value;
				if (value)
				{
					this.ButtonDown(this, this.button_args);
					return;
				}
				this.ButtonUp(this, this.button_args);
			}
		}

		// Token: 0x04004DBA RID: 19898
		private int id;

		// Token: 0x04004DBB RID: 19899
		private string description;

		// Token: 0x04004DBC RID: 19900
		private JoystickAxisCollection axis_collection;

		// Token: 0x04004DBD RID: 19901
		private JoystickButtonCollection button_collection;

		// Token: 0x04004DBE RID: 19902
		private JoystickMoveEventArgs move_args = new JoystickMoveEventArgs(JoystickAxis.Axis0, 0f, 0f);

		// Token: 0x04004DBF RID: 19903
		private JoystickButtonEventArgs button_args = new JoystickButtonEventArgs(JoystickButton.Button0, false);

		// Token: 0x04004DC0 RID: 19904
		public EventHandler<JoystickMoveEventArgs> Move = delegate(object sender, JoystickMoveEventArgs e)
		{
		};

		// Token: 0x04004DC1 RID: 19905
		public EventHandler<JoystickButtonEventArgs> ButtonDown = delegate(object sender, JoystickButtonEventArgs e)
		{
		};

		// Token: 0x04004DC2 RID: 19906
		public EventHandler<JoystickButtonEventArgs> ButtonUp = delegate(object sender, JoystickButtonEventArgs e)
		{
		};
	}
}
