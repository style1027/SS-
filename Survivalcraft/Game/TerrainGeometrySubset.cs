using System;
using Engine;

namespace Game
{
	// Token: 0x02000369 RID: 873
	public class TerrainGeometrySubset
	{
		// Token: 0x06001D6D RID: 7533 RVA: 0x0010DF5F File Offset: 0x0010C15F
		public TerrainGeometrySubset()
		{
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x0010DF7D File Offset: 0x0010C17D
		public TerrainGeometrySubset(DynamicArray<TerrainVertex> vertices, DynamicArray<int> indices)
		{
			this.Vertices = vertices;
			this.Indices = indices;
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x0010DFA9 File Offset: 0x0010C1A9
		public void Dispose()
		{
			this.Vertices = null;
			this.Indices = null;
		}

		// Token: 0x040014C2 RID: 5314
		public DynamicArray<TerrainVertex> Vertices = new DynamicArray<TerrainVertex>();

		// Token: 0x040014C3 RID: 5315
		public DynamicArray<int> Indices = new DynamicArray<int>();
	}
}
