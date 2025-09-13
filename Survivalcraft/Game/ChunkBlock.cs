using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000034 RID: 52
	public abstract class ChunkBlock : Block
	{
		// Token: 0x0600018E RID: 398 RVA: 0x0000D30E File Offset: 0x0000B50E
		public ChunkBlock(Matrix transform, Matrix tcTransform, Color color, bool smooth)
		{
			this.m_transform = transform;
			this.m_tcTransform = tcTransform;
			this.m_color = color;
			this.m_smooth = smooth;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000D340 File Offset: 0x0000B540
		public override void Initialize()
		{
			Model model = this.m_smooth ? ContentManager.Get<Model>("Models/ChunkSmooth", null) : ContentManager.Get<Model>("Models/Chunk", null);
			Matrix matrix = BlockMesh.GetBoneAbsoluteTransform(model.Meshes[0].ParentBone) * this.m_transform;
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.Meshes[0].MeshParts[0], matrix, false, false, false, false, this.m_color);
			this.m_standaloneBlockMesh.TransformTextureCoordinates(this.m_tcTransform, -1);
			base.Initialize();
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000D3DE File Offset: 0x0000B5DE
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000D3E0 File Offset: 0x0000B5E0
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x040000D5 RID: 213
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x040000D6 RID: 214
		public Matrix m_transform;

		// Token: 0x040000D7 RID: 215
		public Matrix m_tcTransform;

		// Token: 0x040000D8 RID: 216
		public Color m_color;

		// Token: 0x040000D9 RID: 217
		public bool m_smooth;
	}
}
