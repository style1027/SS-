using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200008A RID: 138
	public abstract class IngotBlock : Block
	{
		// Token: 0x0600033F RID: 831 RVA: 0x0001584D File Offset: 0x00013A4D
		public IngotBlock(string meshName)
		{
			this.m_meshName = meshName;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00015868 File Offset: 0x00013A68
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Ingots", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh(this.m_meshName, true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh(this.m_meshName, true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.1f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x06000341 RID: 833 RVA: 0x000158E8 File Offset: 0x00013AE8
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000342 RID: 834 RVA: 0x000158EA File Offset: 0x00013AEA
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x0400018E RID: 398
		public string m_meshName;

		// Token: 0x0400018F RID: 399
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
