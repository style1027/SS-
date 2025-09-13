using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005CD RID: 1485
	internal struct JoystickGuid
	{
		// Token: 0x060046E9 RID: 18153 RVA: 0x000C3364 File Offset: 0x000C1564
		public unsafe Guid ToGuid()
		{
			byte[] array = new byte[16];
			fixed (byte* ptr = &this.data.FixedElementField)
			{
				Marshal.Copy(new IntPtr((void*)ptr), array, 0, array.Length);
			}
			return new Guid(array);
		}

		// Token: 0x04005534 RID: 21812
		[FixedBuffer(typeof(byte), 16)]
		private JoystickGuid.<data>e__FixedBuffer3 data;

		// Token: 0x020005CE RID: 1486
		[UnsafeValueType]
		[CompilerGenerated]
		[StructLayout(LayoutKind.Sequential, Size = 16)]
		public struct <data>e__FixedBuffer3
		{
			// Token: 0x04005535 RID: 21813
			public byte FixedElementField;
		}
	}
}
