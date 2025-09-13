using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B63 RID: 2915
	internal struct NSFloat
	{
		// Token: 0x06005B62 RID: 23394 RVA: 0x000F7D94 File Offset: 0x000F5F94
		public unsafe static implicit operator NSFloat(float v)
		{
			NSFloat result;
			if (IntPtr.Size == 4)
			{
				result.value = *(IntPtr*)(&v);
			}
			else
			{
				double num = (double)v;
				result.value = *(IntPtr*)(&num);
			}
			return result;
		}

		// Token: 0x06005B63 RID: 23395 RVA: 0x000F7DD0 File Offset: 0x000F5FD0
		public unsafe static implicit operator NSFloat(double v)
		{
			NSFloat result;
			if (IntPtr.Size == 4)
			{
				float num = (float)v;
				result.value = *(IntPtr*)(&num);
			}
			else
			{
				result.value = *(IntPtr*)(&v);
			}
			return result;
		}

		// Token: 0x06005B64 RID: 23396 RVA: 0x000F7E0C File Offset: 0x000F600C
		public unsafe static implicit operator float(NSFloat f)
		{
			if (IntPtr.Size == 4)
			{
				return *(float*)(&f.value);
			}
			return (float)(*(double*)(&f.value));
		}

		// Token: 0x06005B65 RID: 23397 RVA: 0x000F7E2C File Offset: 0x000F602C
		public unsafe static implicit operator double(NSFloat f)
		{
			if (IntPtr.Size == 4)
			{
				return (double)(*(float*)(&f.value));
			}
			return (double)(*(float*)(&f.value));
		}

		// Token: 0x0400B7E9 RID: 47081
		private IntPtr value;
	}
}
