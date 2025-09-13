using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000A7 RID: 167
	public class LedBlock : MountedElectricElementBlock
	{
		// Token: 0x06000387 RID: 903 RVA: 0x00016C64 File Offset: 0x00014E64
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Leds", null);
			ModelMesh modelMesh = model.FindMesh("Led", true);
			ModelMesh modelMesh2 = model.FindMesh("LedBulb", true);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(modelMesh.ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(modelMesh2.ParentBone);
			for (int i = 0; i < 8; i++)
			{
				Color color = LedBlock.LedColors[i];
				color *= 0.5f;
				color.A = byte.MaxValue;
				Matrix j = Matrix.CreateRotationY(-1.5707964f) * Matrix.CreateRotationZ(1.5707964f);
				this.m_standaloneBlockMeshesByColor[i] = new BlockMesh();
				this.m_standaloneBlockMeshesByColor[i].AppendModelMeshPart(modelMesh.MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
				this.m_standaloneBlockMeshesByColor[i].AppendModelMeshPart(modelMesh2.MeshParts[0], boneAbsoluteTransform2 * j, false, false, false, false, color);
				for (int k = 0; k < 6; k++)
				{
					int num = LedBlock.SetMountingFace(LedBlock.SetColor(0, i), k);
					Matrix m2 = (k >= 4) ? ((k != 4) ? (Matrix.CreateRotationX(3.1415927f) * Matrix.CreateTranslation(0.5f, 1f, 0.5f)) : Matrix.CreateTranslation(0.5f, 0f, 0.5f)) : (Matrix.CreateRotationX(1.5707964f) * Matrix.CreateTranslation(0f, 0f, -0.5f) * Matrix.CreateRotationY((float)k * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f));
					this.m_blockMeshesByData[num] = new BlockMesh();
					this.m_blockMeshesByData[num].AppendModelMeshPart(modelMesh.MeshParts[0], boneAbsoluteTransform * m2, false, false, false, false, Color.White);
					this.m_blockMeshesByData[num].AppendModelMeshPart(modelMesh2.MeshParts[0], boneAbsoluteTransform2 * m2, false, false, false, false, color);
					this.m_collisionBoxesByData[num] = new BoundingBox[]
					{
						this.m_blockMeshesByData[num].CalculateBoundingBox()
					};
				}
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00016EC4 File Offset: 0x000150C4
		public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
		{
			LedBlock.<GetProceduralCraftingRecipes>d__6 <GetProceduralCraftingRecipes>d__ = new LedBlock.<GetProceduralCraftingRecipes>d__6(-2);
			<GetProceduralCraftingRecipes>d__.<>4__this = this;
			return <GetProceduralCraftingRecipes>d__;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00016ED4 File Offset: 0x000150D4
		public override int GetFace(int value)
		{
			return LedBlock.GetMountingFace(Terrain.ExtractData(value));
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00016EE4 File Offset: 0x000150E4
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int data = Terrain.ExtractData(value);
			int color = LedBlock.GetColor(data);
			return LanguageControl.Get("LedBlock", color) + LanguageControl.GetBlock(string.Format("{0}:{1}", base.GetType().Name, data.ToString()), "DisplayName");
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00016F35 File Offset: 0x00015135
		public override IEnumerable<int> GetCreativeValues()
		{
			return new LedBlock.<GetCreativeValues>d__9(-2);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00016F40 File Offset: 0x00015140
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int data = LedBlock.SetMountingFace(Terrain.ExtractData(value), raycastResult.CellFace.Face);
			int value2 = Terrain.ReplaceData(value, data);
			return new BlockPlacementData
			{
				Value = value2,
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00016F8C File Offset: 0x0001518C
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int color = LedBlock.GetColor(Terrain.ExtractData(oldValue));
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(152, 0, LedBlock.SetColor(0, color)),
				Count = 1
			});
			showDebris = true;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00016FDC File Offset: 0x000151DC
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num >= this.m_collisionBoxesByData.Length)
			{
				return null;
			}
			return this.m_collisionBoxesByData[num];
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00017008 File Offset: 0x00015208
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_blockMeshesByData.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesByData[num], Color.White, null, geometry.SubsetOpaque);
				generator.GenerateWireVertices(value, x, y, z, this.GetFace(value), 0.25f, Vector2.Zero, geometry.SubsetOpaque);
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00017074 File Offset: 0x00015274
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int color2 = LedBlock.GetColor(Terrain.ExtractData(value));
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMeshesByColor[color2], color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x000170A8 File Offset: 0x000152A8
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new LedElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000170C4 File Offset: 0x000152C4
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int face2 = this.GetFace(value);
			if (face == face2 && SubsystemElectricity.GetConnectorDirection(face2, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			return null;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00017100 File Offset: 0x00015300
		public static int GetMountingFace(int data)
		{
			return data & 7;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00017105 File Offset: 0x00015305
		public static int SetMountingFace(int data, int face)
		{
			return (data & -8) | (face & 7);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0001710F File Offset: 0x0001530F
		public static int GetColor(int data)
		{
			return data >> 3 & 7;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00017116 File Offset: 0x00015316
		public static int SetColor(int data, int color)
		{
			return (data & -57) | (color & 7) << 3;
		}

		// Token: 0x040001B5 RID: 437
		public const int Index = 152;

		// Token: 0x040001B6 RID: 438
		public static readonly Color[] LedColors = new Color[]
		{
			new Color(255, 255, 255),
			new Color(0, 255, 255),
			new Color(255, 0, 0),
			new Color(0, 0, 255),
			new Color(255, 240, 0),
			new Color(0, 255, 0),
			new Color(255, 120, 0),
			new Color(255, 0, 255)
		};

		// Token: 0x040001B7 RID: 439
		public BlockMesh[] m_standaloneBlockMeshesByColor = new BlockMesh[8];

		// Token: 0x040001B8 RID: 440
		public BlockMesh[] m_blockMeshesByData = new BlockMesh[64];

		// Token: 0x040001B9 RID: 441
		public BoundingBox[][] m_collisionBoxesByData = new BoundingBox[64][];
	}
}
