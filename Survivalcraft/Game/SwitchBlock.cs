using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000117 RID: 279
	public class SwitchBlock : MountedElectricElementBlock
	{
		// Token: 0x06000599 RID: 1433 RVA: 0x00020D78 File Offset: 0x0001EF78
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Switch", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Body", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Lever", true).ParentBone);
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					int num = i << 1 | j;
					Matrix matrix = (i >= 4) ? ((i != 4) ? (Matrix.CreateRotationX(3.1415927f) * Matrix.CreateTranslation(0.5f, 1f, 0.5f)) : Matrix.CreateTranslation(0.5f, 0f, 0.5f)) : (Matrix.CreateRotationX(1.5707964f) * Matrix.CreateTranslation(0f, 0f, -0.5f) * Matrix.CreateRotationY((float)i * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f));
					Matrix matrix2 = Matrix.CreateRotationX((j == 0) ? MathUtils.DegToRad(30f) : MathUtils.DegToRad(-30f));
					this.m_blockMeshesByIndex[num] = new BlockMesh();
					this.m_blockMeshesByIndex[num].AppendModelMeshPart(model.FindMesh("Body", true).MeshParts[0], boneAbsoluteTransform * matrix, false, false, false, false, Color.White);
					this.m_blockMeshesByIndex[num].AppendModelMeshPart(model.FindMesh("Lever", true).MeshParts[0], boneAbsoluteTransform2 * matrix2 * matrix, false, false, false, false, Color.White);
					this.m_collisionBoxesByIndex[num] = new BoundingBox[]
					{
						this.m_blockMeshesByIndex[num].CalculateBoundingBox()
					};
				}
			}
			Matrix matrix3 = Matrix.CreateRotationY(-1.5707964f) * Matrix.CreateRotationZ(1.5707964f);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Body", true).MeshParts[0], boneAbsoluteTransform * matrix3, false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Lever", true).MeshParts[0], boneAbsoluteTransform2 * matrix3, false, false, false, false, Color.White);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00020FE4 File Offset: 0x0001F1E4
		public static bool GetLeverState(int value)
		{
			return (Terrain.ExtractData(value) & 1) != 0;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00020FF1 File Offset: 0x0001F1F1
		public static int SetLeverState(int value, bool state)
		{
			return Terrain.ReplaceData(value, state ? (Terrain.ExtractData(value) | 1) : (Terrain.ExtractData(value) & -2));
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0002100F File Offset: 0x0001F20F
		public static int GetVoltageLevel(int data)
		{
			return 15 - (data >> 4 & 15);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0002101A File Offset: 0x0001F21A
		public static int SetVoltageLevel(int data, int voltageLevel)
		{
			return (data & -241) | 15 - (voltageLevel & 15) << 4;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0002102D File Offset: 0x0001F22D
		public override int GetFace(int value)
		{
			return Terrain.ExtractData(value) >> 1 & 7;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0002103C File Offset: 0x0001F23C
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			BlockPlacementData result = new BlockPlacementData
			{
				Value = Terrain.ReplaceData(value, raycastResult.CellFace.Face << 1)
			};
			int data = SwitchBlock.SetVoltageLevel(Terrain.ExtractData(result.Value), SwitchBlock.GetVoltageLevel(Terrain.ExtractData(value)));
			result.Value = Terrain.ReplaceData(value, data);
			result.CellFace = raycastResult.CellFace;
			return result;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x000210A8 File Offset: 0x0001F2A8
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = this.CalculateIndex(value);
			if (num >= this.m_collisionBoxesByIndex.Length)
			{
				return null;
			}
			return this.m_collisionBoxesByIndex[num];
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x000210D4 File Offset: 0x0001F2D4
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = this.CalculateIndex(value);
			if (num < this.m_blockMeshesByIndex.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesByIndex[num], Color.White, null, geometry.SubsetOpaque);
				generator.GenerateWireVertices(value, x, y, z, this.GetFace(value), 0.25f, Vector2.Zero, geometry.SubsetOpaque);
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00021141 File Offset: 0x0001F341
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0002115C File Offset: 0x0001F35C
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new SwitchElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)), value);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00021178 File Offset: 0x0001F378
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int face2 = this.GetFace(value);
			if (face == face2 && SubsystemElectricity.GetConnectorDirection(face2, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Output);
			}
			return null;
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x000211B4 File Offset: 0x0001F3B4
		public int CalculateIndex(int value)
		{
			int face = this.GetFace(value);
			bool leverState = SwitchBlock.GetLeverState(value);
			return face << 1 | ((leverState > false) ? 1 : 0);
		}

		// Token: 0x04000292 RID: 658
		public const int Index = 141;

		// Token: 0x04000293 RID: 659
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x04000294 RID: 660
		public BlockMesh[] m_blockMeshesByIndex = new BlockMesh[12];

		// Token: 0x04000295 RID: 661
		public BoundingBox[][] m_collisionBoxesByIndex = new BoundingBox[12][];
	}
}
