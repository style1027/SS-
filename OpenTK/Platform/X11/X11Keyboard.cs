using System;
using OpenTK.Input;

namespace OpenTK.Platform.X11
{
	// Token: 0x0200058C RID: 1420
	internal sealed class X11Keyboard : IKeyboardDriver2
	{
		// Token: 0x060045A4 RID: 17828 RVA: 0x000BEE84 File Offset: 0x000BD084
		public X11Keyboard()
		{
			this.state.IsConnected = true;
			IntPtr defaultDisplay = API.DefaultDisplay;
			using (new XLock(defaultDisplay))
			{
				int num = 0;
				int num2 = 0;
				API.DisplayKeycodes(defaultDisplay, ref num, ref num2);
				IntPtr keyboardMapping = API.GetKeyboardMapping(defaultDisplay, (byte)num, num2 - num + 1, ref this.KeysymsPerKeycode);
				Functions.XFree(keyboardMapping);
				if (Xkb.IsSupported(defaultDisplay))
				{
					bool flag;
					Xkb.SetDetectableAutoRepeat(defaultDisplay, true, out flag);
					this.KeyMap = new X11KeyMap(defaultDisplay);
				}
			}
		}

		// Token: 0x060045A5 RID: 17829 RVA: 0x000BEF34 File Offset: 0x000BD134
		public KeyboardState GetState()
		{
			this.ProcessEvents();
			return this.state;
		}

		// Token: 0x060045A6 RID: 17830 RVA: 0x000BEF44 File Offset: 0x000BD144
		public KeyboardState GetState(int index)
		{
			this.ProcessEvents();
			if (index == 0)
			{
				return this.state;
			}
			return default(KeyboardState);
		}

		// Token: 0x060045A7 RID: 17831 RVA: 0x000BEF6C File Offset: 0x000BD16C
		public string GetDeviceName(int index)
		{
			if (index == 0)
			{
				return X11Keyboard.name;
			}
			return string.Empty;
		}

		// Token: 0x060045A8 RID: 17832 RVA: 0x000BEF7C File Offset: 0x000BD17C
		private void ProcessEvents()
		{
			IntPtr defaultDisplay = API.DefaultDisplay;
			using (new XLock(defaultDisplay))
			{
				Functions.XQueryKeymap(defaultDisplay, this.keys);
				for (int i = 0; i < 256; i++)
				{
					bool value = (this.keys[i >> 3] >> (i & 7) & 1) != 0;
					Key key;
					if (this.KeyMap.TranslateKey(i, out key))
					{
						this.state[key] = value;
					}
				}
			}
		}

		// Token: 0x04005095 RID: 20629
		private static readonly string name = "Core X11 keyboard";

		// Token: 0x04005096 RID: 20630
		private readonly byte[] keys = new byte[32];

		// Token: 0x04005097 RID: 20631
		private readonly int KeysymsPerKeycode;

		// Token: 0x04005098 RID: 20632
		private readonly X11KeyMap KeyMap;

		// Token: 0x04005099 RID: 20633
		private KeyboardState state = default(KeyboardState);
	}
}
