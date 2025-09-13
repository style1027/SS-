using System;
using OpenTK.Input;
using OpenTK.Platform.Linux;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000B5E RID: 2910
	internal class X11Input : IInputDriver2, IDisposable
	{
		// Token: 0x06005B39 RID: 23353 RVA: 0x000F6CB8 File Offset: 0x000F4EB8
		internal X11Input()
		{
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06005B3A RID: 23354 RVA: 0x000F6CEC File Offset: 0x000F4EEC
		public IMouseDriver2 MouseDriver
		{
			get
			{
				return this.mouse;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06005B3B RID: 23355 RVA: 0x000F6CF4 File Offset: 0x000F4EF4
		public IKeyboardDriver2 KeyboardDriver
		{
			get
			{
				return this.keyboard;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06005B3C RID: 23356 RVA: 0x000F6CFC File Offset: 0x000F4EFC
		public IGamePadDriver GamePadDriver
		{
			get
			{
				return this.gamepad;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06005B3D RID: 23357 RVA: 0x000F6D04 File Offset: 0x000F4F04
		public IJoystickDriver2 JoystickDriver
		{
			get
			{
				return this.joystick;
			}
		}

		// Token: 0x06005B3E RID: 23358 RVA: 0x000F6D0C File Offset: 0x000F4F0C
		public void Dispose()
		{
			this.joystick.Dispose();
		}

		// Token: 0x0400B7C6 RID: 47046
		private readonly X11Mouse mouse = new X11Mouse();

		// Token: 0x0400B7C7 RID: 47047
		private readonly X11Keyboard keyboard = new X11Keyboard();

		// Token: 0x0400B7C8 RID: 47048
		private readonly LinuxJoystick joystick = new LinuxJoystick();

		// Token: 0x0400B7C9 RID: 47049
		private readonly IGamePadDriver gamepad = new MappedGamePadDriver();
	}
}
