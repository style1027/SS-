using System;
using System.Drawing;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B66 RID: 2918
	internal struct NSRect
	{
		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06005B6A RID: 23402 RVA: 0x000F7F14 File Offset: 0x000F6114
		public NSFloat Width
		{
			get
			{
				return this.Size.Width;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06005B6B RID: 23403 RVA: 0x000F7F24 File Offset: 0x000F6124
		public NSFloat Height
		{
			get
			{
				return this.Size.Height;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06005B6C RID: 23404 RVA: 0x000F7F34 File Offset: 0x000F6134
		public NSFloat X
		{
			get
			{
				return this.Location.X;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06005B6D RID: 23405 RVA: 0x000F7F44 File Offset: 0x000F6144
		public NSFloat Y
		{
			get
			{
				return this.Location.Y;
			}
		}

		// Token: 0x06005B6E RID: 23406 RVA: 0x000F7F54 File Offset: 0x000F6154
		public static implicit operator NSRect(RectangleF s)
		{
			return new NSRect
			{
				Location = s.Location,
				Size = s.Size
			};
		}

		// Token: 0x06005B6F RID: 23407 RVA: 0x000F7F90 File Offset: 0x000F6190
		public static implicit operator RectangleF(NSRect s)
		{
			return new RectangleF(s.Location, s.Size);
		}

		// Token: 0x0400B7EE RID: 47086
		public NSPoint Location;

		// Token: 0x0400B7EF RID: 47087
		public NSSize Size;
	}
}
