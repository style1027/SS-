using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000A0 RID: 160
	public abstract class LadderBlock : Block
	{
		// Token: 0x0600036B RID: 875 RVA: 0x0001661D File Offset: 0x0001481D
		public LadderBlock(string modelName, float offset)
		{
			this.m_modelName = modelName;
			this.m_offset = offset;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00016658 File Offset: 0x00014858
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>(this.m_modelName, null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Ladder", true).ParentBone);
			for (int i = 0; i < 4; i++)
			{
				this.m_blockMeshesByData[i] = new BlockMesh();
				Matrix j = Matrix.CreateTranslation(0f, 0f, 0f - (0.5f - this.m_offset)) * Matrix.CreateRotationY((float)i * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
				this.m_blockMeshesByData[i].AppendModelMeshPart(model.FindMesh("Ladder", true).MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
				this.m_blockMeshesByData[i].GenerateSidesData();
				this.m_collisionBoxesByData[i] = new BoundingBox[]
				{
					this.m_blockMeshesByData[i].CalculateBoundingBox()
				};
			}
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Ladder", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x0600036D RID: 877 RVA: 0x000167B4 File Offset: 0x000149B4
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_blockMeshesByData.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesByData[num], Color.White, null, geometry.SubsetOpaque);
			}
		}

		// Token: 0x0600036E RID: 878 RVA: 0x000167FC File Offset: 0x000149FC
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, size, ref matrix, environmentData);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00016814 File Offset: 0x00014A14
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			return new BlockPlacementData
			{
				Value = ((raycastResult.CellFace.Face < 4) ? Terrain.MakeBlockValue(this.BlockIndex, 0, LadderBlock.SetFace(0, raycastResult.CellFace.Face)) : 0),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00016870 File Offset: 0x00014A70
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_collisionBoxesByData.Length)
			{
				return this.m_collisionBoxesByData[num];
			}
			return base.GetCustomCollisionBoxes(terrain, value);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x000168A0 File Offset: 0x00014AA0
		public static int GetFace(int data)
		{
			return data & 3;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000168A5 File Offset: 0x00014AA5
		public static int SetFace(int data, int face)
		{
			return (data & -4) | (face & 3);
		}

		// Token: 0x040001A8 RID: 424
		public string m_modelName;

		// Token: 0x040001A9 RID: 425
		public float m_offset;

		// Token: 0x040001AA RID: 426
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x040001AB RID: 427
		public BlockMesh[] m_blockMeshesByData = new BlockMesh[4];

		// Token: 0x040001AC RID: 428
		public BoundingBox[][] m_collisionBoxesByData = new BoundingBox[4][];
	}
}
