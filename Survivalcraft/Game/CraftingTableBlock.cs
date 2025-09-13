using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200004C RID: 76
	public class CraftingTableBlock : Block
	{
		// Token: 0x060001BB RID: 443 RVA: 0x0000DB04 File Offset: 0x0000BD04
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/CraftingTable", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("CraftingTable", true).ParentBone);
			this.m_blockMesh.AppendModelMeshPart(model.FindMesh("CraftingTable", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("CraftingTable", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000DBCC File Offset: 0x0000BDCC
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateShadedMeshVertices(this, x, y, z, this.m_blockMesh, Color.White, null, null, geometry.SubsetOpaque);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000DC01 File Offset: 0x0000BE01
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, size, ref matrix, environmentData);
		}

		// Token: 0x040000F3 RID: 243
		public const int Index = 27;

		// Token: 0x040000F4 RID: 244
		public BlockMesh m_blockMesh = new BlockMesh();

		// Token: 0x040000F5 RID: 245
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
