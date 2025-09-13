using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000053 RID: 83
	internal abstract class PngChunkSingle : PngChunk
	{
		// Token: 0x0600038C RID: 908 RVA: 0x0001335A File Offset: 0x0001155A
		public PngChunkSingle(string id, ImageInfo imgInfo) : base(id, imgInfo)
		{
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00013368 File Offset: 0x00011568
		public sealed override bool AllowsMultiple()
		{
			return false;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0001337C File Offset: 0x0001157C
		public override int GetHashCode()
		{
			int num = 1;
			return 31 * num + ((this.Id != null) ? this.Id.GetHashCode() : 0);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x000133AC File Offset: 0x000115AC
		public override bool Equals(object obj)
		{
			bool flag = obj is PngChunkSingle && this.Id != null;
			return flag && this.Id.Equals(((PngChunkSingle)obj).Id);
		}
	}
}
