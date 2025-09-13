using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B99 RID: 2969
	internal struct PointerEvent
	{
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06005C59 RID: 23641 RVA: 0x000FA118 File Offset: 0x000F8318
		public IntPtr BaseEvent
		{
			get
			{
				return PointerEvent.GetBaseEvent(this.@event);
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06005C5A RID: 23642 RVA: 0x000FA128 File Offset: 0x000F8328
		public IntPtr Event
		{
			get
			{
				return this.@event;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06005C5B RID: 23643 RVA: 0x000FA130 File Offset: 0x000F8330
		public uint Time
		{
			get
			{
				return PointerEvent.GetTime(this.@event);
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06005C5C RID: 23644 RVA: 0x000FA140 File Offset: 0x000F8340
		public EvdevButton Button
		{
			get
			{
				return (EvdevButton)PointerEvent.GetButton(this.@event);
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06005C5D RID: 23645 RVA: 0x000FA150 File Offset: 0x000F8350
		public uint ButtonCount
		{
			get
			{
				return PointerEvent.GetButtonCount(this.@event);
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06005C5E RID: 23646 RVA: 0x000FA160 File Offset: 0x000F8360
		public ButtonState ButtonState
		{
			get
			{
				return PointerEvent.GetButtonState(this.@event);
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06005C5F RID: 23647 RVA: 0x000FA170 File Offset: 0x000F8370
		public PointerAxis Axis
		{
			get
			{
				return PointerEvent.GetAxis(this.@event);
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06005C60 RID: 23648 RVA: 0x000FA180 File Offset: 0x000F8380
		public Fixed24 AxisValue
		{
			get
			{
				return PointerEvent.GetAxisValue(this.@event);
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06005C61 RID: 23649 RVA: 0x000FA190 File Offset: 0x000F8390
		public Fixed24 DeltaX
		{
			get
			{
				return PointerEvent.GetDX(this.@event);
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06005C62 RID: 23650 RVA: 0x000FA1A0 File Offset: 0x000F83A0
		public Fixed24 DeltaY
		{
			get
			{
				return PointerEvent.GetDY(this.@event);
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06005C63 RID: 23651 RVA: 0x000FA1B0 File Offset: 0x000F83B0
		public Fixed24 X
		{
			get
			{
				return PointerEvent.GetAbsX(this.@event);
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06005C64 RID: 23652 RVA: 0x000FA1C0 File Offset: 0x000F83C0
		public Fixed24 Y
		{
			get
			{
				return PointerEvent.GetAbsY(this.@event);
			}
		}

		// Token: 0x06005C65 RID: 23653 RVA: 0x000FA1D0 File Offset: 0x000F83D0
		public Fixed24 TransformedX(int width)
		{
			return PointerEvent.GetAbsXTransformed(this.@event, width);
		}

		// Token: 0x06005C66 RID: 23654 RVA: 0x000FA1E0 File Offset: 0x000F83E0
		public Fixed24 TransformedY(int height)
		{
			return PointerEvent.GetAbsYTransformed(this.@event, height);
		}

		// Token: 0x06005C67 RID: 23655
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_time")]
		private static extern uint GetTime(IntPtr @event);

		// Token: 0x06005C68 RID: 23656
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_base_event")]
		private static extern IntPtr GetBaseEvent(IntPtr @event);

		// Token: 0x06005C69 RID: 23657
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_seat_key_count")]
		private static extern uint GetSeatKeyCount(IntPtr @event);

		// Token: 0x06005C6A RID: 23658
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_button")]
		private static extern uint GetButton(IntPtr @event);

		// Token: 0x06005C6B RID: 23659
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_seat_button_count")]
		private static extern uint GetButtonCount(IntPtr @event);

		// Token: 0x06005C6C RID: 23660
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_button_state")]
		private static extern ButtonState GetButtonState(IntPtr @event);

		// Token: 0x06005C6D RID: 23661
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_axis")]
		private static extern PointerAxis GetAxis(IntPtr @event);

		// Token: 0x06005C6E RID: 23662
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_axis_value")]
		private static extern Fixed24 GetAxisValue(IntPtr @event);

		// Token: 0x06005C6F RID: 23663
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_dx")]
		private static extern Fixed24 GetDX(IntPtr @event);

		// Token: 0x06005C70 RID: 23664
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_dy")]
		private static extern Fixed24 GetDY(IntPtr @event);

		// Token: 0x06005C71 RID: 23665
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_absolute_x")]
		private static extern Fixed24 GetAbsX(IntPtr @event);

		// Token: 0x06005C72 RID: 23666
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_absolute_y")]
		private static extern Fixed24 GetAbsY(IntPtr @event);

		// Token: 0x06005C73 RID: 23667
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_absolute_x_transformed")]
		private static extern Fixed24 GetAbsXTransformed(IntPtr @event, int width);

		// Token: 0x06005C74 RID: 23668
		[DllImport("libinput", CallingConvention = CallingConvention.Cdecl, EntryPoint = "libinput_event_pointer_get_absolute_y_transformed")]
		private static extern Fixed24 GetAbsYTransformed(IntPtr @event, int height);

		// Token: 0x0400B90B RID: 47371
		private IntPtr @event;
	}
}
