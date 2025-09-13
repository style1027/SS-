using System;

namespace OpenTK
{
	// Token: 0x02000AF6 RID: 2806
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	public class SlotAttribute : Attribute
	{
		// Token: 0x06005917 RID: 22807 RVA: 0x000F2328 File Offset: 0x000F0528
		public SlotAttribute(int index)
		{
			this.Slot = index;
		}

		// Token: 0x0400B485 RID: 46213
		internal int Slot;
	}
}
