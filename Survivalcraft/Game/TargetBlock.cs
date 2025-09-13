using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200011A RID: 282
	public class TargetBlock : MountedElectricElementBlock
	{
		// Token: 0x060005B3 RID: 1459 RVA: 0x0002139C File Offset: 0x0001F59C
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int mountingFace = TargetBlock.GetMountingFace(Terrain.ExtractData(value));
			if (mountingFace >= 0 && mountingFace < 4)
			{
				return this.m_boundingBoxes[mountingFace];
			}
			return base.GetCustomCollisionBoxes(terrain, value);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x000213D0 File Offset: 0x0001F5D0
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			BlockPlacementData result = default(BlockPlacementData);
			if (raycastResult.CellFace.Face < 4)
			{
				result.CellFace = raycastResult.CellFace;
				result.Value = Terrain.MakeBlockValue(199, 0, TargetBlock.SetMountingFace(0, raycastResult.CellFace.Face));
			}
			return result;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00021428 File Offset: 0x0001F628
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			TerrainGeometrySubset subsetAlphaTest = geometry.SubsetAlphaTest;
			DynamicArray<TerrainVertex> vertices = subsetAlphaTest.Vertices;
			DynamicArray<int> indices = subsetAlphaTest.Indices;
			int count = vertices.Count;
			int data = Terrain.ExtractData(value);
			int num = Terrain.ExtractLight(value);
			int mountingFace = TargetBlock.GetMountingFace(data);
			float s = LightingManager.LightIntensityByLightValueAndFace[num + 16 * mountingFace];
			Color color = Color.White * s;
			switch (mountingFace)
			{
			case 0:
				vertices.Count += 4;
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)y, (float)z, color, this.DefaultTextureSlot, 0, ref vertices.Array[count]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)y, (float)z, color, this.DefaultTextureSlot, 1, ref vertices.Array[count + 1]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)(y + 1), (float)z, color, this.DefaultTextureSlot, 2, ref vertices.Array[count + 2]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)(y + 1), (float)z, color, this.DefaultTextureSlot, 3, ref vertices.Array[count + 3]);
				indices.Add(count);
				indices.Add(count + 2);
				indices.Add(count + 1);
				indices.Add(count + 1);
				indices.Add(count + 2);
				indices.Add(count);
				indices.Add(count + 2);
				indices.Add(count);
				indices.Add(count + 3);
				indices.Add(count + 3);
				indices.Add(count);
				indices.Add(count + 2);
				return;
			case 1:
				vertices.Count += 4;
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)y, (float)z, color, this.DefaultTextureSlot, 0, ref vertices.Array[count]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)(y + 1), (float)z, color, this.DefaultTextureSlot, 3, ref vertices.Array[count + 1]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)(y + 1), (float)(z + 1), color, this.DefaultTextureSlot, 2, ref vertices.Array[count + 2]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)y, (float)(z + 1), color, this.DefaultTextureSlot, 1, ref vertices.Array[count + 3]);
				indices.Add(count);
				indices.Add(count + 2);
				indices.Add(count + 1);
				indices.Add(count + 1);
				indices.Add(count + 2);
				indices.Add(count);
				indices.Add(count + 2);
				indices.Add(count);
				indices.Add(count + 3);
				indices.Add(count + 3);
				indices.Add(count);
				indices.Add(count + 2);
				return;
			case 2:
				vertices.Count += 4;
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)y, (float)(z + 1), color, this.DefaultTextureSlot, 0, ref vertices.Array[count]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)y, (float)(z + 1), color, this.DefaultTextureSlot, 1, ref vertices.Array[count + 1]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)(y + 1), (float)(z + 1), color, this.DefaultTextureSlot, 2, ref vertices.Array[count + 2]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)(y + 1), (float)(z + 1), color, this.DefaultTextureSlot, 3, ref vertices.Array[count + 3]);
				indices.Add(count);
				indices.Add(count + 1);
				indices.Add(count + 2);
				indices.Add(count + 2);
				indices.Add(count + 1);
				indices.Add(count);
				indices.Add(count + 2);
				indices.Add(count + 3);
				indices.Add(count);
				indices.Add(count);
				indices.Add(count + 3);
				indices.Add(count + 2);
				return;
			case 3:
				vertices.Count += 4;
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)y, (float)z, color, this.DefaultTextureSlot, 0, ref vertices.Array[count]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)(y + 1), (float)z, color, this.DefaultTextureSlot, 3, ref vertices.Array[count + 1]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)(y + 1), (float)(z + 1), color, this.DefaultTextureSlot, 2, ref vertices.Array[count + 2]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)y, (float)(z + 1), color, this.DefaultTextureSlot, 1, ref vertices.Array[count + 3]);
				indices.Add(count);
				indices.Add(count + 1);
				indices.Add(count + 2);
				indices.Add(count + 2);
				indices.Add(count + 1);
				indices.Add(count);
				indices.Add(count + 2);
				indices.Add(count + 3);
				indices.Add(count);
				indices.Add(count);
				indices.Add(count + 3);
				indices.Add(count + 2);
				return;
			default:
				return;
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x000218E3 File Offset: 0x0001FAE3
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color, false, environmentData);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x000218F5 File Offset: 0x0001FAF5
		public static int GetMountingFace(int data)
		{
			return data & 3;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x000218FA File Offset: 0x0001FAFA
		public static int SetMountingFace(int data, int face)
		{
			return (data & -4) | (face & 3);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00021904 File Offset: 0x0001FB04
		public override int GetFace(int value)
		{
			return TargetBlock.GetMountingFace(Terrain.ExtractData(value));
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00021911 File Offset: 0x0001FB11
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new TargetElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0002192C File Offset: 0x0001FB2C
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int face2 = this.GetFace(value);
			if (face == face2 && SubsystemElectricity.GetConnectorDirection(face2, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Output);
			}
			return null;
		}

		// Token: 0x04000298 RID: 664
		public const int Index = 199;

		// Token: 0x04000299 RID: 665
		public BoundingBox[][] m_boundingBoxes = new BoundingBox[][]
		{
			new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 1f, 0.0625f))
			},
			new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(0.0625f, 1f, 1f))
			},
			new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0.9375f), new Vector3(1f, 1f, 1f))
			},
			new BoundingBox[]
			{
				new BoundingBox(new Vector3(0.9375f, 0f, 0f), new Vector3(1f, 1f, 1f))
			}
		};
	}
}
