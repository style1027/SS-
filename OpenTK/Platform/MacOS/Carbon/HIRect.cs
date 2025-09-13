using System;

namespace OpenTK.Platform.MacOS.Carbon
{
	// Token: 0x02000B32 RID: 2866
	internal struct HIRect
	{
		// Token: 0x06005AAE RID: 23214 RVA: 0x000F6638 File Offset: 0x000F4838
		public override string ToString()
		{
			return string.Format("Rect: [{0}, {1}, {2}, {3}]", new object[]
			{
				this.Origin.X,
				this.Origin.Y,
				this.Size.Width,
				this.Size.Height
			});
		}

		// Token: 0x0400B60B RID: 46603
		public HIPoint Origin;

		// Token: 0x0400B60C RID: 46604
		public HISize Size;
	}
}
