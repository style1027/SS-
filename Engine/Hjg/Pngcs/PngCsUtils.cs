using System;

namespace Hjg.Pngcs
{
	// Token: 0x02000023 RID: 35
	internal class PngCsUtils
	{
		// Token: 0x060001A1 RID: 417 RVA: 0x0000B8CC File Offset: 0x00009ACC
		internal static bool arraysEqual4(byte[] ar1, byte[] ar2)
		{
			bool flag = ar1[0] == ar2[0] && ar1[1] == ar2[1] && ar1[2] == ar2[2];
			return flag && ar1[3] == ar2[3];
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000B90C File Offset: 0x00009B0C
		internal static bool arraysEqual(byte[] a1, byte[] a2)
		{
			bool flag = a1.Length != a2.Length;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				for (int i = 0; i < a1.Length; i++)
				{
					bool flag2 = a1[i] != a2[i];
					if (flag2)
					{
						return false;
					}
				}
				result = true;
			}
			return result;
		}
	}
}
