using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000BF RID: 191
	public class MulticoloredLedBlock : MountedElectricElementBlock
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x00018634 File Offset: 0x00016834
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Leds", null);
			ModelMesh modelMesh = model.FindMesh("Led", true);
			ModelMesh modelMesh2 = model.FindMesh("LedBulb", true);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(modelMesh.ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(modelMesh2.ParentBone);
			Matrix i = Matrix.CreateRotationY(-1.5707964f) * Matrix.CreateRotationZ(1.5707964f);
			this.m_standaloneBlockMesh = new BlockMesh();
			this.m_standaloneBlockMesh.AppendModelMeshPart(modelMesh.MeshParts[0], boneAbsoluteTransform * i, false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(modelMesh2.MeshParts[0], boneAbsoluteTransform2 * i, false, false, false, false, new Color(48, 48, 48));
			for (int j = 0; j < 6; j++)
			{
				int num = MulticoloredLedBlock.SetMountingFace(0, j);
				Matrix m2 = (j >= 4) ? ((j != 4) ? (Matrix.CreateRotationX(3.1415927f) * Matrix.CreateTranslation(0.5f, 1f, 0.5f)) : Matrix.CreateTranslation(0.5f, 0f, 0.5f)) : (Matrix.CreateRotationX(1.5707964f) * Matrix.CreateTranslation(0f, 0f, -0.5f) * Matrix.CreateRotationY((float)j * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f));
				this.m_blockMeshesByData[num] = new BlockMesh();
				this.m_blockMeshesByData[num].AppendModelMeshPart(modelMesh.MeshParts[0], boneAbsoluteTransform * m2, false, false, false, false, Color.White);
				this.m_blockMeshesByData[num].AppendModelMeshPart(modelMesh2.MeshParts[0], boneAbsoluteTransform2 * m2, false, false, false, false, new Color(48, 48, 48));
				this.m_collisionBoxesByData[num] = new BoundingBox[]
				{
					this.m_blockMeshesByData[num].CalculateBoundingBox()
				};
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00018858 File Offset: 0x00016A58
		public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
		{
			MulticoloredLedBlock.<GetProceduralCraftingRecipes>d__5 <GetProceduralCraftingRecipes>d__ = new MulticoloredLedBlock.<GetProceduralCraftingRecipes>d__5(-2);
			<GetProceduralCraftingRecipes>d__.<>4__this = this;
			return <GetProceduralCraftingRecipes>d__;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00018868 File Offset: 0x00016A68
		public override int GetFace(int value)
		{
			return MulticoloredLedBlock.GetMountingFace(Terrain.ExtractData(value));
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00018875 File Offset: 0x00016A75
		public override IEnumerable<int> GetCreativeValues()
		{
			return new MulticoloredLedBlock.<GetCreativeValues>d__7(-2);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00018880 File Offset: 0x00016A80
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int data = MulticoloredLedBlock.SetMountingFace(Terrain.ExtractData(value), raycastResult.CellFace.Face);
			int value2 = Terrain.ReplaceData(value, data);
			return new BlockPlacementData
			{
				Value = value2,
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x000188CC File Offset: 0x00016ACC
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num >= this.m_collisionBoxesByData.Length)
			{
				return null;
			}
			return this.m_collisionBoxesByData[num];
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x000188F8 File Offset: 0x00016AF8
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_blockMeshesByData.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesByData[num], Color.White, null, geometry.SubsetOpaque);
				generator.GenerateWireVertices(value, x, y, z, this.GetFace(value), 0.25f, Vector2.Zero, geometry.SubsetOpaque);
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00018964 File Offset: 0x00016B64
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0001897F File Offset: 0x00016B7F
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new MulticoloredLedElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00018998 File Offset: 0x00016B98
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int face2 = this.GetFace(value);
			if (face == face2 && SubsystemElectricity.GetConnectorDirection(face2, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			return null;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x000189D4 File Offset: 0x00016BD4
		public static int GetMountingFace(int data)
		{
			return data & 7;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x000189D9 File Offset: 0x00016BD9
		public static int SetMountingFace(int data, int face)
		{
			return (data & -8) | (face & 7);
		}

		// Token: 0x040001E6 RID: 486
		public const int Index = 254;

		// Token: 0x040001E7 RID: 487
		public BlockMesh m_standaloneBlockMesh;

		// Token: 0x040001E8 RID: 488
		public BlockMesh[] m_blockMeshesByData = new BlockMesh[6];

		// Token: 0x040001E9 RID: 489
		public BoundingBox[][] m_collisionBoxesByData = new BoundingBox[6][];
	}
}
