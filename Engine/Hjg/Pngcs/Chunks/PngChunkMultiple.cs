using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200004E RID: 78
	internal abstract class PngChunkMultiple : PngChunk
	{
		// Token: 0x06000354 RID: 852 RVA: 0x000128F6 File Offset: 0x00010AF6
		internal PngChunkMultiple(string id, ImageInfo imgInfo) : base(id, imgInfo)
		{
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00012904 File Offset: 0x00010B04
		public sealed override bool AllowsMultiple()
		{
			return true;
		}
	}
}
