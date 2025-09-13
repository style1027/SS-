using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B69 RID: 2921
	internal class Drm
	{
		// Token: 0x06005B78 RID: 23416
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmHandleEvent")]
		public static extern int HandleEvent(int fd, ref EventContext evctx);

		// Token: 0x06005B79 RID: 23417
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeAddFB")]
		public static extern int ModeAddFB(int fd, int width, int height, byte depth, byte bpp, int pitch, int bo_handle, out int buf_id);

		// Token: 0x06005B7A RID: 23418
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeRmFB")]
		public static extern int ModeRmFB(int fd, int bufferId);

		// Token: 0x06005B7B RID: 23419
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeFreeCrtc")]
		public static extern void ModeFreeCrtc(IntPtr ptr);

		// Token: 0x06005B7C RID: 23420
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeGetCrtc")]
		public static extern IntPtr ModeGetCrtc(int fd, int crtcId);

		// Token: 0x06005B7D RID: 23421
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeFreeConnector")]
		public static extern void ModeFreeConnector(IntPtr ptr);

		// Token: 0x06005B7E RID: 23422
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeFreeEncoder")]
		public static extern void ModeFreeEncoder(IntPtr ptr);

		// Token: 0x06005B7F RID: 23423
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeGetConnector")]
		public static extern IntPtr ModeGetConnector(int fd, int connector_id);

		// Token: 0x06005B80 RID: 23424
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeGetEncoder")]
		public static extern IntPtr ModeGetEncoder(int fd, int encoder_id);

		// Token: 0x06005B81 RID: 23425
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeGetResources")]
		public static extern IntPtr ModeGetResources(int fd);

		// Token: 0x06005B82 RID: 23426
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModePageFlip")]
		public static extern int ModePageFlip(int fd, int crtc_id, int fb_id, PageFlipFlags flags, IntPtr user_data);

		// Token: 0x06005B83 RID: 23427
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeSetCrtc")]
		public unsafe static extern int ModeSetCrtc(int fd, int crtcId, int bufferId, int x, int y, int* connectors, int count, ModeInfo* mode);

		// Token: 0x06005B84 RID: 23428
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeSetCursor2")]
		public static extern int SetCursor(int fd, int crtcId, int bo_handle, int width, int height, int hot_x, int hot_y);

		// Token: 0x06005B85 RID: 23429
		[DllImport("libdrm", CallingConvention = CallingConvention.Cdecl, EntryPoint = "drmModeMoveCursor")]
		public static extern int MoveCursor(int fd, int crtcId, int x, int y);

		// Token: 0x0400B7F0 RID: 47088
		private const string lib = "libdrm";
	}
}
