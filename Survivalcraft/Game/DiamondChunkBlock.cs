using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000055 RID: 85
	public class DiamondChunkBlock : Block
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x0000EBD4 File Offset: 0x0000CDD4
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Diamond", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Diamond", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Diamond", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, 0f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000EC52 File Offset: 0x0000CE52
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000EC54 File Offset: 0x0000CE54
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x04000113 RID: 275
		public const int Index = 111;

		// Token: 0x04000114 RID: 276
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
