using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000073 RID: 115
	public class FourLedBlock : MountedElectricElementBlock
	{
		// Token: 0x060002BB RID: 699 RVA: 0x00012BB0 File Offset: 0x00010DB0
		public override void Initialize()
		{
			ModelMesh modelMesh = ContentManager.Get<Model>("Models/Leds", null).FindMesh("FourLed", true);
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

		// Token: 0x060002BC RID: 700 RVA: 0x00012D38 File Offset: 0x00010F38
		public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
		{
			FourLedBlock.<GetProceduralCraftingRecipes>d__5 <GetProceduralCraftingRecipes>d__ = new FourLedBlock.<GetProceduralCraftingRecipes>d__5(-2);
			<GetProceduralCraftingRecipes>d__.<>4__this = this;
			return <GetProceduralCraftingRecipes>d__;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00012D48 File Offset: 0x00010F48
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			int mountingFace = FourLedBlock.GetMountingFace(Terrain.ExtractData(value));
			return face != CellFace.OppositeFace(mountingFace);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00012D6D File Offset: 0x00010F6D
		public override int GetFace(int value)
		{
			return FourLedBlock.GetMountingFace(Terrain.ExtractData(value));
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00012D7C File Offset: 0x00010F7C
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int data = Terrain.ExtractData(value);
			int color = FourLedBlock.GetColor(data);
			return LanguageControl.Get("LedBlock", color) + LanguageControl.GetBlock(string.Format("{0}:{1}", base.GetType().Name, data.ToString()), "DisplayName");
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00012DCD File Offset: 0x00010FCD
		public override IEnumerable<int> GetCreativeValues()
		{
			return new FourLedBlock.<GetCreativeValues>d__9(-2);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00012DD8 File Offset: 0x00010FD8
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int data = FourLedBlock.SetMountingFace(Terrain.ExtractData(value), raycastResult.CellFace.Face);
			int value2 = Terrain.ReplaceData(value, data);
			return new BlockPlacementData
			{
				Value = value2,
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00012E24 File Offset: 0x00011024
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int color = FourLedBlock.GetColor(Terrain.ExtractData(oldValue));
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(182, 0, FourLedBlock.SetColor(0, color)),
				Count = 1
			});
			showDebris = true;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00012E74 File Offset: 0x00011074
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int mountingFace = FourLedBlock.GetMountingFace(Terrain.ExtractData(value));
			if (mountingFace >= this.m_collisionBoxesByFace.Length)
			{
				return null;
			}
			return this.m_collisionBoxesByFace[mountingFace];
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00012EA4 File Offset: 0x000110A4
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int mountingFace = FourLedBlock.GetMountingFace(Terrain.ExtractData(value));
			if (mountingFace < this.m_blockMeshesByFace.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesByFace[mountingFace], Color.White, null, geometry.SubsetOpaque);
				generator.GenerateWireVertices(value, x, y, z, mountingFace, 1f, Vector2.Zero, geometry.SubsetOpaque);
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00012F0F File Offset: 0x0001110F
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00012F2A File Offset: 0x0001112A
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new FourLedElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00012F44 File Offset: 0x00011144
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int face2 = this.GetFace(value);
			if (face == face2 && SubsystemElectricity.GetConnectorDirection(face2, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			return null;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00012F80 File Offset: 0x00011180
		public static int GetColor(int data)
		{
			return data >> 3 & 7;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00012F87 File Offset: 0x00011187
		public static int SetColor(int data, int color)
		{
			return (data & -57) | (color & 7) << 3;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00012F93 File Offset: 0x00011193
		public static int GetMountingFace(int data)
		{
			return data & 7;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00012F98 File Offset: 0x00011198
		public static int SetMountingFace(int data, int face)
		{
			return (data & -8) | (face & 7);
		}

		// Token: 0x0400015D RID: 349
		public const int Index = 182;

		// Token: 0x0400015E RID: 350
		public BlockMesh m_standaloneBlockMesh;

		// Token: 0x0400015F RID: 351
		public BlockMesh[] m_blockMeshesByFace = new BlockMesh[6];

		// Token: 0x04000160 RID: 352
		public BoundingBox[][] m_collisionBoxesByFace = new BoundingBox[6][];
	}
}
