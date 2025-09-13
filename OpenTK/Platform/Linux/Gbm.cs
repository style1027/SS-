using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B77 RID: 2935
	internal class Gbm
	{
		// Token: 0x06005BBA RID: 23482
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_bo_create")]
		public static extern BufferObject CreateBuffer(IntPtr gbm, int width, int height, SurfaceFormat format, SurfaceFlags flags);

		// Token: 0x06005BBB RID: 23483
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_bo_destroy")]
		public static extern void DestroyBuffer(BufferObject bo);

		// Token: 0x06005BBC RID: 23484
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_bo_write")]
		public static extern int BOWrite(IntPtr bo, IntPtr buf, IntPtr count);

		// Token: 0x06005BBD RID: 23485
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_bo_get_device")]
		public static extern IntPtr BOGetDevice(IntPtr bo);

		// Token: 0x06005BBE RID: 23486
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_bo_get_handle")]
		public static extern IntPtr BOGetHandle(IntPtr bo);

		// Token: 0x06005BBF RID: 23487
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_bo_get_height")]
		public static extern int BOGetHeight(IntPtr bo);

		// Token: 0x06005BC0 RID: 23488
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_bo_get_width")]
		public static extern int BOGetWidth(IntPtr bo);

		// Token: 0x06005BC1 RID: 23489
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_bo_get_stride")]
		public static extern int BOGetStride(IntPtr bo);

		// Token: 0x06005BC2 RID: 23490
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_bo_set_user_data")]
		public static extern void BOSetUserData(IntPtr bo, IntPtr data, DestroyUserDataCallback callback);

		// Token: 0x06005BC3 RID: 23491
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_create_device")]
		public static extern IntPtr CreateDevice(int fd);

		// Token: 0x06005BC4 RID: 23492
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_device_destroy")]
		public static extern void DestroyDevice(IntPtr gbm);

		// Token: 0x06005BC5 RID: 23493
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_device_get_fd")]
		public static extern int DeviceGetFD(IntPtr gbm);

		// Token: 0x06005BC6 RID: 23494
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_surface_create")]
		public static extern IntPtr CreateSurface(IntPtr gbm, int width, int height, SurfaceFormat format, SurfaceFlags flags);

		// Token: 0x06005BC7 RID: 23495
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_surface_destroy")]
		public static extern void DestroySurface(IntPtr surface);

		// Token: 0x06005BC8 RID: 23496
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_device_is_format_supported")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool IsFormatSupported(IntPtr gbm, SurfaceFormat format, SurfaceFlags usage);

		// Token: 0x06005BC9 RID: 23497
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_surface_lock_front_buffer")]
		public static extern BufferObject LockFrontBuffer(IntPtr surface);

		// Token: 0x06005BCA RID: 23498
		[DllImport("gbm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "gbm_surface_release_buffer")]
		public static extern void ReleaseBuffer(IntPtr surface, BufferObject buffer);

		// Token: 0x0400B852 RID: 47186
		private const string lib = "gbm";
	}
}
