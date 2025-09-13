using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000130 RID: 304
	public class WoodenClubBlock : Block
	{
		// Token: 0x0600061E RID: 1566 RVA: 0x00023974 File Offset: 0x00021B74
		public override void Initialize()
		{
			int num = 47;
			Model model = ContentManager.Get<Model>("Models/WoodenClub", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Handle", true).ParentBone);
			BlockMesh blockMesh = new BlockMesh();
			blockMesh.AppendModelMeshPart(model.FindMesh("Handle", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			blockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(num % 16) / 16f, (float)(num / 16) / 16f, 0f), -1);
			this.m_standaloneBlockMesh.AppendBlockMesh(blockMesh);
			base.Initialize();
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00023A2A File Offset: 0x00021C2A
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00023A2C File Offset: 0x00021C2C
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x040002C1 RID: 705
		public const int Index = 122;

		// Token: 0x040002C2 RID: 706
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
