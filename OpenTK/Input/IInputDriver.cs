using System;

namespace OpenTK.Input
{
	// Token: 0x02000518 RID: 1304
	[Obsolete("This interface has been replaced by OpenTK.Input.Keyboard, Mouse, Joystick and GamePad.")]
	public interface IInputDriver : IKeyboardDriver, IMouseDriver, IJoystickDriver, IDisposable
	{
		// Token: 0x06003D5B RID: 15707
		void Poll();
	}
}
