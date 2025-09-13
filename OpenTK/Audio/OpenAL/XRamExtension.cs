using System;
using System.Runtime.InteropServices;

namespace OpenTK.Audio.OpenAL
{
	// Token: 0x02000573 RID: 1395
	[CLSCompliant(true)]
	public sealed class XRamExtension
	{
		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06004512 RID: 17682 RVA: 0x000BE3B4 File Offset: 0x000BC5B4
		public bool IsInitialized
		{
			get
			{
				return this._valid;
			}
		}

		// Token: 0x06004513 RID: 17683 RVA: 0x000BE3BC File Offset: 0x000BC5BC
		public XRamExtension()
		{
			this._valid = false;
			if (!AL.IsExtensionPresent("EAX-RAM"))
			{
				return;
			}
			this.AL_EAX_RAM_SIZE = AL.GetEnumValue("AL_EAX_RAM_SIZE");
			this.AL_EAX_RAM_FREE = AL.GetEnumValue("AL_EAX_RAM_FREE");
			this.AL_STORAGE_AUTOMATIC = AL.GetEnumValue("AL_STORAGE_AUTOMATIC");
			this.AL_STORAGE_HARDWARE = AL.GetEnumValue("AL_STORAGE_HARDWARE");
			this.AL_STORAGE_ACCESSIBLE = AL.GetEnumValue("AL_STORAGE_ACCESSIBLE");
			if (this.AL_EAX_RAM_SIZE == 0 || this.AL_EAX_RAM_FREE == 0 || this.AL_STORAGE_AUTOMATIC == 0 || this.AL_STORAGE_HARDWARE == 0 || this.AL_STORAGE_ACCESSIBLE == 0)
			{
				return;
			}
			try
			{
				this.Imported_GetBufferMode = (XRamExtension.Delegate_GetBufferMode)Marshal.GetDelegateForFunctionPointer(AL.GetProcAddress("EAXGetBufferMode"), typeof(XRamExtension.Delegate_GetBufferMode));
				this.Imported_SetBufferMode = (XRamExtension.Delegate_SetBufferMode)Marshal.GetDelegateForFunctionPointer(AL.GetProcAddress("EAXSetBufferMode"), typeof(XRamExtension.Delegate_SetBufferMode));
			}
			catch (Exception)
			{
				return;
			}
			this._valid = true;
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06004514 RID: 17684 RVA: 0x000BE4C0 File Offset: 0x000BC6C0
		public int GetRamSize
		{
			get
			{
				return AL.Get((ALGetInteger)this.AL_EAX_RAM_SIZE);
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06004515 RID: 17685 RVA: 0x000BE4D0 File Offset: 0x000BC6D0
		public int GetRamFree
		{
			get
			{
				return AL.Get((ALGetInteger)this.AL_EAX_RAM_FREE);
			}
		}

		// Token: 0x06004516 RID: 17686 RVA: 0x000BE4E0 File Offset: 0x000BC6E0
		[CLSCompliant(false)]
		public bool SetBufferMode(int n, ref uint buffer, XRamExtension.XRamStorage mode)
		{
			switch (mode)
			{
			case XRamExtension.XRamStorage.Hardware:
				return this.Imported_SetBufferMode(n, ref buffer, this.AL_STORAGE_HARDWARE);
			case XRamExtension.XRamStorage.Accessible:
				return this.Imported_SetBufferMode(n, ref buffer, this.AL_STORAGE_ACCESSIBLE);
			default:
				return this.Imported_SetBufferMode(n, ref buffer, this.AL_STORAGE_AUTOMATIC);
			}
		}

		// Token: 0x06004517 RID: 17687 RVA: 0x000BE53C File Offset: 0x000BC73C
		[CLSCompliant(true)]
		public bool SetBufferMode(int n, ref int buffer, XRamExtension.XRamStorage mode)
		{
			uint num = (uint)buffer;
			return this.SetBufferMode(n, ref num, mode);
		}

		// Token: 0x06004518 RID: 17688 RVA: 0x000BE558 File Offset: 0x000BC758
		[CLSCompliant(false)]
		public XRamExtension.XRamStorage GetBufferMode(ref uint buffer)
		{
			int num = this.Imported_GetBufferMode(buffer, IntPtr.Zero);
			if (num == this.AL_STORAGE_ACCESSIBLE)
			{
				return XRamExtension.XRamStorage.Accessible;
			}
			if (num == this.AL_STORAGE_HARDWARE)
			{
				return XRamExtension.XRamStorage.Hardware;
			}
			return XRamExtension.XRamStorage.Automatic;
		}

		// Token: 0x06004519 RID: 17689 RVA: 0x000BE590 File Offset: 0x000BC790
		[CLSCompliant(true)]
		public XRamExtension.XRamStorage GetBufferMode(ref int buffer)
		{
			uint num = (uint)buffer;
			return this.GetBufferMode(ref num);
		}

		// Token: 0x04005006 RID: 20486
		private bool _valid;

		// Token: 0x04005007 RID: 20487
		private XRamExtension.Delegate_SetBufferMode Imported_SetBufferMode;

		// Token: 0x04005008 RID: 20488
		private XRamExtension.Delegate_GetBufferMode Imported_GetBufferMode;

		// Token: 0x04005009 RID: 20489
		private int AL_EAX_RAM_SIZE;

		// Token: 0x0400500A RID: 20490
		private int AL_EAX_RAM_FREE;

		// Token: 0x0400500B RID: 20491
		private int AL_STORAGE_AUTOMATIC;

		// Token: 0x0400500C RID: 20492
		private int AL_STORAGE_HARDWARE;

		// Token: 0x0400500D RID: 20493
		private int AL_STORAGE_ACCESSIBLE;

		// Token: 0x02000574 RID: 1396
		// (Invoke) Token: 0x0600451B RID: 17691
		private delegate bool Delegate_SetBufferMode(int n, ref uint buffers, int value);

		// Token: 0x02000575 RID: 1397
		// (Invoke) Token: 0x0600451F RID: 17695
		private delegate int Delegate_GetBufferMode(uint buffer, IntPtr value);

		// Token: 0x02000576 RID: 1398
		public enum XRamStorage : byte
		{
			// Token: 0x0400500F RID: 20495
			Automatic,
			// Token: 0x04005010 RID: 20496
			Hardware,
			// Token: 0x04005011 RID: 20497
			Accessible
		}
	}
}
