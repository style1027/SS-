using System;
using System.Drawing;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B64 RID: 2916
	internal struct NSPoint
	{
		// Token: 0x06005B66 RID: 23398 RVA: 0x000F7E4C File Offset: 0x000F604C
		public static implicit operator NSPoint(PointF p)
		{
			return new NSPoint
			{
				X = p.X,
				Y = p.Y
			};
		}

		// Token: 0x06005B67 RID: 23399 RVA: 0x000F7E8C File Offset: 0x000F608C
		public static implicit operator PointF(NSPoint s)
		{
			return new PointF(s.X, s.Y);
		}

		// Token: 0x0400B7EA RID: 47082
		public NSFloat X;

		// Token: 0x0400B7EB RID: 47083
		public NSFloat Y;
	}
}
