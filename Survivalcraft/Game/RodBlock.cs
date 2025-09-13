using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000DF RID: 223
	public class RodBlock : Block
	{
		// Token: 0x060004B6 RID: 1206 RVA: 0x0001BDEC File Offset: 0x00019FEC
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Rod", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("IronRod", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("IronRod", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001BE6A File Offset: 0x0001A06A
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0001BE6C File Offset: 0x0001A06C
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x0400022C RID: 556
		public const int Index = 195;

		// Token: 0x0400022D RID: 557
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
