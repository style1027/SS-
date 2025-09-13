using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200001F RID: 31
	public class BombBlock : Block
	{
		// Token: 0x06000125 RID: 293 RVA: 0x0000B2F4 File Offset: 0x000094F4
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Bomb", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Bomb", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Bomb", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.25f, 0f), false, false, false, false, new Color(0.3f, 0.3f, 0.3f));
			base.Initialize();
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000B381 File Offset: 0x00009581
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000B383 File Offset: 0x00009583
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x040000A9 RID: 169
		public const int Index = 201;

		// Token: 0x040000AA RID: 170
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
