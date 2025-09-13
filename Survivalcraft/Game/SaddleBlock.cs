using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000EB RID: 235
	public class SaddleBlock : Block
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x0001C93C File Offset: 0x0001AB3C
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Saddle", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Saddle", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Saddle", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.2f, 0f), false, false, false, false, new Color(224, 224, 224));
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Saddle", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.2f, 0f), false, true, false, false, new Color(96, 96, 96));
			base.Initialize();
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0001CA17 File Offset: 0x0001AC17
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0001CA19 File Offset: 0x0001AC19
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x04000240 RID: 576
		public const int Index = 158;

		// Token: 0x04000241 RID: 577
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
