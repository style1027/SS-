using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000A4 RID: 164
	public class LeatherBlock : Block
	{
		// Token: 0x06000377 RID: 887 RVA: 0x00016908 File Offset: 0x00014B08
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Leather", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Leather", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Leather", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, 0f, 0f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Leather", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, 0f, 0f), false, true, false, false, new Color(128, 128, 160));
			base.Initialize();
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000169DD File Offset: 0x00014BDD
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000169DF File Offset: 0x00014BDF
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x040001B0 RID: 432
		public const int Index = 159;

		// Token: 0x040001B1 RID: 433
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
