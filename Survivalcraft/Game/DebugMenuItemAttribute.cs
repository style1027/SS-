using System;
using System.Diagnostics;

namespace Game
{
	// Token: 0x020002A1 RID: 673
	[Conditional("DEBUG")]
	public class DebugMenuItemAttribute : DebugItemAttribute
	{
		// Token: 0x06001800 RID: 6144 RVA: 0x000E121E File Offset: 0x000DF41E
		public DebugMenuItemAttribute()
		{
			this.Step = 1.0;
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x000E1235 File Offset: 0x000DF435
		public DebugMenuItemAttribute(double step)
		{
			this.Step = step;
		}

		// Token: 0x04001003 RID: 4099
		public double Step;
	}
}
