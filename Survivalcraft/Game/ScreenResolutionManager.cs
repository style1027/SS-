using System;
using Engine;

namespace Game
{
	// Token: 0x0200019E RID: 414
	public static class ScreenResolutionManager
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x0006DEA4 File Offset: 0x0006C0A4
		// (set) Token: 0x06000AB1 RID: 2737 RVA: 0x0006DEAB File Offset: 0x0006C0AB
		public static float ApproximateScreenDpi { get; set; } = 0.5f * (float)(Window.ScreenSize.X / Window.Size.X + Window.ScreenSize.Y / Window.Size.Y);

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x0006DEB3 File Offset: 0x0006C0B3
		public static float ApproximateScreenInches
		{
			get
			{
				return MathUtils.Sqrt((float)(Window.ScreenSize.X * Window.ScreenSize.X + Window.ScreenSize.Y * Window.ScreenSize.Y)) / ScreenResolutionManager.ApproximateScreenDpi;
			}
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0006DEEC File Offset: 0x0006C0EC
		static ScreenResolutionManager()
		{
			ScreenResolutionManager.ApproximateScreenDpi = MathUtils.Clamp(ScreenResolutionManager.ApproximateScreenDpi, 96f, 800f);
		}
	}
}
