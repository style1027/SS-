using System;
using System.Collections.Generic;
using System.Drawing;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B7C RID: 2940
	internal class LinuxDisplayDriver : DisplayDeviceBase
	{
		// Token: 0x06005BE0 RID: 23520 RVA: 0x000F8E18 File Offset: 0x000F7018
		public LinuxDisplayDriver(int fd)
		{
			this.FD = fd;
			this.UpdateDisplays(fd);
		}

		// Token: 0x06005BE1 RID: 23521 RVA: 0x000F8E3C File Offset: 0x000F703C
		internal unsafe static bool QueryDisplays(int fd, List<LinuxDisplay> displays)
		{
			bool flag = false;
			if (displays != null)
			{
				displays.Clear();
			}
			ModeRes* ptr = (ModeRes*)((void*)Drm.ModeGetResources(fd));
			if (ptr == null)
			{
				return false;
			}
			ModeConnector* ptr2 = null;
			for (int i = 0; i < ptr->count_connectors; i++)
			{
				ptr2 = (ModeConnector*)((void*)Drm.ModeGetConnector(fd, ptr->connectors[i]));
				if (ptr2 != null)
				{
					bool flag2 = false;
					LinuxDisplay item = null;
					try
					{
						if (ptr2->connection == ModeConnection.Connected && ptr2->count_modes > 0)
						{
							flag2 = LinuxDisplayDriver.QueryDisplay(fd, ptr2, out item);
							flag = (flag || flag2);
						}
					}
					catch (Exception)
					{
					}
					if (flag2 && displays != null)
					{
						displays.Add(item);
					}
					else
					{
						Drm.ModeFreeConnector((IntPtr)((void*)ptr2));
						ptr2 = null;
					}
				}
			}
			return flag;
		}

		// Token: 0x06005BE2 RID: 23522 RVA: 0x000F8EF8 File Offset: 0x000F70F8
		private void UpdateDisplays(int fd)
		{
			lock (this)
			{
				this.AvailableDevices.Clear();
				this.DisplayIds.Clear();
				List<LinuxDisplay> list = new List<LinuxDisplay>();
				if (LinuxDisplayDriver.QueryDisplays(fd, list))
				{
					foreach (LinuxDisplay display in list)
					{
						this.AddDisplay(display);
					}
				}
				int count = this.AvailableDevices.Count;
			}
		}

		// Token: 0x06005BE3 RID: 23523 RVA: 0x000F8F94 File Offset: 0x000F7194
		private unsafe static ModeEncoder* GetEncoder(int fd, ModeConnector* c)
		{
			ModeEncoder* ptr = null;
			int num = 0;
			while (num < c->count_encoders && ptr == null)
			{
				ModeEncoder* ptr2 = (ModeEncoder*)((void*)Drm.ModeGetEncoder(fd, c->encoders[num]));
				if (ptr2 != null)
				{
					if (ptr2->encoder_id == c->encoder_id)
					{
						ptr = ptr2;
					}
					else
					{
						Drm.ModeFreeEncoder((IntPtr)((void*)ptr2));
					}
				}
				num++;
			}
			UIntPtr uintPtr = (UIntPtr)0;
			return ptr;
		}

		// Token: 0x06005BE4 RID: 23524 RVA: 0x000F8FFC File Offset: 0x000F71FC
		private unsafe static ModeCrtc* GetCrtc(int fd, ModeEncoder* encoder)
		{
			ModeCrtc* result = (ModeCrtc*)((void*)Drm.ModeGetCrtc(fd, encoder->crtc_id));
			UIntPtr uintPtr = (UIntPtr)0;
			return result;
		}

		// Token: 0x06005BE5 RID: 23525 RVA: 0x000F9024 File Offset: 0x000F7224
		private unsafe static void GetModes(LinuxDisplay display, DisplayResolution[] modes, out DisplayResolution current)
		{
			int count_modes = display.pConnector->count_modes;
			for (int i = 0; i < count_modes; i++)
			{
				ModeInfo* ptr = display.pConnector->modes + i;
				if (ptr != null)
				{
					DisplayResolution displayResolution = LinuxDisplayDriver.GetDisplayResolution(ptr);
					modes[i] = displayResolution;
				}
			}
			if (display.pCrtc->mode_valid != 0)
			{
				ModeInfo mode = display.pCrtc->mode;
				current = LinuxDisplayDriver.GetDisplayResolution(&mode);
				return;
			}
			current = LinuxDisplayDriver.GetDisplayResolution(display.pConnector->modes);
		}

		// Token: 0x06005BE6 RID: 23526 RVA: 0x000F90A8 File Offset: 0x000F72A8
		private Rectangle GetBounds(DisplayResolution current)
		{
			int x = (this.AvailableDevices.Count == 0) ? 0 : this.AvailableDevices[this.AvailableDevices.Count - 1].Bounds.Right;
			int y = 0;
			return new Rectangle(x, y, current.Width, current.Height);
		}

		// Token: 0x06005BE7 RID: 23527 RVA: 0x000F9100 File Offset: 0x000F7300
		private void UpdateDisplayIndices(LinuxDisplay display, DisplayDevice device)
		{
			if (!this.DisplayIds.ContainsKey(display.Id))
			{
				this.DisplayIds.Add(display.Id, this.AvailableDevices.Count);
			}
			int num = this.DisplayIds[display.Id];
			if (num >= this.AvailableDevices.Count)
			{
				this.AvailableDevices.Add(device);
				return;
			}
			this.AvailableDevices[num] = device;
		}

		// Token: 0x06005BE8 RID: 23528 RVA: 0x000F9178 File Offset: 0x000F7378
		private unsafe static bool QueryDisplay(int fd, ModeConnector* c, out LinuxDisplay display)
		{
			display = null;
			ModeEncoder* encoder = LinuxDisplayDriver.GetEncoder(fd, c);
			if (encoder == null)
			{
				return false;
			}
			ModeCrtc* crtc = LinuxDisplayDriver.GetCrtc(fd, encoder);
			if (crtc == null)
			{
				return false;
			}
			display = new LinuxDisplay(fd, (IntPtr)((void*)c), (IntPtr)((void*)encoder), (IntPtr)((void*)crtc));
			return true;
		}

		// Token: 0x06005BE9 RID: 23529 RVA: 0x000F91C4 File Offset: 0x000F73C4
		private unsafe void AddDisplay(LinuxDisplay display)
		{
			DisplayResolution[] array = new DisplayResolution[display.pConnector->count_modes];
			DisplayResolution displayResolution;
			LinuxDisplayDriver.GetModes(display, array, out displayResolution);
			bool flag = this.AvailableDevices.Count == 0;
			DisplayDevice displayDevice = new DisplayDevice(displayResolution, flag, array, this.GetBounds(displayResolution), display);
			if (flag)
			{
				this.Primary = displayDevice;
			}
			this.UpdateDisplayIndices(display, displayDevice);
		}

		// Token: 0x06005BEA RID: 23530 RVA: 0x000F9220 File Offset: 0x000F7420
		private unsafe static DisplayResolution GetDisplayResolution(ModeInfo* mode)
		{
			return new DisplayResolution(0, 0, (int)mode->hdisplay, (int)mode->vdisplay, 32, (float)mode->vrefresh);
		}

		// Token: 0x06005BEB RID: 23531 RVA: 0x000F9240 File Offset: 0x000F7440
		private unsafe static ModeInfo* GetModeInfo(LinuxDisplay display, DisplayResolution resolution)
		{
			for (int i = 0; i < display.pConnector->count_modes; i++)
			{
				ModeInfo* ptr = display.pConnector->modes + i;
				if (ptr != null && (int)ptr->hdisplay == resolution.Width && (int)ptr->vdisplay == resolution.Height)
				{
					return ptr;
				}
			}
			return null;
		}

		// Token: 0x06005BEC RID: 23532 RVA: 0x000F92A0 File Offset: 0x000F74A0
		public unsafe override bool TryChangeResolution(DisplayDevice device, DisplayResolution resolution)
		{
			LinuxDisplay linuxDisplay = (LinuxDisplay)device.Id;
			ModeInfo* modeInfo = LinuxDisplayDriver.GetModeInfo(linuxDisplay, resolution);
			int connector_id = linuxDisplay.pConnector->connector_id;
			return modeInfo != null && Drm.ModeSetCrtc(this.FD, linuxDisplay.Id, 0, 0, 0, &connector_id, 1, modeInfo) == 0;
		}

		// Token: 0x06005BED RID: 23533 RVA: 0x000F92F0 File Offset: 0x000F74F0
		public unsafe override bool TryRestoreResolution(DisplayDevice device)
		{
			LinuxDisplay linuxDisplay = (LinuxDisplay)device.Id;
			ModeInfo originalMode = linuxDisplay.OriginalMode;
			int connector_id = linuxDisplay.pConnector->connector_id;
			return Drm.ModeSetCrtc(this.FD, linuxDisplay.Id, 0, 0, 0, &connector_id, 1, &originalMode) == 0;
		}

		// Token: 0x0400B89B RID: 47259
		private readonly int FD;

		// Token: 0x0400B89C RID: 47260
		private readonly Dictionary<int, int> DisplayIds = new Dictionary<int, int>();
	}
}
