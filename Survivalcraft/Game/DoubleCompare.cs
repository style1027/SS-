using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x0200013C RID: 316
	public class DoubleCompare : IComparer<double>
	{
		// Token: 0x0600062F RID: 1583 RVA: 0x00023BB8 File Offset: 0x00021DB8
		public int Compare(double x, double y)
		{
			double t = y - x;
			if (t > 0.0)
			{
				return 1;
			}
			if (t != 0.0)
			{
				return -1;
			}
			return 0;
		}
	}
}
