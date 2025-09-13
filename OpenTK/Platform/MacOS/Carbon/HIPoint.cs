using System;

namespace OpenTK.Platform.MacOS.Carbon
{
	// Token: 0x02000B30 RID: 2864
	internal struct HIPoint
	{
		// Token: 0x06005AAC RID: 23212 RVA: 0x000F661C File Offset: 0x000F481C
		public HIPoint(float x, float y)
		{
			this.X = x;
			this.Y = y;
		}

		// Token: 0x06005AAD RID: 23213 RVA: 0x000F662C File Offset: 0x000F482C
		public HIPoint(double x, double y)
		{
			this = new HIPoint((float)x, (float)y);
		}

		// Token: 0x0400B607 RID: 46599
		public float X;

		// Token: 0x0400B608 RID: 46600
		public float Y;
	}
}
