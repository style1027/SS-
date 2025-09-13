using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B98 RID: 2968
	internal struct KeyboardEvent
	{
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06005C4E RID: 23630 RVA: 0x000FA0C0 File Offset: 0x000F82C0
		public IntPtr BaseEvent
		{
			get
			{
				return KeyboardEvent.GetBaseEvent(this.@event);
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06005C4F RID: 23631 RVA: 0x000FA0D0 File Offset: 0x000F82D0
		public IntPtr Event
		{
			get
			{
				return this.@event;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06005C50 RID: 23632 RVA: 0x000FA0D8 File Offset: 0x000F82D8
		public uint Time
		{
			get
			{
				return KeyboardEvent.GetTime(this.@event);
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06005C51 RID: 23633 RVA: 0x000FA0E8 File Offset: 0x000F82E8
		public uint Key
		{
			get
			{
				return KeyboardEvent.GetKey(this.@event);
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06005C52 RID: 23634 RVA: 0x000FA0F8 File Offset: 0x000F82F8
		public uint KeyCount
		{
			get
			{
				return KeyboardEvent.GetSeatKeyCount(this.@event);
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06005C53 RID: 23635 RVA: 0x000FA108 File Offset: 0x000F8308
		public KeyState KeyState
		{
			get
			{
				return KeyboardEvent.GetKeyState(this.@event);
			}
		}

		// Token: 0x06005C54 RID: 23636
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_keyboard_get_time")]
		private static extern uint GetTime(IntPtr @event);

		// Token: 0x06005C55 RID: 23637
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_keyboard_get_base_event")]
		private static extern IntPtr GetBaseEvent(IntPtr @event);

		// Token: 0x06005C56 RID: 23638
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_keyboard_get_seat_key_count")]
		private static extern uint GetSeatKeyCount(IntPtr @event);

		// Token: 0x06005C57 RID: 23639
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_keyboard_get_key")]
		private static extern uint GetKey(IntPtr @event);

		// Token: 0x06005C58 RID: 23640
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_keyboard_get_key_state")]
		private static extern KeyState GetKeyState(IntPtr @event);

		// Token: 0x0400B90A RID: 47370
		private IntPtr @event;
	}
}
