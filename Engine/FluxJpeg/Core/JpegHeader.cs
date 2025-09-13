using System;
using System.Text;

namespace FluxJpeg.Core
{
	// Token: 0x02000066 RID: 102
	internal class JpegHeader
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x000167D1 File Offset: 0x000149D1
		public new string ToString
		{
			get
			{
				return Encoding.UTF8.GetString(this.Data, 0, this.Data.Length);
			}
		}

		// Token: 0x0400023F RID: 575
		public byte Marker;

		// Token: 0x04000240 RID: 576
		public byte[] Data;

		// Token: 0x04000241 RID: 577
		internal bool IsJFIF;
	}
}
