using System;

namespace FluxJpeg.Core.Decoder
{
	// Token: 0x0200007D RID: 125
	internal class JpegDecodeProgressChangedArgs : EventArgs
	{
		// Token: 0x040002C4 RID: 708
		public bool SizeReady;

		// Token: 0x040002C5 RID: 709
		public int Width;

		// Token: 0x040002C6 RID: 710
		public int Height;

		// Token: 0x040002C7 RID: 711
		public bool Abort;

		// Token: 0x040002C8 RID: 712
		public long ReadPosition;

		// Token: 0x040002C9 RID: 713
		public double DecodeProgress;
	}
}
