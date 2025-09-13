using System;

namespace Engine.Graphics
{
	// Token: 0x0200014F RID: 335
	public struct VertexPositionColor
	{
		// Token: 0x06000C71 RID: 3185 RVA: 0x0003E240 File Offset: 0x0003C440
		public VertexPositionColor(Vector3 position, Color color)
		{
			this.Position = position;
			this.Color = color;
		}

		// Token: 0x040005D6 RID: 1494
		public static readonly VertexDeclaration VertexDeclaration = new VertexDeclaration(new VertexElement[]
		{
			new VertexElement(0, VertexElementFormat.Vector3, "POSITION"),
			new VertexElement(12, VertexElementFormat.NormalizedByte4, "COLOR")
		});

		// Token: 0x040005D7 RID: 1495
		public Vector3 Position;

		// Token: 0x040005D8 RID: 1496
		public Color Color;
	}
}
