using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000109 RID: 265
	public class StickBlock : Block
	{
		// Token: 0x06000581 RID: 1409 RVA: 0x00020848 File Offset: 0x0001EA48
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Stick", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Stick", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Stick", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x000208C6 File Offset: 0x0001EAC6
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x000208C8 File Offset: 0x0001EAC8
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x04000281 RID: 641
		public const int Index = 23;

		// Token: 0x04000282 RID: 642
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
