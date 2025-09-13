using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000023 RID: 35
	public class BrickBlock : Block
	{
		// Token: 0x0600013B RID: 315 RVA: 0x0000B8B8 File Offset: 0x00009AB8
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Brick", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Brick", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Brick", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.075f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000B936 File Offset: 0x00009B36
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000B938 File Offset: 0x00009B38
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2.5f * size, ref matrix, environmentData);
		}

		// Token: 0x040000AE RID: 174
		public const int Index = 74;

		// Token: 0x040000AF RID: 175
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
