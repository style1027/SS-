using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace OpenTK.Audio.OpenAL
{
	// Token: 0x0200054D RID: 1357
	public static class Alc
	{
		// Token: 0x06004441 RID: 17473
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcCreateContext", ExactSpelling = true)]
		private unsafe static extern IntPtr sys_CreateContext([In] IntPtr device, [In] int* attrlist);

		// Token: 0x06004442 RID: 17474 RVA: 0x000B95F4 File Offset: 0x000B77F4
		[CLSCompliant(false)]
		public unsafe static ContextHandle CreateContext([In] IntPtr device, [In] int* attrlist)
		{
			return new ContextHandle(Alc.sys_CreateContext(device, attrlist));
		}

		// Token: 0x06004443 RID: 17475 RVA: 0x000B9604 File Offset: 0x000B7804
		public unsafe static ContextHandle CreateContext(IntPtr device, int[] attriblist)
		{
			fixed (int* ptr = attriblist)
			{
				return Alc.CreateContext(device, ptr);
			}
		}

		// Token: 0x06004444 RID: 17476
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcMakeContextCurrent", ExactSpelling = true)]
		private static extern bool MakeContextCurrent(IntPtr context);

		// Token: 0x06004445 RID: 17477 RVA: 0x000B9634 File Offset: 0x000B7834
		public static bool MakeContextCurrent(ContextHandle context)
		{
			return Alc.MakeContextCurrent(context.Handle);
		}

		// Token: 0x06004446 RID: 17478
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcProcessContext", ExactSpelling = true)]
		private static extern void ProcessContext(IntPtr context);

		// Token: 0x06004447 RID: 17479 RVA: 0x000B9644 File Offset: 0x000B7844
		public static void ProcessContext(ContextHandle context)
		{
			Alc.ProcessContext(context.Handle);
		}

		// Token: 0x06004448 RID: 17480
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcSuspendContext", ExactSpelling = true)]
		private static extern void SuspendContext(IntPtr context);

		// Token: 0x06004449 RID: 17481 RVA: 0x000B9654 File Offset: 0x000B7854
		public static void SuspendContext(ContextHandle context)
		{
			Alc.SuspendContext(context.Handle);
		}

		// Token: 0x0600444A RID: 17482
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcDestroyContext", ExactSpelling = true)]
		private static extern void DestroyContext(IntPtr context);

		// Token: 0x0600444B RID: 17483 RVA: 0x000B9664 File Offset: 0x000B7864
		public static void DestroyContext(ContextHandle context)
		{
			Alc.DestroyContext(context.Handle);
		}

		// Token: 0x0600444C RID: 17484
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcGetCurrentContext", ExactSpelling = true)]
		private static extern IntPtr sys_GetCurrentContext();

		// Token: 0x0600444D RID: 17485 RVA: 0x000B9674 File Offset: 0x000B7874
		public static ContextHandle GetCurrentContext()
		{
			return new ContextHandle(Alc.sys_GetCurrentContext());
		}

		// Token: 0x0600444E RID: 17486
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcGetContextsDevice", ExactSpelling = true)]
		private static extern IntPtr GetContextsDevice(IntPtr context);

		// Token: 0x0600444F RID: 17487 RVA: 0x000B9680 File Offset: 0x000B7880
		public static IntPtr GetContextsDevice(ContextHandle context)
		{
			return Alc.GetContextsDevice(context.Handle);
		}

		// Token: 0x06004450 RID: 17488
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alcOpenDevice", ExactSpelling = true)]
		public static extern IntPtr OpenDevice([In] string devicename);

		// Token: 0x06004451 RID: 17489
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcCloseDevice", ExactSpelling = true)]
		public static extern bool CloseDevice([In] IntPtr device);

		// Token: 0x06004452 RID: 17490
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcGetError", ExactSpelling = true)]
		public static extern AlcError GetError([In] IntPtr device);

		// Token: 0x06004453 RID: 17491
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alcIsExtensionPresent", ExactSpelling = true)]
		public static extern bool IsExtensionPresent([In] IntPtr device, [In] string extname);

		// Token: 0x06004454 RID: 17492
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alcGetProcAddress", ExactSpelling = true)]
		public static extern IntPtr GetProcAddress([In] IntPtr device, [In] string funcname);

		// Token: 0x06004455 RID: 17493
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alcGetEnumValue", ExactSpelling = true)]
		public static extern int GetEnumValue([In] IntPtr device, [In] string enumname);

		// Token: 0x06004456 RID: 17494
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alcGetString", ExactSpelling = true)]
		private static extern IntPtr GetStringPrivate([In] IntPtr device, AlcGetString param);

		// Token: 0x06004457 RID: 17495 RVA: 0x000B9690 File Offset: 0x000B7890
		public static string GetString(IntPtr device, AlcGetString param)
		{
			IntPtr stringPrivate = Alc.GetStringPrivate(device, param);
			string result = string.Empty;
			if (stringPrivate != IntPtr.Zero)
			{
				result = Marshal.PtrToStringAnsi(stringPrivate);
			}
			return result;
		}

		// Token: 0x06004458 RID: 17496 RVA: 0x000B96C0 File Offset: 0x000B78C0
		public static IList<string> GetString(IntPtr device, AlcGetStringList param)
		{
			List<string> list = new List<string>();
			IntPtr stringPrivate = Alc.GetStringPrivate(device, (AlcGetString)param);
			if (stringPrivate != IntPtr.Zero)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int ofs = 0;
				for (;;)
				{
					byte b = Marshal.ReadByte(stringPrivate, ofs++);
					if (b != 0)
					{
						stringBuilder.Append((char)b);
					}
					else
					{
						list.Add(stringBuilder.ToString());
						if (Marshal.ReadByte(stringPrivate, ofs) == 0)
						{
							break;
						}
						stringBuilder.Remove(0, stringBuilder.Length);
					}
				}
			}
			return list;
		}

		// Token: 0x06004459 RID: 17497
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alcGetIntegerv", ExactSpelling = true)]
		private unsafe static extern void GetInteger(IntPtr device, AlcGetInteger param, int size, int* data);

		// Token: 0x0600445A RID: 17498 RVA: 0x000B9734 File Offset: 0x000B7934
		public unsafe static void GetInteger(IntPtr device, AlcGetInteger param, int size, out int data)
		{
			fixed (int* ptr = &data)
			{
				Alc.GetInteger(device, param, size, ptr);
			}
		}

		// Token: 0x0600445B RID: 17499 RVA: 0x000B9750 File Offset: 0x000B7950
		public unsafe static void GetInteger(IntPtr device, AlcGetInteger param, int size, int[] data)
		{
			fixed (int* ptr = data)
			{
				Alc.GetInteger(device, param, size, ptr);
			}
		}

		// Token: 0x0600445C RID: 17500
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alcCaptureOpenDevice", ExactSpelling = true)]
		public static extern IntPtr CaptureOpenDevice(string devicename, uint frequency, ALFormat format, int buffersize);

		// Token: 0x0600445D RID: 17501
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alcCaptureOpenDevice", ExactSpelling = true)]
		public static extern IntPtr CaptureOpenDevice(string devicename, int frequency, ALFormat format, int buffersize);

		// Token: 0x0600445E RID: 17502
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcCaptureCloseDevice", ExactSpelling = true)]
		public static extern bool CaptureCloseDevice([In] IntPtr device);

		// Token: 0x0600445F RID: 17503
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcCaptureStart", ExactSpelling = true)]
		public static extern void CaptureStart([In] IntPtr device);

		// Token: 0x06004460 RID: 17504
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcCaptureStop", ExactSpelling = true)]
		public static extern void CaptureStop([In] IntPtr device);

		// Token: 0x06004461 RID: 17505
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alcCaptureSamples", ExactSpelling = true)]
		public static extern void CaptureSamples(IntPtr device, IntPtr buffer, int samples);

		// Token: 0x06004462 RID: 17506 RVA: 0x000B9784 File Offset: 0x000B7984
		public static void CaptureSamples<T>(IntPtr device, ref T buffer, int samples) where T : struct
		{
			GCHandle gchandle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
			try
			{
				Alc.CaptureSamples(device, gchandle.AddrOfPinnedObject(), samples);
			}
			finally
			{
				gchandle.Free();
			}
		}

		// Token: 0x06004463 RID: 17507 RVA: 0x000B97CC File Offset: 0x000B79CC
		[CLSCompliant(false)]
		public static void CaptureSamples<T>(IntPtr device, T[] buffer, int samples) where T : struct
		{
			Alc.CaptureSamples<T>(device, ref buffer[0], samples);
		}

		// Token: 0x06004464 RID: 17508 RVA: 0x000B97DC File Offset: 0x000B79DC
		[CLSCompliant(false)]
		public static void CaptureSamples<T>(IntPtr device, T[,] buffer, int samples) where T : struct
		{
			Alc.CaptureSamples<T>(device, ref buffer[0, 0], samples);
		}

		// Token: 0x06004465 RID: 17509 RVA: 0x000B97F0 File Offset: 0x000B79F0
		[CLSCompliant(false)]
		public static void CaptureSamples<T>(IntPtr device, T[,,] buffer, int samples) where T : struct
		{
			Alc.CaptureSamples<T>(device, ref buffer[0, 0, 0], samples);
		}

		// Token: 0x04004EAF RID: 20143
		private const string Lib = "openal32.dll";

		// Token: 0x04004EB0 RID: 20144
		private const CallingConvention Style = CallingConvention.Cdecl;
	}
}
