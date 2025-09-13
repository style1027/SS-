using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200001E RID: 30
	public class BoatBlock : Block
	{
		// Token: 0x06000121 RID: 289 RVA: 0x0000B1E8 File Offset: 0x000093E8
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/BoatItem", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Boat", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Boat", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.4f, 0f), false, false, false, false, new Color(96, 96, 96));
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Boat", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.4f, 0f), false, true, false, false, new Color(255, 255, 255));
			base.Initialize();
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000B2C3 File Offset: 0x000094C3
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000B2C5 File Offset: 0x000094C5
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 1f * size, ref matrix, environmentData);
		}

		// Token: 0x040000A7 RID: 167
		public const int Index = 178;

		// Token: 0x040000A8 RID: 168
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
