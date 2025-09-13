using System;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020002EC RID: 748
	public class InstancedModelData
	{
		// Token: 0x0400114E RID: 4430
		public static readonly VertexDeclaration VertexDeclaration = new VertexDeclaration(new VertexElement[]
		{
			new VertexElement(0, VertexElementFormat.Vector3, VertexElementSemantic.Position),
			new VertexElement(12, VertexElementFormat.Vector3, VertexElementSemantic.Normal),
			new VertexElement(24, VertexElementFormat.Vector2, VertexElementSemantic.TextureCoordinate),
			new VertexElement(32, VertexElementFormat.Single, VertexElementSemantic.Instance)
		});

		// Token: 0x0400114F RID: 4431
		public VertexBuffer VertexBuffer;

		// Token: 0x04001150 RID: 4432
		public IndexBuffer IndexBuffer;
	}
}
