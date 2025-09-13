using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenTK.Graphics;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000130 RID: 304
	internal class X11GraphicsMode
	{
		// Token: 0x06000AB7 RID: 2743 RVA: 0x00021644 File Offset: 0x0001F844
		public GraphicsMode SelectGraphicsMode(GraphicsMode desired_mode, out IntPtr visual, out IntPtr fbconfig)
		{
			GraphicsMode mode = new GraphicsMode(desired_mode);
			visual = IntPtr.Zero;
			fbconfig = IntPtr.Zero;
			IntPtr defaultDisplay = API.DefaultDisplay;
			for (;;)
			{
				fbconfig = this.SelectFBConfig(mode);
				if (fbconfig != IntPtr.Zero)
				{
					visual = Glx.GetVisualFromFBConfig(defaultDisplay, fbconfig);
				}
				if (visual == IntPtr.Zero)
				{
					visual = this.SelectVisual(mode);
				}
				if (visual == IntPtr.Zero && !Utilities.RelaxGraphicsMode(ref mode))
				{
					break;
				}
				if (!(visual == IntPtr.Zero))
				{
					goto Block_5;
				}
			}
			throw new GraphicsModeException("Requested GraphicsMode not available.");
			Block_5:
			XVisualInfo xvisualInfo = (XVisualInfo)Marshal.PtrToStructure(visual, typeof(XVisualInfo));
			return X11GraphicsMode.CreateGraphicsMode(defaultDisplay, ref xvisualInfo);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00021724 File Offset: 0x0001F924
		private static GraphicsMode CreateGraphicsMode(IntPtr display, ref XVisualInfo info)
		{
			int alpha;
			Glx.GetConfig(display, ref info, GLXAttribute.ALPHA_SIZE, out alpha);
			int red;
			Glx.GetConfig(display, ref info, GLXAttribute.RED_SIZE, out red);
			int green;
			Glx.GetConfig(display, ref info, GLXAttribute.GREEN_SIZE, out green);
			int blue;
			Glx.GetConfig(display, ref info, GLXAttribute.BLUE_SIZE, out blue);
			int alpha2;
			Glx.GetConfig(display, ref info, GLXAttribute.ACCUM_ALPHA_SIZE, out alpha2);
			int red2;
			Glx.GetConfig(display, ref info, GLXAttribute.ACCUM_RED_SIZE, out red2);
			int green2;
			Glx.GetConfig(display, ref info, GLXAttribute.ACCUM_GREEN_SIZE, out green2);
			int blue2;
			Glx.GetConfig(display, ref info, GLXAttribute.ACCUM_BLUE_SIZE, out blue2);
			int depth;
			Glx.GetConfig(display, ref info, GLXAttribute.DEPTH_SIZE, out depth);
			int stencil;
			Glx.GetConfig(display, ref info, GLXAttribute.STENCIL_SIZE, out stencil);
			int samples;
			Glx.GetConfig(display, ref info, GLXAttribute.SAMPLES, out samples);
			int num;
			Glx.GetConfig(display, ref info, GLXAttribute.DOUBLEBUFFER, out num);
			int num2;
			Glx.GetConfig(display, ref info, GLXAttribute.STEREO, out num2);
			return new GraphicsMode(new IntPtr?(info.VisualID), new ColorFormat(red, green, blue, alpha), depth, stencil, samples, new ColorFormat(red2, green2, blue2, alpha2), num + 1, num2 != 0);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00021808 File Offset: 0x0001FA08
		private unsafe IntPtr SelectFBConfig(GraphicsMode mode)
		{
			List<int> list = new List<int>();
			if (mode.ColorFormat.BitsPerPixel > 0)
			{
				if (!mode.ColorFormat.IsIndexed)
				{
					list.Add(32785);
					list.Add(1);
				}
				list.Add(8);
				list.Add(mode.ColorFormat.Red);
				list.Add(9);
				list.Add(mode.ColorFormat.Green);
				list.Add(10);
				list.Add(mode.ColorFormat.Blue);
				list.Add(11);
				list.Add(mode.ColorFormat.Alpha);
			}
			if (mode.Depth > 0)
			{
				list.Add(12);
				list.Add(mode.Depth);
			}
			if (mode.Buffers > 1)
			{
				list.Add(5);
				list.Add(1);
			}
			if (mode.Stereo)
			{
				list.Add(13);
				list.Add(mode.Stereo ? 1 : 0);
			}
			if (mode.AccumulatorFormat.BitsPerPixel > 0)
			{
				list.Add(17);
				list.Add(mode.AccumulatorFormat.Alpha);
				list.Add(16);
				list.Add(mode.AccumulatorFormat.Blue);
				list.Add(15);
				list.Add(mode.AccumulatorFormat.Green);
				list.Add(14);
				list.Add(mode.AccumulatorFormat.Red);
			}
			if (mode.Samples > 0)
			{
				list.Add(100000);
				list.Add(1);
				list.Add(100001);
				list.Add(mode.Samples);
			}
			if (mode.Stereo)
			{
				list.Add(6);
				list.Add(1);
			}
			list.Add(0);
			IntPtr defaultDisplay = API.DefaultDisplay;
			IntPtr result = IntPtr.Zero;
			using (new XLock(defaultDisplay))
			{
				try
				{
					int num = Functions.XDefaultScreen(defaultDisplay);
					Functions.XRootWindow(defaultDisplay, num);
					int num2;
					IntPtr* ptr = Glx.ChooseFBConfig(defaultDisplay, num, list.ToArray(), out num2);
					if (num2 > 0 && ptr != null)
					{
						result = *ptr;
						Functions.XFree((IntPtr)((void*)ptr));
					}
				}
				catch (EntryPointNotFoundException)
				{
				}
			}
			return result;
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00021A78 File Offset: 0x0001FC78
		private IntPtr SelectVisual(GraphicsMode mode)
		{
			List<int> list = new List<int>();
			if (mode.ColorFormat.BitsPerPixel > 0)
			{
				if (!mode.ColorFormat.IsIndexed)
				{
					list.Add(4);
				}
				list.Add(8);
				list.Add(mode.ColorFormat.Red);
				list.Add(9);
				list.Add(mode.ColorFormat.Green);
				list.Add(10);
				list.Add(mode.ColorFormat.Blue);
				list.Add(11);
				list.Add(mode.ColorFormat.Alpha);
			}
			if (mode.Depth > 0)
			{
				list.Add(12);
				list.Add(mode.Depth);
			}
			if (mode.Buffers > 1)
			{
				list.Add(5);
			}
			if (mode.Stencil > 1)
			{
				list.Add(13);
				list.Add(mode.Stencil);
			}
			if (mode.AccumulatorFormat.BitsPerPixel > 0)
			{
				list.Add(17);
				list.Add(mode.AccumulatorFormat.Alpha);
				list.Add(16);
				list.Add(mode.AccumulatorFormat.Blue);
				list.Add(15);
				list.Add(mode.AccumulatorFormat.Green);
				list.Add(14);
				list.Add(mode.AccumulatorFormat.Red);
			}
			if (mode.Samples > 0)
			{
				list.Add(100000);
				list.Add(1);
				list.Add(100001);
				list.Add(mode.Samples);
			}
			if (mode.Stereo)
			{
				list.Add(6);
			}
			list.Add(0);
			IntPtr defaultDisplay = API.DefaultDisplay;
			IntPtr result;
			using (new XLock(defaultDisplay))
			{
				result = Glx.ChooseVisual(defaultDisplay, Functions.XDefaultScreen(defaultDisplay), list.ToArray());
			}
			return result;
		}
	}
}
