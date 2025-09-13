using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000089 RID: 137
	public class IncendiaryBombBlock : Block
	{
		// Token: 0x0600033B RID: 827 RVA: 0x00015790 File Offset: 0x00013990
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Bomb", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Bomb", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Bomb", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.25f, 0f), false, false, false, false, new Color(0.4f, 0.2f, 0.2f));
			base.Initialize();
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0001581D File Offset: 0x00013A1D
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0001581F File Offset: 0x00013A1F
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x0400018C RID: 396
		public const int Index = 228;

		// Token: 0x0400018D RID: 397
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
