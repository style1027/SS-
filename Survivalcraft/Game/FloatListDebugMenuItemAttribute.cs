using System;
using System.Diagnostics;

namespace Game
{
	// Token: 0x020002CA RID: 714
	[Conditional("DEBUG")]
	public class FloatListDebugMenuItemAttribute : DebugMenuItemAttribute
	{
		// Token: 0x060018C7 RID: 6343 RVA: 0x000E70CC File Offset: 0x000E52CC
		public FloatListDebugMenuItemAttribute(float[] items, int precision, string unit) : base(0.0)
		{
			this.Items = items;
			this.Precision = precision;
			this.Unit = unit;
		}

		// Token: 0x040010CB RID: 4299
		public float[] Items;
	}
}
