using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000B50 RID: 2896
	internal class Xkb
	{
		// Token: 0x06005B22 RID: 23330
		[DllImport("libX11", EntryPoint = "XkbFreeKeyboard")]
		internal unsafe static extern void FreeKeyboard(XkbDesc* descr, int which, bool free);

		// Token: 0x06005B23 RID: 23331
		[DllImport("libX11", EntryPoint = "XkbAllocKeyboard")]
		internal unsafe static extern XkbDesc* AllocKeyboard(IntPtr display);

		// Token: 0x06005B24 RID: 23332
		[DllImport("libX11", EntryPoint = "XkbGetKeyboard")]
		internal static extern IntPtr GetKeyboard(IntPtr display, XkbKeyboardMask which, int device_id);

		// Token: 0x06005B25 RID: 23333
		[DllImport("libX11", EntryPoint = "XkbGetMap")]
		internal static extern IntPtr GetMap(IntPtr display, XkbKeyboardMask which, int device_spec);

		// Token: 0x06005B26 RID: 23334
		[DllImport("libX11", EntryPoint = "XkbGetNames")]
		internal unsafe static extern IntPtr GetNames(IntPtr display, XkbNamesMask which, XkbDesc* xkb);

		// Token: 0x06005B27 RID: 23335
		[DllImport("libX11", EntryPoint = "XkbKeycodeToKeysym")]
		internal static extern XKey KeycodeToKeysym(IntPtr display, int keycode, int group, int level);

		// Token: 0x06005B28 RID: 23336
		[DllImport("libX11", EntryPoint = "XkbQueryExtension")]
		internal static extern bool QueryExtension(IntPtr display, out int opcode_rtrn, out int event_rtrn, out int error_rtrn, ref int major_in_out, ref int minor_in_out);

		// Token: 0x06005B29 RID: 23337
		[DllImport("libX11", EntryPoint = "XkbSetDetectableAutoRepeat")]
		internal static extern bool SetDetectableAutoRepeat(IntPtr display, bool detectable, out bool supported);

		// Token: 0x06005B2A RID: 23338 RVA: 0x000F6B0C File Offset: 0x000F4D0C
		internal static bool IsSupported(IntPtr display)
		{
			int num = 1;
			int num2 = 0;
			int num3;
			int num4;
			int num5;
			return Xkb.QueryExtension(display, out num3, out num4, out num5, ref num, ref num2);
		}

		// Token: 0x0400B74E RID: 46926
		private const string lib = "libX11";

		// Token: 0x0400B74F RID: 46927
		internal const int KeyNameLength = 4;

		// Token: 0x0400B750 RID: 46928
		internal const int NumModifiers = 8;

		// Token: 0x0400B751 RID: 46929
		internal const int NumVirtualMods = 16;

		// Token: 0x0400B752 RID: 46930
		internal const int NumIndicators = 32;

		// Token: 0x0400B753 RID: 46931
		internal const int NumKbdGroups = 4;

		// Token: 0x0400B754 RID: 46932
		internal const int UseCoreKeyboard = 256;
	}
}
