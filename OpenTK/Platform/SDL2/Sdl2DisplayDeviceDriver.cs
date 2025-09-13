using System;
using System.Collections.Generic;
using System.Drawing;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005A0 RID: 1440
	internal class Sdl2DisplayDeviceDriver : DisplayDeviceBase
	{
		// Token: 0x06004607 RID: 17927 RVA: 0x000C0A4C File Offset: 0x000BEC4C
		public Sdl2DisplayDeviceDriver()
		{
			int numVideoDisplays = SDL.GetNumVideoDisplays();
			for (int i = 0; i < numVideoDisplays; i++)
			{
				Rect rect;
				SDL.GetDisplayBounds(i, out rect);
				DisplayMode displayMode;
				SDL.GetCurrentDisplayMode(i, out displayMode);
				List<DisplayResolution> list = new List<DisplayResolution>();
				int numDisplayModes = SDL.GetNumDisplayModes(i);
				for (int j = 0; j < numDisplayModes; j++)
				{
					DisplayMode displayMode2;
					SDL.GetDisplayMode(i, j, out displayMode2);
					list.Add(new DisplayResolution(rect.X, rect.Y, displayMode2.Width, displayMode2.Height, this.TranslateFormat(displayMode2.Format), (float)displayMode2.RefreshRate));
				}
				DisplayResolution currentResolution = new DisplayResolution(rect.X, rect.Y, displayMode.Width, displayMode.Height, this.TranslateFormat(displayMode.Format), (float)displayMode.RefreshRate);
				DisplayDevice displayDevice = new DisplayDevice(currentResolution, i == 0, list, this.TranslateBounds(rect), i);
				this.AvailableDevices.Add(displayDevice);
				if (i == 0)
				{
					this.Primary = displayDevice;
				}
			}
		}

		// Token: 0x06004608 RID: 17928 RVA: 0x000C0B60 File Offset: 0x000BED60
		private int TranslateFormat(uint format)
		{
			int result;
			uint num;
			uint num2;
			uint num3;
			uint num4;
			SDL.PixelFormatEnumToMasks(format, out result, out num, out num2, out num3, out num4);
			return result;
		}

		// Token: 0x06004609 RID: 17929 RVA: 0x000C0B80 File Offset: 0x000BED80
		private Rectangle TranslateBounds(Rect rect)
		{
			return new Rectangle(rect.X, rect.Y, rect.Width, rect.Height);
		}

		// Token: 0x0600460A RID: 17930 RVA: 0x000C0BA4 File Offset: 0x000BEDA4
		public override bool TryChangeResolution(DisplayDevice device, DisplayResolution resolution)
		{
			Sdl2Factory.UseFullscreenDesktop = false;
			return true;
		}

		// Token: 0x0600460B RID: 17931 RVA: 0x000C0BB0 File Offset: 0x000BEDB0
		public override bool TryRestoreResolution(DisplayDevice device)
		{
			Sdl2Factory.UseFullscreenDesktop = true;
			return true;
		}
	}
}
