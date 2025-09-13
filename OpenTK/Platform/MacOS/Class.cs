using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B20 RID: 2848
	internal static class Class
	{
		// Token: 0x06005A7A RID: 23162
		[DllImport("/usr/lib/libobjc.dylib")]
		private static extern IntPtr class_getName(IntPtr handle);

		// Token: 0x06005A7B RID: 23163
		[DllImport("/usr/lib/libobjc.dylib")]
		private static extern bool class_addMethod(IntPtr classHandle, IntPtr selector, IntPtr method, string types);

		// Token: 0x06005A7C RID: 23164
		[DllImport("/usr/lib/libobjc.dylib")]
		private static extern IntPtr objc_getClass(string name);

		// Token: 0x06005A7D RID: 23165
		[DllImport("/usr/lib/libobjc.dylib")]
		private static extern IntPtr objc_allocateClassPair(IntPtr parentClass, string name, int extraBytes);

		// Token: 0x06005A7E RID: 23166
		[DllImport("/usr/lib/libobjc.dylib")]
		private static extern void objc_registerClassPair(IntPtr classToRegister);

		// Token: 0x06005A7F RID: 23167
		[DllImport("/usr/lib/libobjc.dylib")]
		private static extern void objc_disposeClassPair(IntPtr cls);

		// Token: 0x06005A80 RID: 23168 RVA: 0x000F5F44 File Offset: 0x000F4144
		public static IntPtr Get(string name)
		{
			IntPtr intPtr = Class.objc_getClass(name);
			if (intPtr == IntPtr.Zero)
			{
				throw new ArgumentException("Unknown class: " + name);
			}
			return intPtr;
		}

		// Token: 0x06005A81 RID: 23169 RVA: 0x000F5F78 File Offset: 0x000F4178
		public static IntPtr AllocateClass(string className, string parentClass)
		{
			return Class.objc_allocateClassPair(Class.Get(parentClass), className, 0);
		}

		// Token: 0x06005A82 RID: 23170 RVA: 0x000F5F88 File Offset: 0x000F4188
		public static void RegisterClass(IntPtr handle)
		{
			Class.objc_registerClassPair(handle);
		}

		// Token: 0x06005A83 RID: 23171 RVA: 0x000F5F90 File Offset: 0x000F4190
		public static void DisposeClass(IntPtr handle)
		{
			Class.objc_disposeClassPair(handle);
		}

		// Token: 0x06005A84 RID: 23172 RVA: 0x000F5F98 File Offset: 0x000F4198
		public static void RegisterMethod(IntPtr handle, Delegate d, string selector, string typeString)
		{
			IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(d);
			if (!Class.class_addMethod(handle, Selector.Get(selector), functionPointerForDelegate, typeString))
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Could not register method ",
					d,
					" in class + ",
					Class.class_getName(handle)
				}));
			}
		}

		// Token: 0x0400B557 RID: 46423
		public static readonly IntPtr NSAutoreleasePool = Class.Get("NSAutoreleasePool");

		// Token: 0x0400B558 RID: 46424
		public static readonly IntPtr NSDictionary = Class.Get("NSDictionary");

		// Token: 0x0400B559 RID: 46425
		public static readonly IntPtr NSNumber = Class.Get("NSNumber");

		// Token: 0x0400B55A RID: 46426
		public static readonly IntPtr NSUserDefaults = Class.Get("NSUserDefaults");
	}
}
