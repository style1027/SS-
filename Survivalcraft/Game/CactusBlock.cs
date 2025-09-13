using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200002B RID: 43
	public class CactusBlock : Block
	{
		// Token: 0x0600015C RID: 348 RVA: 0x0000BF04 File Offset: 0x0000A104
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Cactus", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Cactus", true).ParentBone);
			this.m_blockMesh.AppendModelMeshPart(model.FindMesh("Cactus", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Cactus", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000BFCC File Offset: 0x0000A1CC
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateMeshVertices(this, x, y, z, this.m_blockMesh, Color.White, null, geometry.SubsetAlphaTest);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000C000 File Offset: 0x0000A200
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, size, ref matrix, environmentData);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000C015 File Offset: 0x0000A215
		public override bool ShouldAvoid(int value)
		{
			return true;
		}

		// Token: 0x040000BE RID: 190
		public const int Index = 127;

		// Token: 0x040000BF RID: 191
		public BlockMesh m_blockMesh = new BlockMesh();

		// Token: 0x040000C0 RID: 192
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
