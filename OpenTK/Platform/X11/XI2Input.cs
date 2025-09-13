using System;
using OpenTK.Input;
using OpenTK.Platform.Linux;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000B5F RID: 2911
	internal class XI2Input : IInputDriver2, IDisposable
	{
		// Token: 0x06005B3F RID: 23359 RVA: 0x000F6D1C File Offset: 0x000F4F1C
		internal XI2Input()
		{
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06005B40 RID: 23360 RVA: 0x000F6D48 File Offset: 0x000F4F48
		public IMouseDriver2 MouseDriver
		{
			get
			{
				return this.mouse_keyboard;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06005B41 RID: 23361 RVA: 0x000F6D50 File Offset: 0x000F4F50
		public IKeyboardDriver2 KeyboardDriver
		{
			get
			{
				return this.mouse_keyboard;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06005B42 RID: 23362 RVA: 0x000F6D58 File Offset: 0x000F4F58
		public IGamePadDriver GamePadDriver
		{
			get
			{
				return this.gamepad;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06005B43 RID: 23363 RVA: 0x000F6D60 File Offset: 0x000F4F60
		public IJoystickDriver2 JoystickDriver
		{
			get
			{
				return this.joystick;
			}
		}

		// Token: 0x06005B44 RID: 23364 RVA: 0x000F6D68 File Offset: 0x000F4F68
		public void Dispose()
		{
			this.mouse_keyboard.Dispose();
			this.joystick.Dispose();
		}

		// Token: 0x0400B7CA RID: 47050
		private readonly XI2MouseKeyboard mouse_keyboard = new XI2MouseKeyboard();

		// Token: 0x0400B7CB RID: 47051
		private readonly LinuxJoystick joystick = new LinuxJoystick();

		// Token: 0x0400B7CC RID: 47052
		private readonly IGamePadDriver gamepad = new MappedGamePadDriver();
	}
}
