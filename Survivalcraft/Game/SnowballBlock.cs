using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000FE RID: 254
	public class SnowballBlock : Block
	{
		// Token: 0x0600052F RID: 1327 RVA: 0x0001E2A0 File Offset: 0x0001C4A0
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Snowball", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Snowball", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Snowball", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, 0f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001E31E File Offset: 0x0001C51E
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001E320 File Offset: 0x0001C520
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2.5f * size, ref matrix, environmentData);
		}

		// Token: 0x04000263 RID: 611
		public const int Index = 85;

		// Token: 0x04000264 RID: 612
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
