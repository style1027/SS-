using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000C6 RID: 198
	public class OneLedBlock : MountedElectricElementBlock
	{
		// Token: 0x0600040C RID: 1036 RVA: 0x00018F30 File Offset: 0x00017130
		public override void Initialize()
		{
			ModelMesh modelMesh = ContentManager.Get<Model>("Models/Leds", null).FindMesh("OneLed", true);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(modelMesh.ParentBone);
			for (int i = 0; i < 6; i++)
			{
				Matrix j = (i >= 4) ? ((i != 4) ? (Matrix.CreateRotationX(3.1415927f) * Matrix.CreateTranslation(0.5f, 1f, 0.5f)) : Matrix.CreateTranslation(0.5f, 0f, 0.5f)) : (Matrix.CreateRotationX(1.5707964f) * Matrix.CreateTranslation(0f, 0f, -0.5f) * Matrix.CreateRotationY((float)i * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f));
				this.m_blockMeshesByFace[i] = new BlockMesh();
				this.m_blockMeshesByFace[i].AppendModelMeshPart(modelMesh.MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
				this.m_collisionBoxesByFace[i] = new BoundingBox[]
				{
					this.m_blockMeshesByFace[i].CalculateBoundingBox()
				};
			}
			Matrix m2 = Matrix.CreateRotationY(-1.5707964f) * Matrix.CreateRotationZ(1.5707964f);
			this.m_standaloneBlockMesh = new BlockMesh();
			this.m_standaloneBlockMesh.AppendModelMeshPart(modelMesh.MeshParts[0], boneAbsoluteTransform * m2, false, false, false, false, Color.White);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x000190B8 File Offset: 0x000172B8
		public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
		{
			OneLedBlock.<GetProceduralCraftingRecipes>d__5 <GetProceduralCraftingRecipes>d__ = new OneLedBlock.<GetProceduralCraftingRecipes>d__5(-2);
			<GetProceduralCraftingRecipes>d__.<>4__this = this;
			return <GetProceduralCraftingRecipes>d__;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x000190C8 File Offset: 0x000172C8
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			int mountingFace = OneLedBlock.GetMountingFace(Terrain.ExtractData(value));
			return face != CellFace.OppositeFace(mountingFace);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x000190ED File Offset: 0x000172ED
		public override int GetFace(int value)
		{
			return OneLedBlock.GetMountingFace(Terrain.ExtractData(value));
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x000190FC File Offset: 0x000172FC
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int data = OneLedBlock.SetMountingFace(Terrain.ExtractData(value), raycastResult.CellFace.Face);
			int value2 = Terrain.ReplaceData(value, data);
			return new BlockPlacementData
			{
				Value = value2,
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00019148 File Offset: 0x00017348
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(253, 0, 0),
				Count = 1
			});
			showDebris = true;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00019184 File Offset: 0x00017384
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int mountingFace = OneLedBlock.GetMountingFace(Terrain.ExtractData(value));
			if (mountingFace >= this.m_collisionBoxesByFace.Length)
			{
				return null;
			}
			return this.m_collisionBoxesByFace[mountingFace];
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x000191B4 File Offset: 0x000173B4
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int mountingFace = OneLedBlock.GetMountingFace(Terrain.ExtractData(value));
			if (mountingFace < this.m_blockMeshesByFace.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesByFace[mountingFace], Color.White, null, geometry.SubsetOpaque);
				generator.GenerateWireVertices(value, x, y, z, mountingFace, 1f, Vector2.Zero, geometry.SubsetOpaque);
			}
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0001921F File Offset: 0x0001741F
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0001923A File Offset: 0x0001743A
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new OneLedElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00019254 File Offset: 0x00017454
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int face2 = this.GetFace(value);
			if (face == face2 && SubsystemElectricity.GetConnectorDirection(face2, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			return null;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00019290 File Offset: 0x00017490
		public static int GetMountingFace(int data)
		{
			return data & 7;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00019295 File Offset: 0x00017495
		public static int SetMountingFace(int data, int face)
		{
			return (data & -8) | (face & 7);
		}

		// Token: 0x040001F2 RID: 498
		public const int Index = 253;

		// Token: 0x040001F3 RID: 499
		public BlockMesh m_standaloneBlockMesh;

		// Token: 0x040001F4 RID: 500
		public BlockMesh[] m_blockMeshesByFace = new BlockMesh[6];

		// Token: 0x040001F5 RID: 501
		public BoundingBox[][] m_collisionBoxesByFace = new BoundingBox[6][];
	}
}
