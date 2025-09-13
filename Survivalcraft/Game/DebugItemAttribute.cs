using System;
using System.Diagnostics;

namespace Game
{
	// Token: 0x0200029F RID: 671
	[Conditional("DEBUG")]
	public class DebugItemAttribute : Attribute
	{
		// Token: 0x04001001 RID: 4097
		public int Precision = 3;

		// Token: 0x04001002 RID: 4098
		public string Unit;
	}
}
