using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000370 RID: 880
	public struct TerrainVertex
	{
		// Token: 0x04001519 RID: 5401
		public float X;

		// Token: 0x0400151A RID: 5402
		public float Y;

		// Token: 0x0400151B RID: 5403
		public float Z;

		// Token: 0x0400151C RID: 5404
		public short Tx;

		// Token: 0x0400151D RID: 5405
		public short Ty;

		// Token: 0x0400151E RID: 5406
		public Color Color;

		// Token: 0x0400151F RID: 5407
		public static readonly VertexDeclaration VertexDeclaration = new VertexDeclaration(new VertexElement[]
		{
			new VertexElement(0, VertexElementFormat.Vector3, VertexElementSemantic.Position),
			new VertexElement(12, VertexElementFormat.NormalizedShort2, VertexElementSemantic.TextureCoordinate),
			new VertexElement(16, VertexElementFormat.NormalizedByte4, VertexElementSemantic.Color)
		});
	}
}
