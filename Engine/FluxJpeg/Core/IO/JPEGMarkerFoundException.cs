using System;

namespace FluxJpeg.Core.IO
{
	// Token: 0x02000071 RID: 113
	internal class JPEGMarkerFoundException : Exception
	{
		// Token: 0x0600044B RID: 1099 RVA: 0x0001737B File Offset: 0x0001557B
		public JPEGMarkerFoundException(byte marker)
		{
			this.Marker = marker;
		}

		// Token: 0x0400028C RID: 652
		public byte Marker;
	}
}
