using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B35 RID: 2869
	internal static class Cgl
	{
		// Token: 0x06005AAF RID: 23215
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLGetError")]
		internal static extern Cgl.Error GetError();

		// Token: 0x06005AB0 RID: 23216
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL")]
		private static extern IntPtr CGLErrorString(Cgl.Error code);

		// Token: 0x06005AB1 RID: 23217 RVA: 0x000F66A4 File Offset: 0x000F48A4
		internal static string ErrorString(Cgl.Error code)
		{
			return Marshal.PtrToStringAnsi(Cgl.CGLErrorString(code));
		}

		// Token: 0x06005AB2 RID: 23218
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLChoosePixelFormat")]
		internal static extern Cgl.Error ChoosePixelFormat(int[] attribs, ref IntPtr format, ref int numPixelFormats);

		// Token: 0x06005AB3 RID: 23219
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLDescribePixelFormat")]
		internal static extern Cgl.Error DescribePixelFormat(IntPtr pix, int pix_num, Cgl.PixelFormatInt attrib, out int value);

		// Token: 0x06005AB4 RID: 23220
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLDescribePixelFormat")]
		internal static extern Cgl.Error DescribePixelFormat(IntPtr pix, int pix_num, Cgl.PixelFormatBool attrib, out bool value);

		// Token: 0x06005AB5 RID: 23221
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLGetPixelFormat")]
		internal static extern IntPtr GetPixelFormat(IntPtr context);

		// Token: 0x06005AB6 RID: 23222
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLCreateContext")]
		internal static extern Cgl.Error CreateContext(IntPtr format, IntPtr share, ref IntPtr context);

		// Token: 0x06005AB7 RID: 23223
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLDestroyPixelFormat")]
		internal static extern Cgl.Error DestroyPixelFormat(IntPtr format);

		// Token: 0x06005AB8 RID: 23224
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLGetCurrentContext")]
		internal static extern IntPtr GetCurrentContext();

		// Token: 0x06005AB9 RID: 23225
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLSetCurrentContext")]
		internal static extern Cgl.Error SetCurrentContext(IntPtr context);

		// Token: 0x06005ABA RID: 23226
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLDestroyContext")]
		internal static extern Cgl.Error DestroyContext(IntPtr context);

		// Token: 0x06005ABB RID: 23227
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLSetParameter")]
		internal static extern Cgl.Error SetParameter(IntPtr context, int parameter, ref int value);

		// Token: 0x06005ABC RID: 23228
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLFlushDrawable")]
		internal static extern Cgl.Error FlushDrawable(IntPtr context);

		// Token: 0x06005ABD RID: 23229
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLSetSurface")]
		internal static extern Cgl.Error SetSurface(IntPtr context, int conId, int winId, int surfId);

		// Token: 0x06005ABE RID: 23230
		[DllImport("/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL", EntryPoint = "CGLUpdateContext")]
		internal static extern Cgl.Error UpdateContext(IntPtr context);

		// Token: 0x06005ABF RID: 23231
		[DllImport("/System/Library/Frameworks/Carbon.framework/Versions/Current/Carbon", EntryPoint = "CGSMainConnectionID")]
		internal static extern int MainConnectionID();

		// Token: 0x06005AC0 RID: 23232
		[DllImport("/System/Library/Frameworks/Carbon.framework/Versions/Current/Carbon", EntryPoint = "CGSGetSurfaceCount")]
		internal static extern Cgl.Error GetSurfaceCount(int conId, int winId, ref int count);

		// Token: 0x06005AC1 RID: 23233
		[DllImport("/System/Library/Frameworks/Carbon.framework/Versions/Current/Carbon", EntryPoint = "CGSGetSurfaceList")]
		internal static extern Cgl.Error GetSurfaceList(int conId, int winId, int count, ref int ids, ref int filled);

		// Token: 0x0400B67A RID: 46714
		private const string cgl = "/System/Library/Frameworks/OpenGL.framework/Versions/Current/OpenGL";

		// Token: 0x0400B67B RID: 46715
		private const string cgs = "/System/Library/Frameworks/Carbon.framework/Versions/Current/Carbon";

		// Token: 0x02000B36 RID: 2870
		internal enum PixelFormatBool
		{
			// Token: 0x0400B67D RID: 46717
			None,
			// Token: 0x0400B67E RID: 46718
			AllRenderers,
			// Token: 0x0400B67F RID: 46719
			Doublebuffer = 5,
			// Token: 0x0400B680 RID: 46720
			Stereo,
			// Token: 0x0400B681 RID: 46721
			AuxBuffers,
			// Token: 0x0400B682 RID: 46722
			MinimumPolicy = 51,
			// Token: 0x0400B683 RID: 46723
			MaximumPolicy,
			// Token: 0x0400B684 RID: 46724
			Offscreen,
			// Token: 0x0400B685 RID: 46725
			AuxDepthStencil = 57,
			// Token: 0x0400B686 RID: 46726
			ColorFloat,
			// Token: 0x0400B687 RID: 46727
			Multisample,
			// Token: 0x0400B688 RID: 46728
			Supersample,
			// Token: 0x0400B689 RID: 46729
			SampleALpha,
			// Token: 0x0400B68A RID: 46730
			SingleRenderer = 71,
			// Token: 0x0400B68B RID: 46731
			NoRecovery,
			// Token: 0x0400B68C RID: 46732
			Accelerated,
			// Token: 0x0400B68D RID: 46733
			ClosestPolicy,
			// Token: 0x0400B68E RID: 46734
			BackingStore = 76,
			// Token: 0x0400B68F RID: 46735
			Window = 80,
			// Token: 0x0400B690 RID: 46736
			Compliant = 83,
			// Token: 0x0400B691 RID: 46737
			PBuffer = 90,
			// Token: 0x0400B692 RID: 46738
			RemotePBuffer
		}

		// Token: 0x02000B37 RID: 2871
		internal enum PixelFormatInt
		{
			// Token: 0x0400B694 RID: 46740
			ColorSize = 8,
			// Token: 0x0400B695 RID: 46741
			AlphaSize = 11,
			// Token: 0x0400B696 RID: 46742
			DepthSize,
			// Token: 0x0400B697 RID: 46743
			StencilSize,
			// Token: 0x0400B698 RID: 46744
			AccumSize,
			// Token: 0x0400B699 RID: 46745
			SampleBuffers = 55,
			// Token: 0x0400B69A RID: 46746
			Samples,
			// Token: 0x0400B69B RID: 46747
			RendererID = 70,
			// Token: 0x0400B69C RID: 46748
			DisplayMask = 84,
			// Token: 0x0400B69D RID: 46749
			OpenGLProfile = 99,
			// Token: 0x0400B69E RID: 46750
			VScreenCount = 128
		}

		// Token: 0x02000B38 RID: 2872
		internal enum OpenGLProfileVersion
		{
			// Token: 0x0400B6A0 RID: 46752
			Legacy = 256,
			// Token: 0x0400B6A1 RID: 46753
			Core3_2 = 12800
		}

		// Token: 0x02000B39 RID: 2873
		internal enum ParameterNames
		{
			// Token: 0x0400B6A3 RID: 46755
			SwapInterval = 222
		}

		// Token: 0x02000B3A RID: 2874
		internal enum Error
		{
			// Token: 0x0400B6A5 RID: 46757
			None
		}
	}
}
