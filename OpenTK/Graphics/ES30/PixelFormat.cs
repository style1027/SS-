using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x0200087D RID: 2173
	public enum PixelFormat
	{
		// Token: 0x04008B0E RID: 35598
		UnsignedShort = 5123,
		// Token: 0x04008B0F RID: 35599
		UnsignedInt = 5125,
		// Token: 0x04008B10 RID: 35600
		ColorIndex = 6400,
		// Token: 0x04008B11 RID: 35601
		StencilIndex,
		// Token: 0x04008B12 RID: 35602
		DepthComponent,
		// Token: 0x04008B13 RID: 35603
		Red,
		// Token: 0x04008B14 RID: 35604
		RedExt = 6403,
		// Token: 0x04008B15 RID: 35605
		Green,
		// Token: 0x04008B16 RID: 35606
		Blue,
		// Token: 0x04008B17 RID: 35607
		Alpha,
		// Token: 0x04008B18 RID: 35608
		Rgb,
		// Token: 0x04008B19 RID: 35609
		Rgba,
		// Token: 0x04008B1A RID: 35610
		Luminance,
		// Token: 0x04008B1B RID: 35611
		LuminanceAlpha,
		// Token: 0x04008B1C RID: 35612
		R = 8194,
		// Token: 0x04008B1D RID: 35613
		AbgrExt = 32768,
		// Token: 0x04008B1E RID: 35614
		CmykExt = 32780,
		// Token: 0x04008B1F RID: 35615
		CmykaExt,
		// Token: 0x04008B20 RID: 35616
		Ycrcb422Sgix = 33211,
		// Token: 0x04008B21 RID: 35617
		Ycrcb444Sgix,
		// Token: 0x04008B22 RID: 35618
		Rg = 33319,
		// Token: 0x04008B23 RID: 35619
		RgInteger,
		// Token: 0x04008B24 RID: 35620
		DepthStencil = 34041,
		// Token: 0x04008B25 RID: 35621
		RedInteger = 36244,
		// Token: 0x04008B26 RID: 35622
		RgbInteger = 36248,
		// Token: 0x04008B27 RID: 35623
		RgbaInteger
	}
}
