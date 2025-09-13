using System;

namespace OpenTK.Platform.MacOS.Carbon
{
	// Token: 0x02000B4A RID: 2890
	internal struct CFArray
	{
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06005B02 RID: 23298 RVA: 0x000F69E0 File Offset: 0x000F4BE0
		// (set) Token: 0x06005B03 RID: 23299 RVA: 0x000F69E8 File Offset: 0x000F4BE8
		public IntPtr Ref
		{
			get
			{
				return this.arrayRef;
			}
			set
			{
				this.arrayRef = value;
			}
		}

		// Token: 0x06005B04 RID: 23300 RVA: 0x000F69F4 File Offset: 0x000F4BF4
		public CFArray(IntPtr reference)
		{
			this.arrayRef = reference;
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06005B05 RID: 23301 RVA: 0x000F6A00 File Offset: 0x000F4C00
		public int Count
		{
			get
			{
				return CF.CFArrayGetCount(this.arrayRef);
			}
		}

		// Token: 0x170004C2 RID: 1218
		public IntPtr this[int index]
		{
			get
			{
				if (index >= this.Count || index < 0)
				{
					throw new IndexOutOfRangeException();
				}
				return CF.CFArrayGetValueAtIndex(this.arrayRef, index);
			}
		}

		// Token: 0x0400B724 RID: 46884
		private IntPtr arrayRef;
	}
}
