using System;
using OpenTK.Input;

namespace OpenTK.Platform.Windows
{
	// Token: 0x0200007D RID: 125
	internal sealed class WinRawInput : WinInputBase
	{
		// Token: 0x06000794 RID: 1940 RVA: 0x00019B00 File Offset: 0x00017D00
		private unsafe static IntPtr RegisterForDeviceNotifications(WinWindowInfo parent)
		{
			BroadcastDeviceInterface type = default(BroadcastDeviceInterface);
			type.Size = BlittableValueType.StrideOf<BroadcastDeviceInterface>(type);
			type.DeviceType = DeviceBroadcastType.INTERFACE;
			type.ClassGuid = WinRawInput.DeviceInterfaceHid;
			IntPtr intPtr = Functions.RegisterDeviceNotification(parent.Handle, new IntPtr((void*)(&type)), DeviceNotification.WINDOW_HANDLE);
			intPtr == IntPtr.Zero;
			return intPtr;
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00019B58 File Offset: 0x00017D58
		protected override IntPtr WindowProcedure(IntPtr handle, WindowMessage message, IntPtr wParam, IntPtr lParam)
		{
			if (message != WindowMessage.INPUT)
			{
				if (message == WindowMessage.DEVICECHANGE)
				{
					((WinRawKeyboard)this.KeyboardDriver).RefreshDevices();
					((WinRawMouse)this.MouseDriver).RefreshDevices();
					((WinMMJoystick)this.JoystickDriver).RefreshDevices();
				}
			}
			else
			{
				int num = 0;
				Functions.GetRawInputData(lParam, GetRawInputDataEnum.INPUT, IntPtr.Zero, ref num, API.RawInputHeaderSize);
				if (num == Functions.GetRawInputData(lParam, GetRawInputDataEnum.INPUT, out WinRawInput.data, ref num, API.RawInputHeaderSize))
				{
					switch (WinRawInput.data.Header.Type)
					{
					case RawInputDeviceType.MOUSE:
						if (((WinRawMouse)this.MouseDriver).ProcessMouseEvent(WinRawInput.data))
						{
							return IntPtr.Zero;
						}
						break;
					case RawInputDeviceType.KEYBOARD:
						if (((WinRawKeyboard)this.KeyboardDriver).ProcessKeyboardEvent(WinRawInput.data))
						{
							return IntPtr.Zero;
						}
						break;
					}
				}
			}
			return base.WindowProcedure(handle, message, wParam, lParam);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00019C54 File Offset: 0x00017E54
		protected override void CreateDrivers()
		{
			this.keyboard_driver = new WinRawKeyboard(base.Parent.Handle);
			this.mouse_driver = new WinRawMouse(base.Parent.Handle);
			this.joystick_driver = new WinMMJoystick();
			try
			{
				this.gamepad_driver = new XInputJoystick();
			}
			catch (Exception)
			{
				this.gamepad_driver = new MappedGamePadDriver();
			}
			this.DevNotifyHandle = WinRawInput.RegisterForDeviceNotifications(base.Parent);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00019CD4 File Offset: 0x00017ED4
		protected override void Dispose(bool manual)
		{
			if (!this.Disposed)
			{
				Functions.UnregisterDeviceNotification(this.DevNotifyHandle);
				base.Dispose(manual);
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x00019CF4 File Offset: 0x00017EF4
		public static int DeviceCount
		{
			get
			{
				int result = 0;
				Functions.GetRawInputDeviceList(null, ref result, API.RawInputDeviceListSize);
				return result;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x00019D14 File Offset: 0x00017F14
		public override IKeyboardDriver2 KeyboardDriver
		{
			get
			{
				return this.keyboard_driver;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00019D1C File Offset: 0x00017F1C
		public override IMouseDriver2 MouseDriver
		{
			get
			{
				return this.mouse_driver;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00019D24 File Offset: 0x00017F24
		public override IGamePadDriver GamePadDriver
		{
			get
			{
				return this.gamepad_driver;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00019D2C File Offset: 0x00017F2C
		public override IJoystickDriver2 JoystickDriver
		{
			get
			{
				return this.joystick_driver;
			}
		}

		// Token: 0x040002A5 RID: 677
		private static RawInput data = default(RawInput);

		// Token: 0x040002A6 RID: 678
		private WinRawKeyboard keyboard_driver;

		// Token: 0x040002A7 RID: 679
		private WinRawMouse mouse_driver;

		// Token: 0x040002A8 RID: 680
		private IGamePadDriver gamepad_driver;

		// Token: 0x040002A9 RID: 681
		private IJoystickDriver2 joystick_driver;

		// Token: 0x040002AA RID: 682
		private IntPtr DevNotifyHandle;

		// Token: 0x040002AB RID: 683
		private static readonly Guid DeviceInterfaceHid = new Guid("4D1E55B2-F16F-11CF-88CB-001111000030");
	}
}
