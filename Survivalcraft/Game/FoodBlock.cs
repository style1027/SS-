using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000072 RID: 114
	public abstract class FoodBlock : Block
	{
		// Token: 0x060002B5 RID: 693 RVA: 0x00012ABC File Offset: 0x00010CBC
		public FoodBlock(string modelName, Matrix tcTransform, Color color, int rottenValue)
		{
			this.m_modelName = modelName;
			this.m_tcTransform = tcTransform;
			this.m_color = color;
			this.m_rottenValue = rottenValue;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00012AEC File Offset: 0x00010CEC
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>(this.m_modelName, null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.Meshes[0].ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.Meshes[0].MeshParts[0], boneAbsoluteTransform, false, false, false, false, this.m_color);
			this.m_standaloneBlockMesh.TransformTextureCoordinates(this.m_tcTransform, -1);
			base.Initialize();
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00012B6B File Offset: 0x00010D6B
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00012B6D File Offset: 0x00010D6D
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00012B88 File Offset: 0x00010D88
		public override int GetDamageDestructionValue(int value)
		{
			return this.m_rottenValue;
		}

		// Token: 0x04000157 RID: 343
		public static int m_compostValue = Terrain.MakeBlockValue(168, 0, SoilBlock.SetHydration(SoilBlock.SetNitrogen(0, 1), false));

		// Token: 0x04000158 RID: 344
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x04000159 RID: 345
		public string m_modelName;

		// Token: 0x0400015A RID: 346
		public Matrix m_tcTransform;

		// Token: 0x0400015B RID: 347
		public Color m_color;

		// Token: 0x0400015C RID: 348
		public int m_rottenValue;
	}
}
