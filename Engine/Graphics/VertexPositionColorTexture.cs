using System;

namespace Engine.Graphics
{
	// Token: 0x02000150 RID: 336
	public struct VertexPositionColorTexture
	{
		// Token: 0x06000C73 RID: 3187 RVA: 0x0003E282 File Offset: 0x0003C482
		public VertexPositionColorTexture(Vector3 position, Color color, Vector2 texCoord)
		{
			this.Position = position;
			this.Color = color;
			this.TexCoord = texCoord;
		}

		// Token: 0x040005D9 RID: 1497
		public static readonly VertexDeclaration VertexDeclaration = new VertexDeclaration(new VertexElement[]
		{
			new VertexElement(0, VertexElementFormat.Vector3, "POSITION"),
			new VertexElement(12, VertexElementFormat.NormalizedByte4, "COLOR"),
			new VertexElement(16, VertexElementFormat.Vector2, "TEXCOORD")
		});

		// Token: 0x040005DA RID: 1498
		public Vector3 Position;

		// Token: 0x040005DB RID: 1499
		public Color Color;

		// Token: 0x040005DC RID: 1500
		public Vector2 TexCoord;
	}
}
