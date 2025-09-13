using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Engine
{
	// Token: 0x020000A1 RID: 161
	public static class Utilities
	{
		// Token: 0x06000722 RID: 1826 RVA: 0x00027104 File Offset: 0x00025304
		public static void Swap<T>(ref T a, ref T b)
		{
			T val = a;
			a = b;
			b = val;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0002712C File Offset: 0x0002532C
		public static int SizeOf<T>()
		{
			return Marshal.SizeOf(typeof(T));
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00027150 File Offset: 0x00025350
		public static T PtrToStructure<T>(IntPtr ptr)
		{
			return (T)((object)Marshal.PtrToStructure(ptr, typeof(T)));
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00027178 File Offset: 0x00025378
		public static T ArrayToStructure<T>(Array array)
		{
			GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			T result;
			try
			{
				result = Utilities.PtrToStructure<T>(gCHandle.AddrOfPinnedObject());
			}
			finally
			{
				gCHandle.Free();
			}
			return result;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x000271BC File Offset: 0x000253BC
		public static byte[] StructureToArray<T>(T structure)
		{
			byte[] array = new byte[Utilities.SizeOf<T>()];
			GCHandle gCHandle = GCHandle.Alloc(structure, GCHandleType.Pinned);
			byte[] result;
			try
			{
				Marshal.Copy(gCHandle.AddrOfPinnedObject(), array, 0, array.Length);
				result = array;
			}
			finally
			{
				gCHandle.Free();
			}
			return result;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00027218 File Offset: 0x00025418
		public static void Dispose<T>(ref T disposable) where T : IDisposable
		{
			bool flag = disposable != null;
			if (flag)
			{
				disposable.Dispose();
				disposable = default(T);
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00027250 File Offset: 0x00025450
		public static void DisposeCollection<T>(ICollection<T> disposableCollection) where T : IDisposable
		{
			bool flag = disposableCollection != null;
			if (flag)
			{
				foreach (T item in disposableCollection)
				{
					if (item != null)
					{
						item.Dispose();
					}
				}
				bool flag2 = !disposableCollection.IsReadOnly;
				if (flag2)
				{
					disposableCollection.Clear();
				}
			}
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x000272D0 File Offset: 0x000254D0
		public static int GetTotalAvailableMemory()
		{
			return 0;
		}
	}
}
