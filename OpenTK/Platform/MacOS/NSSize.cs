using System;
using System.Drawing;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B65 RID: 2917
	internal struct NSSize
	{
		// Token: 0x06005B68 RID: 23400 RVA: 0x000F7EB0 File Offset: 0x000F60B0
		public static implicit operator NSSize(SizeF s)
		{
			return new NSSize
			{
				Width = s.Width,
				Height = s.Height
			};
		}

		// Token: 0x06005B69 RID: 23401 RVA: 0x000F7EF0 File Offset: 0x000F60F0
		public static implicit operator SizeF(NSSize s)
		{
			return new SizeF(s.Width, s.Height);
		}

		// Token: 0x0400B7EC RID: 47084
		public NSFloat Width;

		// Token: 0x0400B7ED RID: 47085
		public NSFloat Height;
	}
}
