using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200009D RID: 157
	public class IvyBlock : Block
	{
		// Token: 0x06000357 RID: 855 RVA: 0x00015A9C File Offset: 0x00013C9C
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int face = IvyBlock.GetFace(Terrain.ExtractData(value));
			if (face >= 0 && face < 4)
			{
				return this.m_boundingBoxes[face];
			}
			return base.GetCustomCollisionBoxes(terrain, value);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00015AD0 File Offset: 0x00013CD0
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			BlockPlacementData result = default(BlockPlacementData);
			if (raycastResult.CellFace.Face < 4)
			{
				result.CellFace = raycastResult.CellFace;
				result.Value = Terrain.MakeBlockValue(197, 0, IvyBlock.SetFace(0, CellFace.OppositeFace(raycastResult.CellFace.Face)));
			}
			return result;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00015B2C File Offset: 0x00013D2C
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			TerrainGeometrySubset subsetAlphaTest = geometry.SubsetAlphaTest;
			DynamicArray<TerrainVertex> vertices = subsetAlphaTest.Vertices;
			DynamicArray<int> indices = subsetAlphaTest.Indices;
			int count = vertices.Count;
			int data = Terrain.ExtractData(value);
			int num = Terrain.ExtractLight(value);
			int face = IvyBlock.GetFace(data);
			float s = LightingManager.LightIntensityByLightValueAndFace[num + 16 * CellFace.OppositeFace(face)];
			Color color = BlockColorsMap.IvyColorsMap.Lookup(generator.Terrain, x, y, z) * s;
			color.A = byte.MaxValue;
			switch (face)
			{
			case 0:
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
			case 1:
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
			case 2:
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
			case 3:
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
			default:
				return;
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00016009 File Offset: 0x00014209
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			color *= BlockColorsMap.IvyColorsMap.Lookup(environmentData.Temperature, environmentData.Humidity);
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color, false, environmentData);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0001603C File Offset: 0x0001423C
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			Color color = BlockColorsMap.IvyColorsMap.Lookup(subsystemTerrain.Terrain, Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z));
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, color, this.DefaultTextureSlot);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00016091 File Offset: 0x00014291
		public static int GetFace(int data)
		{
			return data & 3;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00016096 File Offset: 0x00014296
		public static int SetFace(int data, int face)
		{
			return (data & -4) | (face & 3);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000160A0 File Offset: 0x000142A0
		public static bool IsGrowthStopCell(int x, int y, int z)
		{
			return MathUtils.Hash((uint)(x + y * 451 + z * 77437)) % 5U == 0U;
		}

		// Token: 0x040001A1 RID: 417
		public const int Index = 197;

		// Token: 0x040001A2 RID: 418
		public BoundingBox[][] m_boundingBoxes = new BoundingBox[][]
		{
			new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0.9375f), new Vector3(1f, 1f, 1f))
			},
			new BoundingBox[]
			{
				new BoundingBox(new Vector3(0.9375f, 0f, 0f), new Vector3(1f, 1f, 1f))
			},
			new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 1f, 0.0625f))
			},
			new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(0.0625f, 1f, 1f))
			}
		};
	}
}
