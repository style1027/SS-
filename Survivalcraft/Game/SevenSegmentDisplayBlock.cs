using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000F7 RID: 247
	public class SevenSegmentDisplayBlock : MountedElectricElementBlock
	{
		// Token: 0x060004FD RID: 1277 RVA: 0x0001D560 File Offset: 0x0001B760
		public override void Initialize()
		{
			ModelMesh modelMesh = ContentManager.Get<Model>("Models/Gates", null).FindMesh("SevenSegmentDisplay", true);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(modelMesh.ParentBone);
			for (int i = 0; i < 4; i++)
			{
				Matrix j = Matrix.CreateRotationX(1.5707964f) * Matrix.CreateTranslation(0f, 0f, -0.5f) * Matrix.CreateRotationY((float)i * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f);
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

		// Token: 0x060004FE RID: 1278 RVA: 0x0001D6A5 File Offset: 0x0001B8A5
		public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
		{
			return new SevenSegmentDisplayBlock.<GetProceduralCraftingRecipes>d__5(-2);
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001D6B0 File Offset: 0x0001B8B0
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			int mountingFace = SevenSegmentDisplayBlock.GetMountingFace(Terrain.ExtractData(value));
			return face != CellFace.OppositeFace(mountingFace);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001D6D5 File Offset: 0x0001B8D5
		public override int GetFace(int value)
		{
			return SevenSegmentDisplayBlock.GetMountingFace(Terrain.ExtractData(value));
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0001D6E4 File Offset: 0x0001B8E4
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int data = Terrain.ExtractData(value);
			int color = SevenSegmentDisplayBlock.GetColor(data);
			return LanguageControl.Get("WorldPalette", color) + LanguageControl.GetBlock(string.Format("{0}:{1}", base.GetType().Name, data.ToString()), "DisplayName");
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001D735 File Offset: 0x0001B935
		public override IEnumerable<int> GetCreativeValues()
		{
			return new SevenSegmentDisplayBlock.<GetCreativeValues>d__9(-2);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001D740 File Offset: 0x0001B940
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			if (raycastResult.CellFace.Face < 4)
			{
				int data = SevenSegmentDisplayBlock.SetMountingFace(Terrain.ExtractData(value), raycastResult.CellFace.Face);
				int value2 = Terrain.ReplaceData(value, data);
				return new BlockPlacementData
				{
					Value = value2,
					CellFace = raycastResult.CellFace
				};
			}
			return default(BlockPlacementData);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001D7A8 File Offset: 0x0001B9A8
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int color = SevenSegmentDisplayBlock.GetColor(Terrain.ExtractData(oldValue));
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(185, 0, SevenSegmentDisplayBlock.SetColor(0, color)),
				Count = 1
			});
			showDebris = true;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001D7F8 File Offset: 0x0001B9F8
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int mountingFace = SevenSegmentDisplayBlock.GetMountingFace(Terrain.ExtractData(value));
			if (mountingFace >= this.m_collisionBoxesByFace.Length)
			{
				return null;
			}
			return this.m_collisionBoxesByFace[mountingFace];
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001D828 File Offset: 0x0001BA28
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int mountingFace = SevenSegmentDisplayBlock.GetMountingFace(Terrain.ExtractData(value));
			if (mountingFace < this.m_blockMeshesByFace.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesByFace[mountingFace], Color.White, null, geometry.SubsetOpaque);
				generator.GenerateWireVertices(value, x, y, z, mountingFace, 1f, Vector2.Zero, geometry.SubsetOpaque);
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001D893 File Offset: 0x0001BA93
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0001D8AE File Offset: 0x0001BAAE
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new SevenSegmentDisplayElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0001D8C8 File Offset: 0x0001BAC8
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int face2 = this.GetFace(value);
			if (face == face2 && SubsystemElectricity.GetConnectorDirection(face2, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			return null;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001D904 File Offset: 0x0001BB04
		public static int GetMountingFace(int data)
		{
			return data & 3;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001D909 File Offset: 0x0001BB09
		public static int SetMountingFace(int data, int face)
		{
			return (data & -4) | (face & 3);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001D913 File Offset: 0x0001BB13
		public static int GetColor(int data)
		{
			return data >> 3 & 7;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001D91A File Offset: 0x0001BB1A
		public static int SetColor(int data, int color)
		{
			return (data & -57) | (color & 7) << 3;
		}

		// Token: 0x04000252 RID: 594
		public const int Index = 185;

		// Token: 0x04000253 RID: 595
		public BlockMesh m_standaloneBlockMesh;

		// Token: 0x04000254 RID: 596
		public BlockMesh[] m_blockMeshesByFace = new BlockMesh[4];

		// Token: 0x04000255 RID: 597
		public BoundingBox[][] m_collisionBoxesByFace = new BoundingBox[4][];
	}
}
