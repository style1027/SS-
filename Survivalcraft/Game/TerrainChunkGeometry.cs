using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000361 RID: 865
	public class TerrainChunkGeometry
	{
		// Token: 0x020006DB RID: 1755
		public class Buffer : IDisposable
		{
			// Token: 0x0600307D RID: 12413 RVA: 0x00166E6F File Offset: 0x0016506F
			public void Dispose()
			{
				Utilities.Dispose<VertexBuffer>(ref this.VertexBuffer);
				Utilities.Dispose<IndexBuffer>(ref this.IndexBuffer);
			}

			// Token: 0x040022E1 RID: 8929
			public VertexBuffer VertexBuffer;

			// Token: 0x040022E2 RID: 8930
			public IndexBuffer IndexBuffer;

			// Token: 0x040022E3 RID: 8931
			public Texture2D Texture;

			// Token: 0x040022E4 RID: 8932
			public int[] SubsetIndexBufferStarts = new int[7];

			// Token: 0x040022E5 RID: 8933
			public int[] SubsetIndexBufferEnds = new int[7];

			// Token: 0x040022E6 RID: 8934
			public int[] SubsetVertexBufferStarts = new int[7];
		}
	}
}
