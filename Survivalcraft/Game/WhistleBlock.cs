using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000123 RID: 291
	public class WhistleBlock : Block
	{
		// Token: 0x060005EA RID: 1514 RVA: 0x00022DE8 File Offset: 0x00020FE8
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Whistle", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Whistle", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Whistle", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.04f, 0f), false, false, false, false, new Color(255, 255, 255));
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Whistle", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.04f, 0f), false, true, false, false, new Color(64, 64, 64));
			base.Initialize();
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00022EC3 File Offset: 0x000210C3
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00022EC5 File Offset: 0x000210C5
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 9f * size, ref matrix, environmentData);
		}

		// Token: 0x040002AE RID: 686
		public const int Index = 160;

		// Token: 0x040002AF RID: 687
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
