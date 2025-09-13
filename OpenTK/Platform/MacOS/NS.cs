using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000AFA RID: 2810
	internal class NS
	{
		// Token: 0x06005919 RID: 22809
		[DllImport("libdl.dylib", EntryPoint = "NSAddImage")]
		internal static extern IntPtr AddImage(string s, AddImageFlags flags);

		// Token: 0x0600591A RID: 22810
		[DllImport("libdl.dylib", EntryPoint = "NSAddressOfSymbol")]
		internal static extern IntPtr AddressOfSymbol(IntPtr symbol);

		// Token: 0x0600591B RID: 22811
		[DllImport("libdl.dylib", EntryPoint = "NSIsSymbolNameDefined")]
		internal static extern bool IsSymbolNameDefined(string s);

		// Token: 0x0600591C RID: 22812
		[DllImport("libdl.dylib", EntryPoint = "NSIsSymbolNameDefined")]
		internal static extern bool IsSymbolNameDefined(IntPtr s);

		// Token: 0x0600591D RID: 22813
		[DllImport("libdl.dylib", EntryPoint = "NSLookupAndBindSymbol")]
		internal static extern IntPtr LookupAndBindSymbol(string s);

		// Token: 0x0600591E RID: 22814
		[DllImport("libdl.dylib", EntryPoint = "NSLookupAndBindSymbol")]
		internal static extern IntPtr LookupAndBindSymbol(IntPtr s);

		// Token: 0x0600591F RID: 22815
		[DllImport("libdl.dylib", EntryPoint = "NSLookupSymbolInImage")]
		internal static extern IntPtr LookupSymbolInImage(IntPtr image, IntPtr symbolName, SymbolLookupFlags options);

		// Token: 0x06005920 RID: 22816
		[DllImport("libdl.dylib")]
		internal static extern IntPtr dlopen(string fileName, int flags);

		// Token: 0x06005921 RID: 22817
		[DllImport("libdl.dylib")]
		internal static extern int dlclose(IntPtr handle);

		// Token: 0x06005922 RID: 22818
		[DllImport("libdl.dylib")]
		internal static extern IntPtr dlsym(IntPtr handle, string symbol);

		// Token: 0x06005923 RID: 22819
		[DllImport("libdl.dylib")]
		internal static extern IntPtr dlsym(IntPtr handle, IntPtr symbol);

		// Token: 0x06005924 RID: 22820 RVA: 0x000F2348 File Offset: 0x000F0548
		public static IntPtr GetAddress(string function)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(function.Length + 2);
			IntPtr result;
			try
			{
				Marshal.WriteByte(intPtr, 95);
				for (int i = 0; i < function.Length; i++)
				{
					Marshal.WriteByte(intPtr, i + 1, (byte)function[i]);
				}
				Marshal.WriteByte(intPtr, function.Length + 1, 0);
				IntPtr addressInternal = NS.GetAddressInternal(intPtr);
				result = addressInternal;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return result;
		}

		// Token: 0x06005925 RID: 22821 RVA: 0x000F23C0 File Offset: 0x000F05C0
		public unsafe static IntPtr GetAddress(IntPtr function)
		{
			byte* ptr = stackalloc byte[(UIntPtr)64];
			byte* ptr2 = ptr;
			byte* ptr3 = (byte*)function.ToPointer();
			int num = 0;
			*(ptr2++) = 95;
			while (*ptr3 != 0 && ++num < 64)
			{
				*(ptr2++) = *(ptr3++);
			}
			if (num >= 63)
			{
				throw new NotSupportedException(string.Format("Function {0} is too long. Please report a bug at https://github.com/opentk/issues/issues", Marshal.PtrToStringAnsi(function)));
			}
			return NS.GetAddressInternal(new IntPtr((void*)ptr));
		}

		// Token: 0x06005926 RID: 22822 RVA: 0x000F242C File Offset: 0x000F062C
		private static IntPtr GetAddressInternal(IntPtr function)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (NS.IsSymbolNameDefined(function))
			{
				intPtr = NS.LookupAndBindSymbol(function);
				if (intPtr != IntPtr.Zero)
				{
					intPtr = NS.AddressOfSymbol(intPtr);
				}
			}
			return intPtr;
		}

		// Token: 0x06005927 RID: 22823 RVA: 0x000F2464 File Offset: 0x000F0664
		public static IntPtr GetSymbol(IntPtr handle, string symbol)
		{
			return NS.dlsym(handle, symbol);
		}

		// Token: 0x06005928 RID: 22824 RVA: 0x000F2470 File Offset: 0x000F0670
		public static IntPtr GetSymbol(IntPtr handle, IntPtr symbol)
		{
			return NS.dlsym(handle, symbol);
		}

		// Token: 0x06005929 RID: 22825 RVA: 0x000F247C File Offset: 0x000F067C
		public static IntPtr LoadLibrary(string fileName)
		{
			return NS.dlopen(fileName, 2);
		}

		// Token: 0x0600592A RID: 22826 RVA: 0x000F2488 File Offset: 0x000F0688
		public static void FreeLibrary(IntPtr handle)
		{
			NS.dlclose(handle);
		}

		// Token: 0x0400B490 RID: 46224
		private const string Library = "libdl.dylib";
	}
}
