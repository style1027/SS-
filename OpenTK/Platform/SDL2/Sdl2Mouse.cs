using System;
using OpenTK.Input;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005A7 RID: 1447
	internal class Sdl2Mouse : IMouseDriver2
	{
		// Token: 0x0600463F RID: 17983 RVA: 0x000C1CA0 File Offset: 0x000BFEA0
		public Sdl2Mouse()
		{
			this.state.IsConnected = true;
		}

		// Token: 0x06004640 RID: 17984 RVA: 0x000C1CB4 File Offset: 0x000BFEB4
		internal static MouseButton TranslateButton(Button button)
		{
			switch (button)
			{
			case Button.Left:
				return MouseButton.Left;
			case Button.Middle:
				return MouseButton.Middle;
			case Button.Right:
				return MouseButton.Right;
			case Button.X1:
				return MouseButton.Button1;
			case Button.X2:
				return MouseButton.Button2;
			default:
				return MouseButton.Left;
			}
		}

		// Token: 0x06004641 RID: 17985 RVA: 0x000C1CEC File Offset: 0x000BFEEC
		private void SetButtonState(MouseButton button, bool pressed)
		{
			if (pressed)
			{
				this.state.EnableBit((int)button);
				return;
			}
			this.state.DisableBit((int)button);
		}

		// Token: 0x06004642 RID: 17986 RVA: 0x000C1D0C File Offset: 0x000BFF0C
		public void ProcessWheelEvent(MouseWheelEvent wheel)
		{
			this.state.SetScrollRelative((float)wheel.X, (float)wheel.Y);
		}

		// Token: 0x06004643 RID: 17987 RVA: 0x000C1D2C File Offset: 0x000BFF2C
		public void ProcessMouseEvent(MouseMotionEvent motion)
		{
			this.state.X = this.state.X + motion.Xrel;
			this.state.Y = this.state.Y + motion.Yrel;
		}

		// Token: 0x06004644 RID: 17988 RVA: 0x000C1D60 File Offset: 0x000BFF60
		public void ProcessMouseEvent(MouseButtonEvent button)
		{
			bool pressed = button.State == State.Pressed;
			this.SetButtonState(Sdl2Mouse.TranslateButton(button.Button), pressed);
		}

		// Token: 0x06004645 RID: 17989 RVA: 0x000C1D8C File Offset: 0x000BFF8C
		public MouseState GetState()
		{
			return this.state;
		}

		// Token: 0x06004646 RID: 17990 RVA: 0x000C1D94 File Offset: 0x000BFF94
		public MouseState GetState(int index)
		{
			if (index == 0)
			{
				return this.state;
			}
			return default(MouseState);
		}

		// Token: 0x06004647 RID: 17991 RVA: 0x000C1DB4 File Offset: 0x000BFFB4
		public MouseState GetCursorState()
		{
			int x;
			int y;
			ButtonFlags mouseState = SDL.GetMouseState(out x, out y);
			MouseState mouseState2 = default(MouseState);
			mouseState2.SetIsConnected(true);
			mouseState2.X = x;
			mouseState2.Y = y;
			mouseState2.SetScrollAbsolute(this.state.Scroll.X, this.state.Scroll.Y);
			mouseState2[MouseButton.Left] = ((mouseState & ButtonFlags.Left) != (ButtonFlags)0);
			mouseState2[MouseButton.Middle] = ((mouseState & ButtonFlags.Middle) != (ButtonFlags)0);
			mouseState2[MouseButton.Right] = ((mouseState & ButtonFlags.Right) != (ButtonFlags)0);
			mouseState2[MouseButton.Button1] = ((mouseState & ButtonFlags.X1) != (ButtonFlags)0);
			mouseState2[MouseButton.Button2] = ((mouseState & ButtonFlags.X2) != (ButtonFlags)0);
			return this.state;
		}

		// Token: 0x06004648 RID: 17992 RVA: 0x000C1E78 File Offset: 0x000C0078
		public void SetPosition(double x, double y)
		{
			SDL.WarpMouseInWindow(IntPtr.Zero, (int)x, (int)y);
		}

		// Token: 0x04005220 RID: 21024
		private MouseState state;
	}
}
