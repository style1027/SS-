using System;
using System.Runtime.InteropServices;
using System.Text;

namespace OpenTK.Platform.MacOS.Carbon
{
	// Token: 0x02000B4C RID: 2892
	internal class CF
	{
		// Token: 0x06005B0C RID: 23308
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern int CFArrayGetCount(IntPtr theArray);

		// Token: 0x06005B0D RID: 23309
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern IntPtr CFArrayGetValueAtIndex(IntPtr theArray, int idx);

		// Token: 0x06005B0E RID: 23310
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern int CFDictionaryGetCount(IntPtr theDictionary);

		// Token: 0x06005B0F RID: 23311
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern IntPtr CFDictionaryGetValue(IntPtr theDictionary, IntPtr theKey);

		// Token: 0x06005B10 RID: 23312
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern IntPtr CFRetain(IntPtr cf);

		// Token: 0x06005B11 RID: 23313
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern void CFRelease(IntPtr cf);

		// Token: 0x06005B12 RID: 23314
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		private static extern IntPtr __CFStringMakeConstantString(string cStr);

		// Token: 0x06005B13 RID: 23315 RVA: 0x000F6A90 File Offset: 0x000F4C90
		internal static IntPtr CFSTR(string cStr)
		{
			return CF.__CFStringMakeConstantString(cStr);
		}

		// Token: 0x06005B14 RID: 23316
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern bool CFStringGetCString(IntPtr theString, byte[] buffer, IntPtr bufferSize, CF.CFStringEncoding encoding);

		// Token: 0x06005B15 RID: 23317 RVA: 0x000F6A98 File Offset: 0x000F4C98
		internal static string CFStringGetCString(IntPtr cfstr)
		{
			IntPtr value = CF.CFStringGetLength(cfstr);
			if (value != IntPtr.Zero)
			{
				byte[] array = new byte[value.ToInt32() + 1];
				if (CF.CFStringGetCString(cfstr, array, new IntPtr(array.Length), CF.CFStringEncoding.UTF8))
				{
					return Encoding.UTF8.GetString(array);
				}
			}
			return string.Empty;
		}

		// Token: 0x06005B16 RID: 23318
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern IntPtr CFStringGetLength(IntPtr theString);

		// Token: 0x06005B17 RID: 23319
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern bool CFNumberGetValue(IntPtr number, CF.CFNumberType theType, out int valuePtr);

		// Token: 0x06005B18 RID: 23320
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern bool CFNumberGetValue(IntPtr number, CF.CFNumberType theType, out long valuePtr);

		// Token: 0x06005B19 RID: 23321
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern bool CFNumberGetValue(IntPtr number, CF.CFNumberType theType, out double valuePtr);

		// Token: 0x06005B1A RID: 23322
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern IntPtr CFRunLoopGetCurrent();

		// Token: 0x06005B1B RID: 23323
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern IntPtr CFRunLoopGetMain();

		// Token: 0x06005B1C RID: 23324
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices")]
		internal static extern CF.CFRunLoopExitReason CFRunLoopRunInMode(IntPtr cfstrMode, double interval, bool returnAfterSourceHandled);

		// Token: 0x06005B1D RID: 23325
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices", EntryPoint = "CFMachPortCreateRunLoopSource")]
		internal static extern IntPtr MachPortCreateRunLoopSource(IntPtr allocator, IntPtr port, IntPtr order);

		// Token: 0x06005B1E RID: 23326
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices", EntryPoint = "CFRunLoopAddSource")]
		internal static extern void RunLoopAddSource(IntPtr rl, IntPtr source, IntPtr mode);

		// Token: 0x06005B1F RID: 23327
		[DllImport("/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices", EntryPoint = "CFRunLoopRemoveSource")]
		internal static extern void RunLoopRemoveSource(IntPtr rl, IntPtr source, IntPtr mode);

		// Token: 0x0400B726 RID: 46886
		private const string appServices = "/System/Library/Frameworks/ApplicationServices.framework/Versions/Current/ApplicationServices";

		// Token: 0x0400B727 RID: 46887
		public static readonly IntPtr RunLoopModeDefault = CF.CFSTR("kCFRunLoopDefaultMode");

		// Token: 0x02000B4D RID: 2893
		internal enum CFNumberType
		{
			// Token: 0x0400B729 RID: 46889
			kCFNumberSInt8Type = 1,
			// Token: 0x0400B72A RID: 46890
			kCFNumberSInt16Type,
			// Token: 0x0400B72B RID: 46891
			kCFNumberSInt32Type,
			// Token: 0x0400B72C RID: 46892
			kCFNumberSInt64Type,
			// Token: 0x0400B72D RID: 46893
			kCFNumberFloat32Type,
			// Token: 0x0400B72E RID: 46894
			kCFNumberFloat64Type,
			// Token: 0x0400B72F RID: 46895
			kCFNumberCharType,
			// Token: 0x0400B730 RID: 46896
			kCFNumberShortType,
			// Token: 0x0400B731 RID: 46897
			kCFNumberIntType,
			// Token: 0x0400B732 RID: 46898
			kCFNumberLongType,
			// Token: 0x0400B733 RID: 46899
			kCFNumberLongLongType,
			// Token: 0x0400B734 RID: 46900
			kCFNumberFloatType,
			// Token: 0x0400B735 RID: 46901
			kCFNumberDoubleType,
			// Token: 0x0400B736 RID: 46902
			kCFNumberCFIndexType,
			// Token: 0x0400B737 RID: 46903
			kCFNumberNSIntegerType,
			// Token: 0x0400B738 RID: 46904
			kCFNumberCGFloatType,
			// Token: 0x0400B739 RID: 46905
			kCFNumberMaxType = 16
		}

		// Token: 0x02000B4E RID: 2894
		public enum CFRunLoopExitReason
		{
			// Token: 0x0400B73B RID: 46907
			Finished = 1,
			// Token: 0x0400B73C RID: 46908
			Stopped,
			// Token: 0x0400B73D RID: 46909
			TimedOut,
			// Token: 0x0400B73E RID: 46910
			HandledSource
		}

		// Token: 0x02000B4F RID: 2895
		public enum CFStringEncoding
		{
			// Token: 0x0400B740 RID: 46912
			MacRoman,
			// Token: 0x0400B741 RID: 46913
			WindowsLatin1 = 1280,
			// Token: 0x0400B742 RID: 46914
			ISOLatin1 = 513,
			// Token: 0x0400B743 RID: 46915
			NextStepLatin = 2817,
			// Token: 0x0400B744 RID: 46916
			ASCII = 1536,
			// Token: 0x0400B745 RID: 46917
			Unicode = 256,
			// Token: 0x0400B746 RID: 46918
			UTF8 = 134217984,
			// Token: 0x0400B747 RID: 46919
			NonLossyASCII = 3071,
			// Token: 0x0400B748 RID: 46920
			UTF16 = 256,
			// Token: 0x0400B749 RID: 46921
			UTF16BE = 268435712,
			// Token: 0x0400B74A RID: 46922
			UTF16LE = 335544576,
			// Token: 0x0400B74B RID: 46923
			UTF32 = 201326848,
			// Token: 0x0400B74C RID: 46924
			UTF32BE = 402653440,
			// Token: 0x0400B74D RID: 46925
			UTF32LE = 469762304
		}
	}
}
