using System;
using System.Collections.Generic;
using OpenTK.Input;

namespace OpenTK.Platform
{
	// Token: 0x02000B2A RID: 2858
	[Obsolete]
	internal class LegacyInputDriver : IInputDriver, IKeyboardDriver, IMouseDriver, IJoystickDriver, IDisposable
	{
		// Token: 0x06005A93 RID: 23187 RVA: 0x000F63AC File Offset: 0x000F45AC
		internal LegacyInputDriver(INativeWindow window)
		{
			if (window == null)
			{
				throw new ArgumentNullException();
			}
			MouseDevice mouseDevice = new MouseDevice();
			mouseDevice.Description = "Standard Mouse";
			mouseDevice.NumberOfButtons = 3;
			mouseDevice.NumberOfWheels = 1;
			this.dummy_mice_list.Add(mouseDevice);
			KeyboardDevice keyboardDevice = new KeyboardDevice();
			keyboardDevice.Description = "Standard Keyboard";
			keyboardDevice.NumberOfKeys = 101;
			keyboardDevice.NumberOfLeds = 3;
			keyboardDevice.NumberOfFunctionKeys = 12;
			this.dummy_keyboard_list.Add(keyboardDevice);
			window.MouseDown += mouseDevice.HandleMouseDown;
			window.MouseUp += mouseDevice.HandleMouseUp;
			window.MouseMove += mouseDevice.HandleMouseMove;
			window.MouseWheel += mouseDevice.HandleMouseWheel;
			window.KeyDown += keyboardDevice.HandleKeyDown;
			window.KeyUp += keyboardDevice.HandleKeyUp;
		}

		// Token: 0x06005A94 RID: 23188 RVA: 0x000F64B8 File Offset: 0x000F46B8
		public void Poll()
		{
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06005A95 RID: 23189 RVA: 0x000F64BC File Offset: 0x000F46BC
		public IList<KeyboardDevice> Keyboard
		{
			get
			{
				return this.dummy_keyboard_list;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06005A96 RID: 23190 RVA: 0x000F64C4 File Offset: 0x000F46C4
		public IList<MouseDevice> Mouse
		{
			get
			{
				return this.dummy_mice_list;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06005A97 RID: 23191 RVA: 0x000F64CC File Offset: 0x000F46CC
		public IList<JoystickDevice> Joysticks
		{
			get
			{
				return this.JoystickDriver.Joysticks;
			}
		}

		// Token: 0x06005A98 RID: 23192 RVA: 0x000F64DC File Offset: 0x000F46DC
		public void Dispose()
		{
		}

		// Token: 0x0400B5B9 RID: 46521
		private List<KeyboardDevice> dummy_keyboard_list = new List<KeyboardDevice>(1);

		// Token: 0x0400B5BA RID: 46522
		private List<MouseDevice> dummy_mice_list = new List<MouseDevice>(1);

		// Token: 0x0400B5BB RID: 46523
		private readonly LegacyJoystickDriver JoystickDriver = new LegacyJoystickDriver();
	}
}
