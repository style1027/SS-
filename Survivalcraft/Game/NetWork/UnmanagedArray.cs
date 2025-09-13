using System;
using System.Runtime.InteropServices;

namespace Game.NetWork
{
	// Token: 0x0200044D RID: 1101
	public class UnmanagedArray<T> where T : struct
	{
		// Token: 0x0600258D RID: 9613 RVA: 0x00142D21 File Offset: 0x00140F21
		public UnmanagedArray(int size)
		{
			this.Length = size;
			this.elementSize = Marshal.SizeOf(typeof(T));
			this.Ptr = Marshal.AllocHGlobal(size * this.elementSize);
		}

		// Token: 0x17000617 RID: 1559
		public T this[int index]
		{
			get
			{
				return Marshal.PtrToStructure<T>(this.Ptr);
			}
			set
			{
				IntPtr addr = this.Ptr + index * this.elementSize;
				Marshal.StructureToPtr<T>(value, addr, true);
			}
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x00142D91 File Offset: 0x00140F91
		public void Free()
		{
			Marshal.FreeHGlobal(this.Ptr);
		}

		// Token: 0x04001923 RID: 6435
		private IntPtr Ptr;

		// Token: 0x04001924 RID: 6436
		private int elementSize;

		// Token: 0x04001925 RID: 6437
		public int Length;
	}
}
