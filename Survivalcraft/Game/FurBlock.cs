using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000075 RID: 117
	public class FurBlock : Block
	{
		// Token: 0x060002CF RID: 719 RVA: 0x00012FF0 File Offset: 0x000111F0
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Fur", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Fur", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Fur", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, 0f, 0f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Fur", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, 0f, 0f), false, true, false, false, new Color(128, 128, 160));
			base.Initialize();
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x000130C5 File Offset: 0x000112C5
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x000130C7 File Offset: 0x000112C7
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x04000162 RID: 354
		public const int Index = 207;

		// Token: 0x04000163 RID: 355
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
