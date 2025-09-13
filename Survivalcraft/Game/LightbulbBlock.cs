using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000A8 RID: 168
	public class LightbulbBlock : MountedElectricElementBlock, IPaintableBlock
	{
		// Token: 0x06000399 RID: 921 RVA: 0x00017218 File Offset: 0x00015418
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Lightbulbs", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Top", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Sides", true).ParentBone);
			for (int i = 0; i < 6; i++)
			{
				Matrix j = (i >= 4) ? ((i != 4) ? (Matrix.CreateRotationX(3.1415927f) * Matrix.CreateTranslation(0.5f, 1f, 0.5f)) : Matrix.CreateTranslation(0.5f, 0f, 0.5f)) : (Matrix.CreateRotationX(1.5707964f) * Matrix.CreateTranslation(0f, 0f, -0.5f) * Matrix.CreateRotationY((float)i * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f));
				this.m_bulbBlockMeshes[i] = new BlockMesh();
				this.m_bulbBlockMeshes[i].AppendModelMeshPart(model.FindMesh("Top", true).MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
				this.m_bulbBlockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation(0.1875f, 0.25f, 0f), -1);
				this.m_bulbBlockMeshesLit[i] = new BlockMesh();
				this.m_bulbBlockMeshesLit[i].AppendModelMeshPart(model.FindMesh("Top", true).MeshParts[0], boneAbsoluteTransform * j, true, false, false, false, new Color(255, 255, 230));
				this.m_bulbBlockMeshesLit[i].TransformTextureCoordinates(Matrix.CreateTranslation(0.9375f, 0f, 0f), -1);
				this.m_sidesBlockMeshes[i] = new BlockMesh();
				this.m_sidesBlockMeshes[i].AppendModelMeshPart(model.FindMesh("Sides", true).MeshParts[0], boneAbsoluteTransform2 * j, false, false, true, false, Color.White);
				this.m_sidesBlockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation(0.9375f, 0.1875f, 0f), -1);
				this.m_collisionBoxes[i] = new BoundingBox[]
				{
					this.m_sidesBlockMeshes[i].CalculateBoundingBox()
				};
			}
			Matrix m2 = Matrix.CreateRotationY(-1.5707964f) * Matrix.CreateRotationZ(1.5707964f);
			this.m_standaloneBulbBlockMesh.AppendModelMeshPart(model.FindMesh("Top", true).MeshParts[0], boneAbsoluteTransform * m2, false, false, true, false, Color.White);
			this.m_standaloneBulbBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation(0.1875f, 0.25f, 0f), -1);
			this.m_standaloneSidesBlockMesh.AppendModelMeshPart(model.FindMesh("Sides", true).MeshParts[0], boneAbsoluteTransform2 * m2, false, false, true, false, Color.White);
			this.m_standaloneSidesBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation(0.9375f, 0.1875f, 0f), -1);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0001754B File Offset: 0x0001574B
		public override IEnumerable<int> GetCreativeValues()
		{
			return new LightbulbBlock.<GetCreativeValues>d__10(-2);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00017554 File Offset: 0x00015754
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int? color = LightbulbBlock.GetColor(Terrain.ExtractData(value));
			return SubsystemPalette.GetName(subsystemTerrain, color, LanguageControl.Get(LightbulbBlock.fName, 1));
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00017580 File Offset: 0x00015780
		public override string GetCategory(int value)
		{
			if (LightbulbBlock.GetColor(Terrain.ExtractData(value)) == null)
			{
				return base.GetCategory(value);
			}
			return "Painted";
		}

		// Token: 0x0600039D RID: 925 RVA: 0x000175AF File Offset: 0x000157AF
		public override int GetFace(int value)
		{
			return LightbulbBlock.GetMountingFace(Terrain.ExtractData(value));
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000175BC File Offset: 0x000157BC
		public override int GetEmittedLightAmount(int value)
		{
			return LightbulbBlock.GetLightIntensity(Terrain.ExtractData(value));
		}

		// Token: 0x0600039F RID: 927 RVA: 0x000175CC File Offset: 0x000157CC
		public override int GetShadowStrength(int value)
		{
			int lightIntensity = LightbulbBlock.GetLightIntensity(Terrain.ExtractData(value));
			return this.DefaultShadowStrength - 10 * lightIntensity;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000175F0 File Offset: 0x000157F0
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			return new BlockPlacementData
			{
				Value = Terrain.MakeBlockValue(139, 0, LightbulbBlock.SetMountingFace(Terrain.ExtractData(value), raycastResult.CellFace.Face)),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00017640 File Offset: 0x00015840
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int? color = LightbulbBlock.GetColor(Terrain.ExtractData(oldValue));
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(139, 0, LightbulbBlock.SetColor(0, color)),
				Count = 1
			});
			showDebris = true;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00017690 File Offset: 0x00015890
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int mountingFace = LightbulbBlock.GetMountingFace(Terrain.ExtractData(value));
			if (mountingFace >= this.m_collisionBoxes.Length)
			{
				return null;
			}
			return this.m_collisionBoxes[mountingFace];
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x000176C0 File Offset: 0x000158C0
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			int mountingFace = LightbulbBlock.GetMountingFace(data);
			int lightIntensity = LightbulbBlock.GetLightIntensity(data);
			int? color = LightbulbBlock.GetColor(data);
			Color color2 = (color != null) ? SubsystemPalette.GetColor(generator, color) : this.m_copperColor;
			if (mountingFace < this.m_bulbBlockMeshes.Length)
			{
				if (lightIntensity <= 0)
				{
					generator.GenerateMeshVertices(this, x, y, z, this.m_bulbBlockMeshes[mountingFace], Color.White, null, geometry.SubsetAlphaTest);
				}
				else
				{
					byte r = (byte)(195 + lightIntensity * 4);
					byte g = (byte)(180 + lightIntensity * 5);
					byte b = (byte)(165 + lightIntensity * 6);
					generator.GenerateMeshVertices(this, x, y, z, this.m_bulbBlockMeshesLit[mountingFace], new Color(r, g, b), null, geometry.SubsetOpaque);
				}
				generator.GenerateMeshVertices(this, x, y, z, this.m_sidesBlockMeshes[mountingFace], color2, null, geometry.SubsetOpaque);
				generator.GenerateWireVertices(value, x, y, z, mountingFace, 0.875f, Vector2.Zero, geometry.SubsetOpaque);
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000177DC File Offset: 0x000159DC
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int? color2 = LightbulbBlock.GetColor(Terrain.ExtractData(value));
			Color c = (color2 != null) ? SubsystemPalette.GetColor(environmentData, color2) : this.m_copperColor;
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneSidesBlockMesh, color * c, 2f * size, ref matrix, environmentData);
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBulbBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00017847 File Offset: 0x00015A47
		public int? GetPaintColor(int value)
		{
			return LightbulbBlock.GetColor(Terrain.ExtractData(value));
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00017854 File Offset: 0x00015A54
		public int Paint(SubsystemTerrain subsystemTerrain, int value, int? color)
		{
			int data = Terrain.ExtractData(value);
			return Terrain.ReplaceData(value, LightbulbBlock.SetColor(data, color));
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00017875 File Offset: 0x00015A75
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new LightBulbElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)), value);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00017890 File Offset: 0x00015A90
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int face2 = this.GetFace(value);
			if (face == face2 && SubsystemElectricity.GetConnectorDirection(face2, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			return null;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000178CC File Offset: 0x00015ACC
		public static int GetMountingFace(int data)
		{
			return data & 7;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x000178D1 File Offset: 0x00015AD1
		public static int SetMountingFace(int data, int face)
		{
			return (data & -8) | (face & 7);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x000178DB File Offset: 0x00015ADB
		public static int GetLightIntensity(int data)
		{
			return data >> 3 & 15;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x000178E3 File Offset: 0x00015AE3
		public static int SetLightIntensity(int data, int intensity)
		{
			return (data & -121) | (intensity & 15) << 3;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x000178F0 File Offset: 0x00015AF0
		public static int? GetColor(int data)
		{
			if ((data & 128) != 0)
			{
				return new int?(data >> 8 & 15);
			}
			return null;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0001791B File Offset: 0x00015B1B
		public static int SetColor(int data, int? color)
		{
			if (color != null)
			{
				return (data & -3969) | 128 | (color.Value & 15) << 8;
			}
			return data & -3969;
		}

		// Token: 0x040001BA RID: 442
		public const int Index = 139;

		// Token: 0x040001BB RID: 443
		public BlockMesh m_standaloneBulbBlockMesh = new BlockMesh();

		// Token: 0x040001BC RID: 444
		public BlockMesh m_standaloneSidesBlockMesh = new BlockMesh();

		// Token: 0x040001BD RID: 445
		public BlockMesh[] m_bulbBlockMeshes = new BlockMesh[6];

		// Token: 0x040001BE RID: 446
		public BlockMesh[] m_bulbBlockMeshesLit = new BlockMesh[6];

		// Token: 0x040001BF RID: 447
		public BlockMesh[] m_sidesBlockMeshes = new BlockMesh[6];

		// Token: 0x040001C0 RID: 448
		public BoundingBox[][] m_collisionBoxes = new BoundingBox[6][];

		// Token: 0x040001C1 RID: 449
		public new static string fName = "LightbulbBlock";

		// Token: 0x040001C2 RID: 450
		public Color m_copperColor = new Color(118, 56, 32);
	}
}
