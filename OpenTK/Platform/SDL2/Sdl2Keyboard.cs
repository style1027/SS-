using System;
using OpenTK.Input;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005A6 RID: 1446
	internal class Sdl2Keyboard : IKeyboardDriver2
	{
		// Token: 0x06004639 RID: 17977 RVA: 0x000C1B24 File Offset: 0x000BFD24
		public Sdl2Keyboard()
		{
			this.state.IsConnected = true;
		}

		// Token: 0x0600463A RID: 17978 RVA: 0x000C1B38 File Offset: 0x000BFD38
		private void UpdateModifiers()
		{
			Keymod modState = SDL.GetModState();
			this.state[Key.AltLeft] = ((ushort)(modState & Keymod.LALT) != 0);
			this.state[Key.AltRight] = ((ushort)(modState & Keymod.RALT) != 0);
			this.state[Key.ControlLeft] = ((ushort)(modState & Keymod.LCTRL) != 0);
			this.state[Key.ControlRight] = ((ushort)(modState & Keymod.RCTRL) != 0);
			this.state[Key.ShiftLeft] = ((ushort)(modState & Keymod.LSHIFT) != 0);
			this.state[Key.ShiftRight] = ((ushort)(modState & Keymod.RSHIFT) != 0);
			this.state[Key.Menu] = ((ushort)(modState & Keymod.GUI) != 0);
			this.state[Key.CapsLock] = ((ushort)(modState & Keymod.CAPS) != 0);
			this.state[Key.NumLock] = ((ushort)(modState & Keymod.NUM) != 0);
		}

		// Token: 0x0600463B RID: 17979 RVA: 0x000C1C30 File Offset: 0x000BFE30
		internal void ProcessKeyboardEvent(KeyboardEvent e)
		{
			bool value = e.State != State.Released;
			Scancode scancode = e.Keysym.Scancode;
			Key key = Sdl2KeyMap.GetKey(scancode);
			if (key != Key.Unknown)
			{
				this.state[key] = value;
			}
		}

		// Token: 0x0600463C RID: 17980 RVA: 0x000C1C70 File Offset: 0x000BFE70
		public KeyboardState GetState()
		{
			return this.state;
		}

		// Token: 0x0600463D RID: 17981 RVA: 0x000C1C78 File Offset: 0x000BFE78
		public KeyboardState GetState(int index)
		{
			if (index == 0)
			{
				return this.state;
			}
			return default(KeyboardState);
		}

		// Token: 0x0600463E RID: 17982 RVA: 0x000C1C98 File Offset: 0x000BFE98
		public string GetDeviceName(int index)
		{
			return "SDL2 Default Keyboard";
		}

		// Token: 0x0400521F RID: 21023
		private KeyboardState state;
	}
}
