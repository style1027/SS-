using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B96 RID: 2966
	internal struct Fixed24
	{
		// Token: 0x06005C4A RID: 23626 RVA: 0x000FA04C File Offset: 0x000F824C
		public unsafe static implicit operator double(Fixed24 n)
		{
			long num = 4807592602218004480L + (long)n.Value;
			double num2 = *(double*)(&num);
			return num2 - 26388279066624.0;
		}

		// Token: 0x06005C4B RID: 23627 RVA: 0x000FA07C File Offset: 0x000F827C
		public static implicit operator float(Fixed24 n)
		{
			return (float)n;
		}

		// Token: 0x06005C4C RID: 23628 RVA: 0x000FA088 File Offset: 0x000F8288
		public static explicit operator int(Fixed24 n)
		{
			return n.Value >> 8;
		}

		// Token: 0x0400B907 RID: 47367
		internal readonly int Value;
	}
}
