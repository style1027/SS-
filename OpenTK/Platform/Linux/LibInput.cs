using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B90 RID: 2960
	internal class LibInput
	{
		// Token: 0x06005C30 RID: 23600
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_udev_create_for_seat")]
		public static extern IntPtr CreateContext(InputInterface @interface, IntPtr user_data, IntPtr udev, string seat_id);

		// Token: 0x06005C31 RID: 23601
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_destroy")]
		public static extern void DestroyContext(IntPtr libinput);

		// Token: 0x06005C32 RID: 23602
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_destroy")]
		public static extern void DestroyEvent(IntPtr @event);

		// Token: 0x06005C33 RID: 23603
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_device_get_sysname")]
		private static extern IntPtr DeviceGetNameInternal(IntPtr device);

		// Token: 0x06005C34 RID: 23604 RVA: 0x000F9FDC File Offset: 0x000F81DC
		public unsafe static string DeviceGetName(IntPtr device)
		{
			return new string((sbyte*)((void*)LibInput.DeviceGetNameInternal(device)));
		}

		// Token: 0x06005C35 RID: 23605
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_device_get_user_data")]
		public static extern IntPtr DeviceGetData(IntPtr device);

		// Token: 0x06005C36 RID: 23606
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_device_set_user_data")]
		public static extern void DeviceSetData(IntPtr device, IntPtr user_data);

		// Token: 0x06005C37 RID: 23607
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_device_get_output_name")]
		private static extern IntPtr DeviceGetOutputNameInternal(IntPtr device);

		// Token: 0x06005C38 RID: 23608 RVA: 0x000F9FF0 File Offset: 0x000F81F0
		public unsafe static string DeviceGetOutputName(IntPtr device)
		{
			sbyte* ptr = (sbyte*)((void*)LibInput.DeviceGetOutputNameInternal(device));
			if (ptr != null)
			{
				return new string(ptr);
			}
			return string.Empty;
		}

		// Token: 0x06005C39 RID: 23609
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_device_get_seat")]
		public static extern IntPtr DeviceGetSeat(IntPtr device);

		// Token: 0x06005C3A RID: 23610
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_device_has_capability")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool DeviceHasCapability(IntPtr device, DeviceCapability capability);

		// Token: 0x06005C3B RID: 23611
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_dispatch")]
		public static extern int Dispatch(IntPtr libinput);

		// Token: 0x06005C3C RID: 23612
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_get_device")]
		public static extern IntPtr GetDevice(IntPtr @event);

		// Token: 0x06005C3D RID: 23613
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_get_event")]
		public static extern IntPtr GetEvent(IntPtr libinput);

		// Token: 0x06005C3E RID: 23614
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_get_keyboard_event")]
		public static extern KeyboardEvent GetKeyboardEvent(IntPtr @event);

		// Token: 0x06005C3F RID: 23615
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_get_pointer_event")]
		public static extern PointerEvent GetPointerEvent(IntPtr @event);

		// Token: 0x06005C40 RID: 23616
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_get_type")]
		public static extern InputEventType GetEventType(IntPtr @event);

		// Token: 0x06005C41 RID: 23617
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_get_fd")]
		public static extern int GetFD(IntPtr libinput);

		// Token: 0x06005C42 RID: 23618
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_next_event_type")]
		public static extern InputEventType NextEventType(IntPtr libinput);

		// Token: 0x06005C43 RID: 23619
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_resume")]
		public static extern void Resume(IntPtr libinput);

		// Token: 0x06005C44 RID: 23620
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_suspend")]
		public static extern void Suspend(IntPtr libinput);

		// Token: 0x06005C45 RID: 23621
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_seat_get_logical_name")]
		public static extern IntPtr SeatGetLogicalNameInternal(IntPtr seat);

		// Token: 0x06005C46 RID: 23622 RVA: 0x000FA01C File Offset: 0x000F821C
		public unsafe static string SeatGetLogicalName(IntPtr seat)
		{
			return new string((sbyte*)((void*)LibInput.SeatGetLogicalNameInternal(seat)));
		}

		// Token: 0x06005C47 RID: 23623
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_seat_get_physical_name")]
		public static extern IntPtr SeatGetPhysicalNameInternal(IntPtr seat);

		// Token: 0x06005C48 RID: 23624 RVA: 0x000FA030 File Offset: 0x000F8230
		public unsafe static string SeatGetPhysicalName(IntPtr seat)
		{
			return new string((sbyte*)((void*)LibInput.SeatGetPhysicalNameInternal(seat)));
		}

		// Token: 0x0400B8EB RID: 47339
		internal const string lib = "libinput";
	}
}
