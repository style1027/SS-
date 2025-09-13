using System;
using Engine;

namespace Game
{
	// Token: 0x0200027B RID: 635
	public class BlockGeometryGenerator
	{
		// Token: 0x060016F0 RID: 5872 RVA: 0x000D5538 File Offset: 0x000D3738
		public BlockGeometryGenerator(Terrain terrain, SubsystemTerrain subsystemTerrain, SubsystemElectricity subsystemElectricity, SubsystemFurnitureBlockBehavior subsystemFurnitureBlockBehavior, SubsystemMetersBlockBehavior subsystemMetersBlockBehavior, SubsystemPalette subsystemPalette)
		{
			this.Terrain = terrain;
			this.SubsystemTerrain = subsystemTerrain;
			this.SubsystemElectricity = subsystemElectricity;
			this.SubsystemFurnitureBlockBehavior = subsystemFurnitureBlockBehavior;
			this.SubsystemMetersBlockBehavior = subsystemMetersBlockBehavior;
			this.SubsystemPalette = subsystemPalette;
			this.ResetCache();
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x000D55A1 File Offset: 0x000D37A1
		public void ResetCache()
		{
			this.m_cornerLightsPosition = new Point3(int.MaxValue);
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x000D55B4 File Offset: 0x000D37B4
		public static void SetupCornerVertex(float x, float y, float z, Color color, int light, int face, int textureSlot, int textureSlotCount, int corner, ref TerrainVertex vertex)
		{
			float num = LightingManager.LightIntensityByLightValueAndFace[light + 16 * face];
			Color color2 = new Color((byte)((float)color.R * num), (byte)((float)color.G * num), (byte)((float)color.B * num), color.A);
			float tx = (BlockGeometryGenerator.m_textureCoordinates[corner].X + (float)(textureSlot % textureSlotCount)) / (float)textureSlotCount;
			float ty = (BlockGeometryGenerator.m_textureCoordinates[corner].Y + (float)(textureSlot / textureSlotCount)) / (float)textureSlotCount;
			BlockGeometryGenerator.SetupVertex(x, y, z, color2, tx, ty, ref vertex);
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x000D5646 File Offset: 0x000D3846
		public static void SetupLitCornerVertex(float x, float y, float z, Color color, int textureSlot, int corner, ref TerrainVertex vertex)
		{
			BlockGeometryGenerator.SetupLitCornerVertex(x, y, z, color, textureSlot, 16, corner, ref vertex);
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x000D565C File Offset: 0x000D385C
		public static void SetupLitCornerVertex(float x, float y, float z, Color color, int textureSlot, int textureSlotCount, int corner, ref TerrainVertex vertex)
		{
			float tx = (BlockGeometryGenerator.m_textureCoordinates[corner].X + (float)(textureSlot % textureSlotCount)) / (float)textureSlotCount;
			float ty = (BlockGeometryGenerator.m_textureCoordinates[corner].Y + (float)(textureSlot / textureSlotCount)) / (float)textureSlotCount;
			BlockGeometryGenerator.SetupVertex(x, y, z, color, tx, ty, ref vertex);
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x000D56B0 File Offset: 0x000D38B0
		public static void SetupVertex(float x, float y, float z, Color color, float tx, float ty, ref TerrainVertex vertex)
		{
			vertex.X = x;
			vertex.Y = y;
			vertex.Z = z;
			vertex.Tx = (short)(tx * 32767f);
			vertex.Ty = (short)(ty * 32767f);
			vertex.Color = color;
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x000D5700 File Offset: 0x000D3900
		public void GenerateCrossfaceVertices(Block block, int value, int x, int y, int z, Color color, int textureSlot, TerrainGeometrySubset subset)
		{
			DynamicArray<TerrainVertex> vertices = subset.Vertices;
			DynamicArray<int> indices = subset.Indices;
			int num = Terrain.ExtractLight(value);
			float num2 = LightingManager.LightIntensityByLightValueAndFace[num + 64];
			Color color2 = new Color((byte)((float)color.R * num2), (byte)((float)color.G * num2), (byte)((float)color.B * num2), color.A);
			int count = vertices.Count;
			vertices.Count += 8;
			int textureSlotCount = block.GetTextureSlotCount(value);
			if ((x & 1) == 0)
			{
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)y, (float)z, color2, textureSlot, textureSlotCount, 0, ref vertices.Array[count]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)y, (float)(z + 1), color2, textureSlot, textureSlotCount, 1, ref vertices.Array[count + 1]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)(y + 1), (float)(z + 1), color2, textureSlot, textureSlotCount, 2, ref vertices.Array[count + 2]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)(y + 1), (float)z, color2, textureSlot, textureSlotCount, 3, ref vertices.Array[count + 3]);
			}
			else
			{
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)y, (float)z, color2, textureSlot, textureSlotCount, 1, ref vertices.Array[count]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)y, (float)(z + 1), color2, textureSlot, textureSlotCount, 0, ref vertices.Array[count + 1]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)(y + 1), (float)(z + 1), color2, textureSlot, textureSlotCount, 3, ref vertices.Array[count + 2]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)(y + 1), (float)z, color2, textureSlot, textureSlotCount, 2, ref vertices.Array[count + 3]);
			}
			if ((z & 1) == 0)
			{
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)y, (float)(z + 1), color2, textureSlot, textureSlotCount, 0, ref vertices.Array[count + 4]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)y, (float)z, color2, textureSlot, textureSlotCount, 1, ref vertices.Array[count + 5]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)(y + 1), (float)z, color2, textureSlot, textureSlotCount, 2, ref vertices.Array[count + 6]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)(y + 1), (float)(z + 1), color2, textureSlot, textureSlotCount, 3, ref vertices.Array[count + 7]);
			}
			else
			{
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)y, (float)(z + 1), color2, textureSlot, textureSlotCount, 1, ref vertices.Array[count + 4]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)y, (float)z, color2, textureSlot, textureSlotCount, 0, ref vertices.Array[count + 5]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)(x + 1), (float)(y + 1), (float)z, color2, textureSlot, textureSlotCount, 3, ref vertices.Array[count + 6]);
				BlockGeometryGenerator.SetupLitCornerVertex((float)x, (float)(y + 1), (float)(z + 1), color2, textureSlot, textureSlotCount, 2, ref vertices.Array[count + 7]);
			}
			int count2 = indices.Count;
			indices.Count += 24;
			indices.Array[count2] = count;
			indices.Array[count2 + 1] = count + 1;
			indices.Array[count2 + 2] = count + 2;
			indices.Array[count2 + 3] = count + 2;
			indices.Array[count2 + 4] = count + 1;
			indices.Array[count2 + 5] = count;
			indices.Array[count2 + 6] = count + 2;
			indices.Array[count2 + 7] = count + 3;
			indices.Array[count2 + 8] = count;
			indices.Array[count2 + 9] = count;
			indices.Array[count2 + 10] = count + 3;
			indices.Array[count2 + 11] = count + 2;
			indices.Array[count2 + 12] = count + 4;
			indices.Array[count2 + 13] = count + 5;
			indices.Array[count2 + 14] = count + 6;
			indices.Array[count2 + 15] = count + 6;
			indices.Array[count2 + 16] = count + 5;
			indices.Array[count2 + 17] = count + 4;
			indices.Array[count2 + 18] = count + 6;
			indices.Array[count2 + 19] = count + 7;
			indices.Array[count2 + 20] = count + 4;
			indices.Array[count2 + 21] = count + 4;
			indices.Array[count2 + 22] = count + 7;
			indices.Array[count2 + 23] = count + 6;
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x000D5B78 File Offset: 0x000D3D78
		public void GenerateCubeVertices(Block block, int value, int x, int y, int z, Color color, TerrainGeometrySubset[] subsetsByFace)
		{
			TerrainChunk chunkAtCell = this.Terrain.GetChunkAtCell(x, z);
			TerrainChunk chunkAtCell2 = this.Terrain.GetChunkAtCell(x, z + 1);
			TerrainChunk chunkAtCell3 = this.Terrain.GetChunkAtCell(x + 1, z);
			TerrainChunk chunkAtCell4 = this.Terrain.GetChunkAtCell(x, z - 1);
			TerrainChunk chunkAtCell5 = this.Terrain.GetChunkAtCell(x - 1, z);
			int cellValueFast = chunkAtCell2.GetCellValueFast(x & 15, y, z + 1 & 15);
			int textureSlotCount = block.GetTextureSlotCount(value);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 0, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices = subsetsByFace[0].Vertices;
				DynamicArray<int> indices = subsetsByFace[0].Indices;
				int faceTextureSlot = block.GetFaceTextureSlot(0, value);
				int count = vertices.Count;
				vertices.Count += 4;
				this.SetupCubeVertexFace0(x, y, z + 1, 1f, 0, faceTextureSlot, textureSlotCount, color, ref vertices.Array[count]);
				this.SetupCubeVertexFace0(x + 1, y, z + 1, 1f, 1, faceTextureSlot, textureSlotCount, color, ref vertices.Array[count + 1]);
				this.SetupCubeVertexFace0(x + 1, y + 1, z + 1, 1f, 2, faceTextureSlot, textureSlotCount, color, ref vertices.Array[count + 2]);
				this.SetupCubeVertexFace0(x, y + 1, z + 1, 1f, 3, faceTextureSlot, textureSlotCount, color, ref vertices.Array[count + 3]);
				int count2 = indices.Count;
				indices.Count += 6;
				indices.Array[count2] = count;
				indices.Array[count2 + 1] = count + 2;
				indices.Array[count2 + 2] = count + 1;
				indices.Array[count2 + 3] = count + 2;
				indices.Array[count2 + 4] = count;
				indices.Array[count2 + 5] = count + 3;
			}
			cellValueFast = chunkAtCell3.GetCellValueFast(x + 1 & 15, y, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 1, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices2 = subsetsByFace[1].Vertices;
				DynamicArray<int> indices2 = subsetsByFace[1].Indices;
				int faceTextureSlot2 = block.GetFaceTextureSlot(1, value);
				int count3 = vertices2.Count;
				vertices2.Count += 4;
				this.SetupCubeVertexFace1(x + 1, y, z, 1f, 1, faceTextureSlot2, textureSlotCount, color, ref vertices2.Array[count3]);
				this.SetupCubeVertexFace1(x + 1, y + 1, z, 1f, 2, faceTextureSlot2, textureSlotCount, color, ref vertices2.Array[count3 + 1]);
				this.SetupCubeVertexFace1(x + 1, y + 1, z + 1, 1f, 3, faceTextureSlot2, textureSlotCount, color, ref vertices2.Array[count3 + 2]);
				this.SetupCubeVertexFace1(x + 1, y, z + 1, 1f, 0, faceTextureSlot2, textureSlotCount, color, ref vertices2.Array[count3 + 3]);
				int count4 = indices2.Count;
				indices2.Count += 6;
				indices2.Array[count4] = count3;
				indices2.Array[count4 + 1] = count3 + 2;
				indices2.Array[count4 + 2] = count3 + 1;
				indices2.Array[count4 + 3] = count3 + 2;
				indices2.Array[count4 + 4] = count3;
				indices2.Array[count4 + 5] = count3 + 3;
			}
			cellValueFast = chunkAtCell4.GetCellValueFast(x & 15, y, z - 1 & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 2, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices3 = subsetsByFace[2].Vertices;
				DynamicArray<int> indices3 = subsetsByFace[2].Indices;
				int faceTextureSlot3 = block.GetFaceTextureSlot(2, value);
				int count5 = vertices3.Count;
				vertices3.Count += 4;
				this.SetupCubeVertexFace2(x, y, z, 1f, 1, faceTextureSlot3, textureSlotCount, color, ref vertices3.Array[count5]);
				this.SetupCubeVertexFace2(x + 1, y, z, 1f, 0, faceTextureSlot3, textureSlotCount, color, ref vertices3.Array[count5 + 1]);
				this.SetupCubeVertexFace2(x + 1, y + 1, z, 1f, 3, faceTextureSlot3, textureSlotCount, color, ref vertices3.Array[count5 + 2]);
				this.SetupCubeVertexFace2(x, y + 1, z, 1f, 2, faceTextureSlot3, textureSlotCount, color, ref vertices3.Array[count5 + 3]);
				int count6 = indices3.Count;
				indices3.Count += 6;
				indices3.Array[count6] = count5;
				indices3.Array[count6 + 1] = count5 + 1;
				indices3.Array[count6 + 2] = count5 + 2;
				indices3.Array[count6 + 3] = count5 + 2;
				indices3.Array[count6 + 4] = count5 + 3;
				indices3.Array[count6 + 5] = count5;
			}
			cellValueFast = chunkAtCell5.GetCellValueFast(x - 1 & 15, y, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 3, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices4 = subsetsByFace[3].Vertices;
				DynamicArray<int> indices4 = subsetsByFace[3].Indices;
				int faceTextureSlot4 = block.GetFaceTextureSlot(3, value);
				int count7 = vertices4.Count;
				vertices4.Count += 4;
				this.SetupCubeVertexFace3(x, y, z, 1f, 0, faceTextureSlot4, textureSlotCount, color, ref vertices4.Array[count7]);
				this.SetupCubeVertexFace3(x, y + 1, z, 1f, 3, faceTextureSlot4, textureSlotCount, color, ref vertices4.Array[count7 + 1]);
				this.SetupCubeVertexFace3(x, y + 1, z + 1, 1f, 2, faceTextureSlot4, textureSlotCount, color, ref vertices4.Array[count7 + 2]);
				this.SetupCubeVertexFace3(x, y, z + 1, 1f, 1, faceTextureSlot4, textureSlotCount, color, ref vertices4.Array[count7 + 3]);
				int count8 = indices4.Count;
				indices4.Count += 6;
				indices4.Array[count8] = count7;
				indices4.Array[count8 + 1] = count7 + 1;
				indices4.Array[count8 + 2] = count7 + 2;
				indices4.Array[count8 + 3] = count7 + 2;
				indices4.Array[count8 + 4] = count7 + 3;
				indices4.Array[count8 + 5] = count7;
			}
			cellValueFast = chunkAtCell.GetCellValueFast(x & 15, y + 1, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 4, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices5 = subsetsByFace[4].Vertices;
				DynamicArray<int> indices5 = subsetsByFace[4].Indices;
				int faceTextureSlot5 = block.GetFaceTextureSlot(4, value);
				int count9 = vertices5.Count;
				vertices5.Count += 4;
				this.SetupCubeVertexFace4(x, y + 1, z, 1f, 3, faceTextureSlot5, textureSlotCount, color, ref vertices5.Array[count9]);
				this.SetupCubeVertexFace4(x + 1, y + 1, z, 1f, 2, faceTextureSlot5, textureSlotCount, color, ref vertices5.Array[count9 + 1]);
				this.SetupCubeVertexFace4(x + 1, y + 1, z + 1, 1f, 1, faceTextureSlot5, textureSlotCount, color, ref vertices5.Array[count9 + 2]);
				this.SetupCubeVertexFace4(x, y + 1, z + 1, 1f, 0, faceTextureSlot5, textureSlotCount, color, ref vertices5.Array[count9 + 3]);
				int count10 = indices5.Count;
				indices5.Count += 6;
				indices5.Array[count10] = count9;
				indices5.Array[count10 + 1] = count9 + 1;
				indices5.Array[count10 + 2] = count9 + 2;
				indices5.Array[count10 + 3] = count9 + 2;
				indices5.Array[count10 + 4] = count9 + 3;
				indices5.Array[count10 + 5] = count9;
			}
			cellValueFast = chunkAtCell.GetCellValueFast(x & 15, y - 1, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 5, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices6 = subsetsByFace[5].Vertices;
				DynamicArray<int> indices6 = subsetsByFace[5].Indices;
				int faceTextureSlot6 = block.GetFaceTextureSlot(5, value);
				int count11 = vertices6.Count;
				vertices6.Count += 4;
				this.SetupCubeVertexFace5(x, y, z, 1f, 0, faceTextureSlot6, textureSlotCount, color, ref vertices6.Array[count11]);
				this.SetupCubeVertexFace5(x + 1, y, z, 1f, 1, faceTextureSlot6, textureSlotCount, color, ref vertices6.Array[count11 + 1]);
				this.SetupCubeVertexFace5(x + 1, y, z + 1, 1f, 2, faceTextureSlot6, textureSlotCount, color, ref vertices6.Array[count11 + 2]);
				this.SetupCubeVertexFace5(x, y, z + 1, 1f, 3, faceTextureSlot6, textureSlotCount, color, ref vertices6.Array[count11 + 3]);
				int count12 = indices6.Count;
				indices6.Count += 6;
				indices6.Array[count12] = count11;
				indices6.Array[count12 + 1] = count11 + 2;
				indices6.Array[count12 + 2] = count11 + 1;
				indices6.Array[count12 + 3] = count11 + 2;
				indices6.Array[count12 + 4] = count11;
				indices6.Array[count12 + 5] = count11 + 3;
			}
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x000D64C0 File Offset: 0x000D46C0
		public void GenerateCubeVertices(Block block, int value, int x, int y, int z, float height11, float height21, float height22, float height12, Color sideColor, Color topColor11, Color topColor21, Color topColor22, Color topColor12, int overrideTopTextureSlot, TerrainGeometrySubset[] subsetsByFace)
		{
			int blockIndex = block.BlockIndex;
			TerrainChunk chunkAtCell = this.Terrain.GetChunkAtCell(x, z);
			TerrainChunk chunkAtCell2 = this.Terrain.GetChunkAtCell(x, z + 1);
			TerrainChunk chunkAtCell3 = this.Terrain.GetChunkAtCell(x + 1, z);
			TerrainChunk chunkAtCell4 = this.Terrain.GetChunkAtCell(x, z - 1);
			TerrainChunk chunkAtCell5 = this.Terrain.GetChunkAtCell(x - 1, z);
			int cellValueFast = chunkAtCell2.GetCellValueFast(x & 15, y, z + 1 & 15);
			int textureSlotCount = block.GetTextureSlotCount(value);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 0, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices = subsetsByFace[0].Vertices;
				DynamicArray<int> indices = subsetsByFace[0].Indices;
				int faceTextureSlot = block.GetFaceTextureSlot(0, value);
				int count = vertices.Count;
				vertices.Count += 4;
				this.SetupCubeVertexFace0(x, y, z + 1, 1f, 0, faceTextureSlot, textureSlotCount, sideColor, ref vertices.Array[count]);
				this.SetupCubeVertexFace0(x + 1, y, z + 1, 1f, 1, faceTextureSlot, textureSlotCount, sideColor, ref vertices.Array[count + 1]);
				this.SetupCubeVertexFace0(x + 1, y + 1, z + 1, height22, 2, faceTextureSlot, textureSlotCount, sideColor, ref vertices.Array[count + 2]);
				this.SetupCubeVertexFace0(x, y + 1, z + 1, height12, 3, faceTextureSlot, textureSlotCount, sideColor, ref vertices.Array[count + 3]);
				int count2 = indices.Count;
				indices.Count += 6;
				indices.Array[count2] = count;
				indices.Array[count2 + 1] = count + 2;
				indices.Array[count2 + 2] = count + 1;
				indices.Array[count2 + 3] = count + 2;
				indices.Array[count2 + 4] = count;
				indices.Array[count2 + 5] = count + 3;
			}
			cellValueFast = chunkAtCell3.GetCellValueFast(x + 1 & 15, y, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 1, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices2 = subsetsByFace[1].Vertices;
				DynamicArray<int> indices2 = subsetsByFace[1].Indices;
				int faceTextureSlot2 = block.GetFaceTextureSlot(1, value);
				int count3 = vertices2.Count;
				vertices2.Count += 4;
				this.SetupCubeVertexFace1(x + 1, y, z, 1f, 1, faceTextureSlot2, textureSlotCount, sideColor, ref vertices2.Array[count3]);
				this.SetupCubeVertexFace1(x + 1, y + 1, z, height21, 2, faceTextureSlot2, textureSlotCount, sideColor, ref vertices2.Array[count3 + 1]);
				this.SetupCubeVertexFace1(x + 1, y + 1, z + 1, height22, 3, faceTextureSlot2, textureSlotCount, sideColor, ref vertices2.Array[count3 + 2]);
				this.SetupCubeVertexFace1(x + 1, y, z + 1, 1f, 0, faceTextureSlot2, textureSlotCount, sideColor, ref vertices2.Array[count3 + 3]);
				int count4 = indices2.Count;
				indices2.Count += 6;
				indices2.Array[count4] = count3;
				indices2.Array[count4 + 1] = count3 + 2;
				indices2.Array[count4 + 2] = count3 + 1;
				indices2.Array[count4 + 3] = count3 + 2;
				indices2.Array[count4 + 4] = count3;
				indices2.Array[count4 + 5] = count3 + 3;
			}
			cellValueFast = chunkAtCell4.GetCellValueFast(x & 15, y, z - 1 & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 2, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices3 = subsetsByFace[2].Vertices;
				DynamicArray<int> indices3 = subsetsByFace[2].Indices;
				int faceTextureSlot3 = block.GetFaceTextureSlot(2, value);
				int count5 = vertices3.Count;
				vertices3.Count += 4;
				this.SetupCubeVertexFace2(x, y, z, 1f, 1, faceTextureSlot3, textureSlotCount, sideColor, ref vertices3.Array[count5]);
				this.SetupCubeVertexFace2(x + 1, y, z, 1f, 0, faceTextureSlot3, textureSlotCount, sideColor, ref vertices3.Array[count5 + 1]);
				this.SetupCubeVertexFace2(x + 1, y + 1, z, height21, 3, faceTextureSlot3, textureSlotCount, sideColor, ref vertices3.Array[count5 + 2]);
				this.SetupCubeVertexFace2(x, y + 1, z, height11, 2, faceTextureSlot3, textureSlotCount, sideColor, ref vertices3.Array[count5 + 3]);
				int count6 = indices3.Count;
				indices3.Count += 6;
				indices3.Array[count6] = count5;
				indices3.Array[count6 + 1] = count5 + 1;
				indices3.Array[count6 + 2] = count5 + 2;
				indices3.Array[count6 + 3] = count5 + 2;
				indices3.Array[count6 + 4] = count5 + 3;
				indices3.Array[count6 + 5] = count5;
			}
			cellValueFast = chunkAtCell5.GetCellValueFast(x - 1 & 15, y, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 3, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices4 = subsetsByFace[3].Vertices;
				DynamicArray<int> indices4 = subsetsByFace[3].Indices;
				int faceTextureSlot4 = block.GetFaceTextureSlot(3, value);
				int count7 = vertices4.Count;
				vertices4.Count += 4;
				this.SetupCubeVertexFace3(x, y, z, 1f, 0, faceTextureSlot4, textureSlotCount, sideColor, ref vertices4.Array[count7]);
				this.SetupCubeVertexFace3(x, y + 1, z, height11, 3, faceTextureSlot4, textureSlotCount, sideColor, ref vertices4.Array[count7 + 1]);
				this.SetupCubeVertexFace3(x, y + 1, z + 1, height12, 2, faceTextureSlot4, textureSlotCount, sideColor, ref vertices4.Array[count7 + 2]);
				this.SetupCubeVertexFace3(x, y, z + 1, 1f, 1, faceTextureSlot4, textureSlotCount, sideColor, ref vertices4.Array[count7 + 3]);
				int count8 = indices4.Count;
				indices4.Count += 6;
				indices4.Array[count8] = count7;
				indices4.Array[count8 + 1] = count7 + 1;
				indices4.Array[count8 + 2] = count7 + 2;
				indices4.Array[count8 + 3] = count7 + 2;
				indices4.Array[count8 + 4] = count7 + 3;
				indices4.Array[count8 + 5] = count7;
			}
			cellValueFast = chunkAtCell.GetCellValueFast(x & 15, y + 1, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 4, value, cellValueFast) || height11 < 1f || height12 < 1f || height21 < 1f || height22 < 1f)
			{
				DynamicArray<TerrainVertex> vertices5 = subsetsByFace[4].Vertices;
				DynamicArray<int> indices5 = subsetsByFace[4].Indices;
				int textureSlot = (overrideTopTextureSlot >= 0) ? overrideTopTextureSlot : block.GetFaceTextureSlot(4, value);
				int count9 = vertices5.Count;
				vertices5.Count += 4;
				this.SetupCubeVertexFace4(x, y + 1, z, height11, 3, textureSlot, textureSlotCount, topColor11, ref vertices5.Array[count9]);
				this.SetupCubeVertexFace4(x + 1, y + 1, z, height21, 2, textureSlot, textureSlotCount, topColor21, ref vertices5.Array[count9 + 1]);
				this.SetupCubeVertexFace4(x + 1, y + 1, z + 1, height22, 1, textureSlot, textureSlotCount, topColor22, ref vertices5.Array[count9 + 2]);
				this.SetupCubeVertexFace4(x, y + 1, z + 1, height12, 0, textureSlot, textureSlotCount, topColor12, ref vertices5.Array[count9 + 3]);
				int count10 = indices5.Count;
				indices5.Count += 6;
				indices5.Array[count10] = count9;
				indices5.Array[count10 + 1] = count9 + 1;
				indices5.Array[count10 + 2] = count9 + 2;
				indices5.Array[count10 + 3] = count9 + 2;
				indices5.Array[count10 + 4] = count9 + 3;
				indices5.Array[count10 + 5] = count9;
			}
			cellValueFast = chunkAtCell.GetCellValueFast(x & 15, y - 1, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 5, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices6 = subsetsByFace[5].Vertices;
				DynamicArray<int> indices6 = subsetsByFace[5].Indices;
				int faceTextureSlot5 = block.GetFaceTextureSlot(5, value);
				int count11 = vertices6.Count;
				vertices6.Count += 4;
				this.SetupCubeVertexFace5(x, y, z, 1f, 0, faceTextureSlot5, textureSlotCount, sideColor, ref vertices6.Array[count11]);
				this.SetupCubeVertexFace5(x + 1, y, z, 1f, 1, faceTextureSlot5, textureSlotCount, sideColor, ref vertices6.Array[count11 + 1]);
				this.SetupCubeVertexFace5(x + 1, y, z + 1, 1f, 2, faceTextureSlot5, textureSlotCount, sideColor, ref vertices6.Array[count11 + 2]);
				this.SetupCubeVertexFace5(x, y, z + 1, 1f, 3, faceTextureSlot5, textureSlotCount, sideColor, ref vertices6.Array[count11 + 3]);
				int count12 = indices6.Count;
				indices6.Count += 6;
				indices6.Array[count12] = count11;
				indices6.Array[count12 + 1] = count11 + 2;
				indices6.Array[count12 + 2] = count11 + 1;
				indices6.Array[count12 + 3] = count11 + 2;
				indices6.Array[count12 + 4] = count11;
				indices6.Array[count12 + 5] = count11 + 3;
			}
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x000D6E1C File Offset: 0x000D501C
		public void GenerateCubeVertices(Block block, int value, int x, int y, int z, int rotationX, int rotationY, int rotationZ, Color color, TerrainGeometrySubset[] subsetsByFace)
		{
			int blockIndex = block.BlockIndex;
			TerrainChunk chunkAtCell = this.Terrain.GetChunkAtCell(x, z);
			TerrainChunk chunkAtCell2 = this.Terrain.GetChunkAtCell(x, z + 1);
			TerrainChunk chunkAtCell3 = this.Terrain.GetChunkAtCell(x + 1, z);
			TerrainChunk chunkAtCell4 = this.Terrain.GetChunkAtCell(x, z - 1);
			TerrainChunk chunkAtCell5 = this.Terrain.GetChunkAtCell(x - 1, z);
			int cellValueFast = chunkAtCell2.GetCellValueFast(x & 15, y, z + 1 & 15);
			int textureSlotCount = block.GetTextureSlotCount(value);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 0, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices = subsetsByFace[0].Vertices;
				DynamicArray<int> indices = subsetsByFace[0].Indices;
				int faceTextureSlot = block.GetFaceTextureSlot(0, value);
				int count = vertices.Count;
				vertices.Count += 4;
				this.SetupCubeVertexFace0(x, y, z + 1, 1f, rotationZ, faceTextureSlot, textureSlotCount, color, ref vertices.Array[count]);
				this.SetupCubeVertexFace0(x + 1, y, z + 1, 1f, 1 + rotationZ, faceTextureSlot, textureSlotCount, color, ref vertices.Array[count + 1]);
				this.SetupCubeVertexFace0(x + 1, y + 1, z + 1, 1f, 2 + rotationZ, faceTextureSlot, textureSlotCount, color, ref vertices.Array[count + 2]);
				this.SetupCubeVertexFace0(x, y + 1, z + 1, 1f, 3 + rotationZ, faceTextureSlot, textureSlotCount, color, ref vertices.Array[count + 3]);
				int count2 = indices.Count;
				indices.Count += 6;
				indices.Array[count2] = count;
				indices.Array[count2 + 1] = count + 2;
				indices.Array[count2 + 2] = count + 1;
				indices.Array[count2 + 3] = count + 2;
				indices.Array[count2 + 4] = count;
				indices.Array[count2 + 5] = count + 3;
			}
			cellValueFast = chunkAtCell3.GetCellValueFast(x + 1 & 15, y, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 1, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices2 = subsetsByFace[1].Vertices;
				DynamicArray<int> indices2 = subsetsByFace[1].Indices;
				int faceTextureSlot2 = block.GetFaceTextureSlot(1, value);
				int count3 = vertices2.Count;
				vertices2.Count += 4;
				this.SetupCubeVertexFace1(x + 1, y, z, 1f, 1 + rotationX, faceTextureSlot2, textureSlotCount, color, ref vertices2.Array[count3]);
				this.SetupCubeVertexFace1(x + 1, y + 1, z, 1f, 2 + rotationX, faceTextureSlot2, textureSlotCount, color, ref vertices2.Array[count3 + 1]);
				this.SetupCubeVertexFace1(x + 1, y + 1, z + 1, 1f, 3 + rotationX, faceTextureSlot2, textureSlotCount, color, ref vertices2.Array[count3 + 2]);
				this.SetupCubeVertexFace1(x + 1, y, z + 1, 1f, rotationX, faceTextureSlot2, textureSlotCount, color, ref vertices2.Array[count3 + 3]);
				int count4 = indices2.Count;
				indices2.Count += 6;
				indices2.Array[count4] = count3;
				indices2.Array[count4 + 1] = count3 + 2;
				indices2.Array[count4 + 2] = count3 + 1;
				indices2.Array[count4 + 3] = count3 + 2;
				indices2.Array[count4 + 4] = count3;
				indices2.Array[count4 + 5] = count3 + 3;
			}
			cellValueFast = chunkAtCell4.GetCellValueFast(x & 15, y, z - 1 & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 2, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices3 = subsetsByFace[2].Vertices;
				DynamicArray<int> indices3 = subsetsByFace[2].Indices;
				int faceTextureSlot3 = block.GetFaceTextureSlot(2, value);
				int count5 = vertices3.Count;
				vertices3.Count += 4;
				this.SetupCubeVertexFace2(x, y, z, 1f, 1 + rotationZ, faceTextureSlot3, textureSlotCount, color, ref vertices3.Array[count5]);
				this.SetupCubeVertexFace2(x + 1, y, z, 1f, rotationZ, faceTextureSlot3, textureSlotCount, color, ref vertices3.Array[count5 + 1]);
				this.SetupCubeVertexFace2(x + 1, y + 1, z, 1f, 3 + rotationZ, faceTextureSlot3, textureSlotCount, color, ref vertices3.Array[count5 + 2]);
				this.SetupCubeVertexFace2(x, y + 1, z, 1f, 2 + rotationZ, faceTextureSlot3, textureSlotCount, color, ref vertices3.Array[count5 + 3]);
				int count6 = indices3.Count;
				indices3.Count += 6;
				indices3.Array[count6] = count5;
				indices3.Array[count6 + 1] = count5 + 1;
				indices3.Array[count6 + 2] = count5 + 2;
				indices3.Array[count6 + 3] = count5 + 2;
				indices3.Array[count6 + 4] = count5 + 3;
				indices3.Array[count6 + 5] = count5;
			}
			cellValueFast = chunkAtCell5.GetCellValueFast(x - 1 & 15, y, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 3, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices4 = subsetsByFace[3].Vertices;
				DynamicArray<int> indices4 = subsetsByFace[3].Indices;
				int faceTextureSlot4 = block.GetFaceTextureSlot(3, value);
				int count7 = vertices4.Count;
				vertices4.Count += 4;
				this.SetupCubeVertexFace3(x, y, z, 1f, rotationX, faceTextureSlot4, textureSlotCount, color, ref vertices4.Array[count7]);
				this.SetupCubeVertexFace3(x, y + 1, z, 1f, 3 + rotationX, faceTextureSlot4, textureSlotCount, color, ref vertices4.Array[count7 + 1]);
				this.SetupCubeVertexFace3(x, y + 1, z + 1, 1f, 2 + rotationX, faceTextureSlot4, textureSlotCount, color, ref vertices4.Array[count7 + 2]);
				this.SetupCubeVertexFace3(x, y, z + 1, 1f, 1 + rotationX, faceTextureSlot4, textureSlotCount, color, ref vertices4.Array[count7 + 3]);
				int count8 = indices4.Count;
				indices4.Count += 6;
				indices4.Array[count8] = count7;
				indices4.Array[count8 + 1] = count7 + 1;
				indices4.Array[count8 + 2] = count7 + 2;
				indices4.Array[count8 + 3] = count7 + 2;
				indices4.Array[count8 + 4] = count7 + 3;
				indices4.Array[count8 + 5] = count7;
			}
			cellValueFast = chunkAtCell.GetCellValueFast(x & 15, y + 1, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 4, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices5 = subsetsByFace[4].Vertices;
				DynamicArray<int> indices5 = subsetsByFace[4].Indices;
				int faceTextureSlot5 = block.GetFaceTextureSlot(4, value);
				int count9 = vertices5.Count;
				vertices5.Count += 4;
				this.SetupCubeVertexFace4(x, y + 1, z, 1f, 3 + rotationY, faceTextureSlot5, textureSlotCount, color, ref vertices5.Array[count9]);
				this.SetupCubeVertexFace4(x + 1, y + 1, z, 1f, 2 + rotationY, faceTextureSlot5, textureSlotCount, color, ref vertices5.Array[count9 + 1]);
				this.SetupCubeVertexFace4(x + 1, y + 1, z + 1, 1f, 1 + rotationY, faceTextureSlot5, textureSlotCount, color, ref vertices5.Array[count9 + 2]);
				this.SetupCubeVertexFace4(x, y + 1, z + 1, 1f, rotationY, faceTextureSlot5, textureSlotCount, color, ref vertices5.Array[count9 + 3]);
				int count10 = indices5.Count;
				indices5.Count += 6;
				indices5.Array[count10] = count9;
				indices5.Array[count10 + 1] = count9 + 1;
				indices5.Array[count10 + 2] = count9 + 2;
				indices5.Array[count10 + 3] = count9 + 2;
				indices5.Array[count10 + 4] = count9 + 3;
				indices5.Array[count10 + 5] = count9;
			}
			cellValueFast = chunkAtCell.GetCellValueFast(x & 15, y - 1, z & 15);
			if (block.ShouldGenerateFace(this.SubsystemTerrain, 5, value, cellValueFast))
			{
				DynamicArray<TerrainVertex> vertices6 = subsetsByFace[5].Vertices;
				DynamicArray<int> indices6 = subsetsByFace[5].Indices;
				int faceTextureSlot6 = block.GetFaceTextureSlot(5, value);
				int count11 = vertices6.Count;
				vertices6.Count += 4;
				this.SetupCubeVertexFace5(x, y, z, 1f, rotationY, faceTextureSlot6, textureSlotCount, color, ref vertices6.Array[count11]);
				this.SetupCubeVertexFace5(x + 1, y, z, 1f, 1 + rotationY, faceTextureSlot6, textureSlotCount, color, ref vertices6.Array[count11 + 1]);
				this.SetupCubeVertexFace5(x + 1, y, z + 1, 1f, 2 + rotationY, faceTextureSlot6, textureSlotCount, color, ref vertices6.Array[count11 + 2]);
				this.SetupCubeVertexFace5(x, y, z + 1, 1f, 3 + rotationY, faceTextureSlot6, textureSlotCount, color, ref vertices6.Array[count11 + 3]);
				int count12 = indices6.Count;
				indices6.Count += 6;
				indices6.Array[count12] = count11;
				indices6.Array[count12 + 1] = count11 + 2;
				indices6.Array[count12 + 2] = count11 + 1;
				indices6.Array[count12 + 3] = count11 + 2;
				indices6.Array[count12 + 4] = count11;
				indices6.Array[count12 + 5] = count11 + 3;
			}
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x000D77A8 File Offset: 0x000D59A8
		public void GenerateMeshVertices(Block block, int x, int y, int z, BlockMesh blockMesh, Color color, Matrix? matrix, TerrainGeometrySubset subset)
		{
			DynamicArray<TerrainVertex> vertices = subset.Vertices;
			DynamicArray<int> indices = subset.Indices;
			int count = vertices.Count;
			int cellLightFast = this.Terrain.GetCellLightFast(x, y, z);
			float num = LightingManager.LightIntensityByLightValue[cellLightFast];
			vertices.Count += blockMesh.Vertices.Count;
			for (int i = 0; i < blockMesh.Vertices.Count; i++)
			{
				BlockMeshVertex blockMeshVertex = blockMesh.Vertices.Array[i];
				Vector3 vector = blockMeshVertex.Position;
				if (matrix != null)
				{
					vector = Vector3.Transform(blockMeshVertex.Position, matrix.Value);
				}
				Color color2;
				if (blockMeshVertex.IsEmissive)
				{
					color2 = new Color(color.R * blockMeshVertex.Color.R / byte.MaxValue, color.G * blockMeshVertex.Color.G / byte.MaxValue, color.B * blockMeshVertex.Color.B / byte.MaxValue);
				}
				else
				{
					float num2 = num / 255f;
					color2 = new Color((byte)((float)(color.R * blockMeshVertex.Color.R) * num2), (byte)((float)(color.G * blockMeshVertex.Color.G) * num2), (byte)((float)(color.B * blockMeshVertex.Color.B) * num2));
				}
				BlockGeometryGenerator.SetupVertex((float)x + vector.X, (float)y + vector.Y, (float)z + vector.Z, color2, blockMeshVertex.TextureCoordinates.X, blockMeshVertex.TextureCoordinates.Y, ref vertices.Array[count + i]);
			}
			if (blockMesh.Sides != null)
			{
				for (int j = 0; j < 6; j++)
				{
					Point3 point = CellFace.FaceToPoint3(j);
					int cellValueFastChunkExists = this.Terrain.GetCellValueFastChunkExists(x + point.X, y + point.Y, z + point.Z);
					this.m_visibleSides[j] = BlocksManager.Blocks[Terrain.ExtractContents(cellValueFastChunkExists)].IsFaceTransparent(this.SubsystemTerrain, CellFace.OppositeFace(j), cellValueFastChunkExists);
				}
				for (int k = 0; k < blockMesh.Indices.Count / 3; k++)
				{
					int num3 = (int)((blockMesh.Sides == null) ? -1 : blockMesh.Sides.Array[k]);
					if (num3 < 0 || this.m_visibleSides[num3])
					{
						indices.Add((int)blockMesh.Indices.Array[3 * k] + count);
						indices.Add((int)blockMesh.Indices.Array[3 * k + 1] + count);
						indices.Add((int)blockMesh.Indices.Array[3 * k + 2] + count);
					}
				}
				return;
			}
			for (int l = 0; l < blockMesh.Indices.Count; l++)
			{
				indices.Add((int)blockMesh.Indices.Array[l] + count);
			}
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x000D7AB4 File Offset: 0x000D5CB4
		public void GenerateShadedMeshVertices(Block block, int x, int y, int z, BlockMesh blockMesh, Color color, Matrix? matrix, int[] facesMap, TerrainGeometrySubset subset)
		{
			this.CalculateCornerLights(x, y, z);
			DynamicArray<TerrainVertex> vertices = subset.Vertices;
			DynamicArray<int> indices = subset.Indices;
			int count = vertices.Count;
			vertices.Count += blockMesh.Vertices.Count;
			for (int i = 0; i < blockMesh.Vertices.Count; i++)
			{
				BlockMeshVertex blockMeshVertex = blockMesh.Vertices.Array[i];
				Vector3 vector = blockMeshVertex.Position;
				if (matrix != null)
				{
					vector = Vector3.Transform(vector, matrix.Value);
				}
				Color color2;
				if (blockMeshVertex.IsEmissive)
				{
					color2 = new Color(color.R * blockMeshVertex.Color.R / byte.MaxValue, color.G * blockMeshVertex.Color.G / byte.MaxValue, color.B * blockMeshVertex.Color.B / byte.MaxValue);
				}
				else
				{
					int face = (facesMap != null) ? facesMap[(int)blockMeshVertex.Face] : ((int)blockMeshVertex.Face);
					float num = this.InterpolateCornerLights(face, vector) / 255f;
					color2 = new Color((byte)((float)(color.R * blockMeshVertex.Color.R) * num), (byte)((float)(color.G * blockMeshVertex.Color.G) * num), (byte)((float)(color.B * blockMeshVertex.Color.B) * num));
				}
				BlockGeometryGenerator.SetupVertex((float)x + vector.X, (float)y + vector.Y, (float)z + vector.Z, color2, blockMeshVertex.TextureCoordinates.X, blockMeshVertex.TextureCoordinates.Y, ref vertices.Array[count + i]);
			}
			if (blockMesh.Sides != null)
			{
				for (int j = 0; j < 6; j++)
				{
					Point3 point = CellFace.FaceToPoint3(j);
					int cellValueFastChunkExists = this.Terrain.GetCellValueFastChunkExists(x + point.X, y + point.Y, z + point.Z);
					this.m_visibleSides[j] = BlocksManager.Blocks[Terrain.ExtractContents(cellValueFastChunkExists)].IsFaceTransparent(this.SubsystemTerrain, CellFace.OppositeFace(j), cellValueFastChunkExists);
				}
				for (int k = 0; k < blockMesh.Indices.Count / 3; k++)
				{
					int num2 = (int)((blockMesh.Sides == null) ? -1 : blockMesh.Sides.Array[k]);
					if (num2 < 0 || this.m_visibleSides[(facesMap != null) ? facesMap[num2] : num2])
					{
						indices.Add((int)blockMesh.Indices.Array[3 * k] + count);
						indices.Add((int)blockMesh.Indices.Array[3 * k + 1] + count);
						indices.Add((int)blockMesh.Indices.Array[3 * k + 2] + count);
					}
				}
				return;
			}
			for (int l = 0; l < blockMesh.Indices.Count; l++)
			{
				indices.Add((int)blockMesh.Indices.Array[l] + count);
			}
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x000D7DD0 File Offset: 0x000D5FD0
		public void GenerateWireVertices(int value, int x, int y, int z, int mountingFace, float centerBoxSize, Vector2 centerOffset, TerrainGeometrySubset subset)
		{
			if (this.SubsystemElectricity == null)
			{
				return;
			}
			Color color = WireBlock.WireColor;
			int num = Terrain.ExtractContents(value);
			if (num == 133)
			{
				int? color2 = WireBlock.GetColor(Terrain.ExtractData(value));
				if (color2 != null)
				{
					color = SubsystemPalette.GetColor(this, color2);
				}
			}
			int num2 = Terrain.ExtractLight(value);
			float num3 = LightingManager.LightIntensityByLightValue[num2];
			Vector3 v = new Vector3((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f) - 0.5f * CellFace.FaceToVector3(mountingFace);
			Vector3 vector = CellFace.FaceToVector3(mountingFace);
			Vector2 v2 = new Vector2(0.9376f, 0.0001f);
			Vector2 v3 = new Vector2(0.03125f, 0.0055078124f);
			Point3 point = CellFace.FaceToPoint3(mountingFace);
			int cellContents = this.Terrain.GetCellContents(x - point.X, y - point.Y, z - point.Z);
			bool flag = cellContents == 2 || cellContents == 7 || cellContents == 8 || cellContents == 6 || cellContents == 62 || cellContents == 72;
			Vector3 v4 = CellFace.FaceToVector3(SubsystemElectricity.GetConnectorFace(mountingFace, ElectricConnectorDirection.Top));
			Vector3 vector2 = CellFace.FaceToVector3(SubsystemElectricity.GetConnectorFace(mountingFace, ElectricConnectorDirection.Left)) * centerOffset.X + v4 * centerOffset.Y;
			int num4 = 0;
			this.m_tmpConnectionPaths.Clear();
			this.SubsystemElectricity.GetAllConnectedNeighbors(x, y, z, mountingFace, this.m_tmpConnectionPaths);
			foreach (ElectricConnectionPath tmpConnectionPath in this.m_tmpConnectionPaths)
			{
				if ((num4 & 1 << tmpConnectionPath.ConnectorFace) == 0)
				{
					ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(mountingFace, 0, tmpConnectionPath.ConnectorFace);
					if (!(centerOffset == Vector2.Zero) || connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.In)
					{
						num4 |= 1 << tmpConnectionPath.ConnectorFace;
						Color color3 = color;
						if (num != 133)
						{
							int cellValue = this.Terrain.GetCellValue(x + tmpConnectionPath.NeighborOffsetX, y + tmpConnectionPath.NeighborOffsetY, z + tmpConnectionPath.NeighborOffsetZ);
							if (Terrain.ExtractContents(cellValue) == 133)
							{
								int? color4 = WireBlock.GetColor(Terrain.ExtractData(cellValue));
								if (color4 != null)
								{
									color3 = SubsystemPalette.GetColor(this, color4);
								}
							}
						}
						Vector3 vector3 = (connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.In) ? CellFace.FaceToVector3(tmpConnectionPath.ConnectorFace) : (-Vector3.Normalize(vector2));
						Vector3 vector4 = Vector3.Cross(vector, vector3);
						float s = (centerBoxSize >= 0f) ? MathUtils.Max(0.03125f, centerBoxSize / 2f) : (centerBoxSize / 2f);
						float num5 = (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In) ? 0.03125f : 0.5f;
						float num6 = (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In) ? 0f : ((tmpConnectionPath.ConnectorFace == tmpConnectionPath.NeighborFace) ? (num5 + 0.03125f) : ((tmpConnectionPath.ConnectorFace != CellFace.OppositeFace(tmpConnectionPath.NeighborFace)) ? num5 : (num5 - 0.03125f)));
						Vector3 v5 = v - vector4 * 0.03125f + vector3 * s + vector2;
						Vector3 vector5 = v - vector4 * 0.03125f + vector3 * num5;
						Vector3 vector6 = v + vector4 * 0.03125f + vector3 * num5;
						Vector3 v6 = v + vector4 * 0.03125f + vector3 * s + vector2;
						Vector3 vector7 = v + vector * 0.03125f + vector3 * (centerBoxSize / 2f) + vector2;
						Vector3 vector8 = v + vector * 0.03125f + vector3 * num6;
						if (flag && centerBoxSize == 0f)
						{
							Vector3 vector9 = 0.25f * BlockGeometryGenerator.GetRandomWireOffset(0.5f * (v5 + v6), vector);
							v5 += vector9;
							v6 += vector9;
							vector7 += vector9;
						}
						Vector2 vector10 = v2 + v3 * new Vector2(MathUtils.Max(0.0625f, centerBoxSize), 0f);
						Vector2 vector11 = v2 + v3 * new Vector2(num5 * 2f, 0f);
						Vector2 vector12 = v2 + v3 * new Vector2(num5 * 2f, 1f);
						Vector2 vector13 = v2 + v3 * new Vector2(MathUtils.Max(0.0625f, centerBoxSize), 1f);
						Vector2 vector14 = v2 + v3 * new Vector2(centerBoxSize, 0.5f);
						Vector2 vector15 = v2 + v3 * new Vector2(num6 * 2f, 0.5f);
						int num7 = Terrain.ExtractLight(this.Terrain.GetCellValue(x + tmpConnectionPath.NeighborOffsetX, y + tmpConnectionPath.NeighborOffsetY, z + tmpConnectionPath.NeighborOffsetZ));
						float num8 = LightingManager.LightIntensityByLightValue[num7];
						float num9 = 0.5f * (num3 + num8);
						float num10 = LightingManager.CalculateLighting(-vector4);
						float num11 = LightingManager.CalculateLighting(vector4);
						float num12 = LightingManager.CalculateLighting(vector);
						float num13 = num10 * num3;
						float num14 = num10 * num9;
						float num15 = num11 * num9;
						float num16 = num11 * num3;
						float num17 = num12 * num3;
						float num18 = num12 * num9;
						Color color5 = new Color((byte)((float)color3.R * num13), (byte)((float)color3.G * num13), (byte)((float)color3.B * num13));
						Color color6 = new Color((byte)((float)color3.R * num14), (byte)((float)color3.G * num14), (byte)((float)color3.B * num14));
						Color color7 = new Color((byte)((float)color3.R * num15), (byte)((float)color3.G * num15), (byte)((float)color3.B * num15));
						Color color8 = new Color((byte)((float)color3.R * num16), (byte)((float)color3.G * num16), (byte)((float)color3.B * num16));
						Color color9 = new Color((byte)((float)color3.R * num17), (byte)((float)color3.G * num17), (byte)((float)color3.B * num17));
						Color color10 = new Color((byte)((float)color3.R * num18), (byte)((float)color3.G * num18), (byte)((float)color3.B * num18));
						int count = subset.Vertices.Count;
						subset.Vertices.Count += 6;
						TerrainVertex[] array = subset.Vertices.Array;
						BlockGeometryGenerator.SetupVertex(v5.X, v5.Y, v5.Z, color5, vector10.X, vector10.Y, ref array[count]);
						BlockGeometryGenerator.SetupVertex(vector5.X, vector5.Y, vector5.Z, color6, vector11.X, vector11.Y, ref array[count + 1]);
						BlockGeometryGenerator.SetupVertex(vector6.X, vector6.Y, vector6.Z, color7, vector12.X, vector12.Y, ref array[count + 2]);
						BlockGeometryGenerator.SetupVertex(v6.X, v6.Y, v6.Z, color8, vector13.X, vector13.Y, ref array[count + 3]);
						BlockGeometryGenerator.SetupVertex(vector7.X, vector7.Y, vector7.Z, color9, vector14.X, vector14.Y, ref array[count + 4]);
						BlockGeometryGenerator.SetupVertex(vector8.X, vector8.Y, vector8.Z, color10, vector15.X, vector15.Y, ref array[count + 5]);
						int count2 = subset.Indices.Count;
						subset.Indices.Count += ((connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In) ? 15 : 12);
						int[] array2 = subset.Indices.Array;
						array2[count2] = count;
						array2[count2 + 1] = count + 5;
						array2[count2 + 2] = count + 1;
						array2[count2 + 3] = count + 5;
						array2[count2 + 4] = count;
						array2[count2 + 5] = count + 4;
						array2[count2 + 6] = count + 4;
						array2[count2 + 7] = count + 2;
						array2[count2 + 8] = count + 5;
						array2[count2 + 9] = count + 2;
						array2[count2 + 10] = count + 4;
						array2[count2 + 11] = count + 3;
						if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In)
						{
							array2[count2 + 12] = count + 2;
							array2[count2 + 13] = count + 1;
							array2[count2 + 14] = count + 5;
						}
					}
				}
			}
			if (centerBoxSize != 0f || (num4 == 0 && num != 133))
			{
				return;
			}
			for (int i = 0; i < 6; i++)
			{
				if (i != mountingFace && i != CellFace.OppositeFace(mountingFace) && (num4 & 1 << i) == 0)
				{
					Vector3 vector16 = CellFace.FaceToVector3(i);
					Vector3 v7 = Vector3.Cross(vector, vector16);
					Vector3 v8 = v - v7 * 0.03125f + vector16 * 0.03125f;
					Vector3 v9 = v + v7 * 0.03125f + vector16 * 0.03125f;
					Vector3 vector17 = v + vector * 0.03125f;
					if (flag)
					{
						Vector3 vector18 = 0.25f * BlockGeometryGenerator.GetRandomWireOffset(0.5f * (v8 + v9), vector);
						v8 += vector18;
						v9 += vector18;
						vector17 += vector18;
					}
					Vector2 vector19 = v2 + v3 * new Vector2(0.0625f, 0f);
					Vector2 vector20 = v2 + v3 * new Vector2(0.0625f, 1f);
					Vector2 vector21 = v2 + v3 * new Vector2(0f, 0.5f);
					float num19 = LightingManager.CalculateLighting(vector16) * num3;
					float num20 = LightingManager.CalculateLighting(vector) * num3;
					Color color11 = new Color((byte)((float)color.R * num19), (byte)((float)color.G * num19), (byte)((float)color.B * num19));
					Color color12 = new Color((byte)((float)color.R * num20), (byte)((float)color.G * num20), (byte)((float)color.B * num20));
					int count3 = subset.Vertices.Count;
					subset.Vertices.Count += 3;
					TerrainVertex[] array3 = subset.Vertices.Array;
					BlockGeometryGenerator.SetupVertex(v8.X, v8.Y, v8.Z, color11, vector19.X, vector19.Y, ref array3[count3]);
					BlockGeometryGenerator.SetupVertex(v9.X, v9.Y, v9.Z, color11, vector20.X, vector20.Y, ref array3[count3 + 1]);
					BlockGeometryGenerator.SetupVertex(vector17.X, vector17.Y, vector17.Z, color12, vector21.X, vector21.Y, ref array3[count3 + 2]);
					int count4 = subset.Indices.Count;
					subset.Indices.Count += 3;
					int[] array4 = subset.Indices.Array;
					array4[count4] = count3;
					array4[count4 + 1] = count3 + 2;
					array4[count4 + 2] = count3 + 1;
				}
			}
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x000D89F4 File Offset: 0x000D6BF4
		public static void CalculateCubeVertexLight(int value, ref int light, ref int shadow)
		{
			int num = Terrain.ExtractContents(value);
			if (num == 0)
			{
				light = Math.Max(light, Terrain.ExtractLight(value));
				return;
			}
			light = Math.Max(light, Terrain.ExtractLight(value));
			shadow += BlocksManager.Blocks[num].GetShadowStrength(value);
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x000D8A3C File Offset: 0x000D6C3C
		public static int CombineLightAndShadow(int light, int shadow)
		{
			return MathUtils.Max(light - MathUtils.Max(shadow / 7, 0), 0);
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x000D8A50 File Offset: 0x000D6C50
		public int CalculateVertexLightFace0(int x, int y, int z)
		{
			int light = 0;
			int shadow = 0;
			TerrainChunk chunkAtCell = this.Terrain.GetChunkAtCell(x - 1, z);
			int num = TerrainChunk.CalculateCellIndex(x - 1 & 15, y, z & 15);
			int cellValueFast = chunkAtCell.GetCellValueFast(num - 1);
			int cellValueFast2 = chunkAtCell.GetCellValueFast(num);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast, ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast2, ref light, ref shadow);
			TerrainChunk chunkAtCell2 = this.Terrain.GetChunkAtCell(x, z);
			int num2 = TerrainChunk.CalculateCellIndex(x & 15, y, z & 15);
			int cellValueFast3 = chunkAtCell2.GetCellValueFast(num2 - 1);
			int cellValueFast4 = chunkAtCell2.GetCellValueFast(num2);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast3, ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast4, ref light, ref shadow);
			return BlockGeometryGenerator.CombineLightAndShadow(light, shadow);
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x000D8B00 File Offset: 0x000D6D00
		public int CalculateVertexLightFace1(int x, int y, int z)
		{
			int light = 0;
			int shadow = 0;
			TerrainChunk chunkAtCell = this.Terrain.GetChunkAtCell(x, z - 1);
			int num = TerrainChunk.CalculateCellIndex(x & 15, y, z - 1 & 15);
			int cellValueFast = chunkAtCell.GetCellValueFast(num - 1);
			int cellValueFast2 = chunkAtCell.GetCellValueFast(num);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast, ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast2, ref light, ref shadow);
			TerrainChunk chunkAtCell2 = this.Terrain.GetChunkAtCell(x, z);
			int num2 = TerrainChunk.CalculateCellIndex(x & 15, y, z & 15);
			int cellValueFast3 = chunkAtCell2.GetCellValueFast(num2 - 1);
			int cellValueFast4 = chunkAtCell2.GetCellValueFast(num2);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast3, ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast4, ref light, ref shadow);
			return BlockGeometryGenerator.CombineLightAndShadow(light, shadow);
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x000D8BB0 File Offset: 0x000D6DB0
		public int CalculateVertexLightFace2(int x, int y, int z)
		{
			int light = 0;
			int shadow = 0;
			TerrainChunk chunkAtCell = this.Terrain.GetChunkAtCell(x - 1, z - 1);
			int num = TerrainChunk.CalculateCellIndex(x - 1 & 15, y, z - 1 & 15);
			int cellValueFast = chunkAtCell.GetCellValueFast(num - 1);
			int cellValueFast2 = chunkAtCell.GetCellValueFast(num);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast, ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast2, ref light, ref shadow);
			TerrainChunk chunkAtCell2 = this.Terrain.GetChunkAtCell(x, z - 1);
			int num2 = TerrainChunk.CalculateCellIndex(x & 15, y, z - 1 & 15);
			int cellValueFast3 = chunkAtCell2.GetCellValueFast(num2 - 1);
			int cellValueFast4 = chunkAtCell2.GetCellValueFast(num2);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast3, ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast4, ref light, ref shadow);
			return BlockGeometryGenerator.CombineLightAndShadow(light, shadow);
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x000D8C68 File Offset: 0x000D6E68
		public int CalculateVertexLightFace3(int x, int y, int z)
		{
			int light = 0;
			int shadow = 0;
			TerrainChunk chunkAtCell = this.Terrain.GetChunkAtCell(x - 1, z - 1);
			int num = TerrainChunk.CalculateCellIndex(x - 1 & 15, y, z - 1 & 15);
			int cellValueFast = chunkAtCell.GetCellValueFast(num - 1);
			int cellValueFast2 = chunkAtCell.GetCellValueFast(num);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast, ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast2, ref light, ref shadow);
			TerrainChunk chunkAtCell2 = this.Terrain.GetChunkAtCell(x - 1, z);
			int num2 = TerrainChunk.CalculateCellIndex(x - 1 & 15, y, z & 15);
			int cellValueFast3 = chunkAtCell2.GetCellValueFast(num2 - 1);
			int cellValueFast4 = chunkAtCell2.GetCellValueFast(num2);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast3, ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(cellValueFast4, ref light, ref shadow);
			return BlockGeometryGenerator.CombineLightAndShadow(light, shadow);
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x000D8D20 File Offset: 0x000D6F20
		public int CalculateVertexLightFace4(int x, int y, int z)
		{
			int light = 0;
			int shadow = 0;
			BlockGeometryGenerator.CalculateCubeVertexLight(this.Terrain.GetCellValueFastChunkExists(x - 1, y, z - 1), ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(this.Terrain.GetCellValueFastChunkExists(x, y, z - 1), ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(this.Terrain.GetCellValueFastChunkExists(x - 1, y, z), ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(this.Terrain.GetCellValueFastChunkExists(x, y, z), ref light, ref shadow);
			return BlockGeometryGenerator.CombineLightAndShadow(light, shadow);
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x000D8D9C File Offset: 0x000D6F9C
		public int CalculateVertexLightFace5(int x, int y, int z)
		{
			int light = 0;
			int shadow = 0;
			BlockGeometryGenerator.CalculateCubeVertexLight(this.Terrain.GetCellValueFastChunkExists(x - 1, y - 1, z - 1), ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(this.Terrain.GetCellValueFastChunkExists(x, y - 1, z - 1), ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(this.Terrain.GetCellValueFastChunkExists(x - 1, y - 1, z), ref light, ref shadow);
			BlockGeometryGenerator.CalculateCubeVertexLight(this.Terrain.GetCellValueFastChunkExists(x, y - 1, z), ref light, ref shadow);
			return BlockGeometryGenerator.CombineLightAndShadow(light, shadow);
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x000D8E20 File Offset: 0x000D7020
		public void SetupCubeVertexFace0(int x, int y, int z, float height, int corner, int textureSlot, int textureSlotCount, Color color, ref TerrainVertex vertex)
		{
			float y2 = (float)y + height - 1f;
			int light = this.CalculateVertexLightFace0(x, y, z);
			BlockGeometryGenerator.SetupCornerVertex((float)x, y2, (float)z, color, light, 0, textureSlot, textureSlotCount, corner, ref vertex);
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x000D8E5C File Offset: 0x000D705C
		public void SetupCubeVertexFace1(int x, int y, int z, float height, int corner, int textureSlot, int textureSlotCount, Color color, ref TerrainVertex vertex)
		{
			float y2 = (float)y + height - 1f;
			int light = this.CalculateVertexLightFace1(x, y, z);
			BlockGeometryGenerator.SetupCornerVertex((float)x, y2, (float)z, color, light, 1, textureSlot, textureSlotCount, corner, ref vertex);
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x000D8E98 File Offset: 0x000D7098
		public void SetupCubeVertexFace2(int x, int y, int z, float height, int corner, int textureSlot, int textureSlotCount, Color color, ref TerrainVertex vertex)
		{
			float y2 = (float)y + height - 1f;
			int light = this.CalculateVertexLightFace2(x, y, z);
			BlockGeometryGenerator.SetupCornerVertex((float)x, y2, (float)z, color, light, 2, textureSlot, textureSlotCount, corner, ref vertex);
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x000D8ED4 File Offset: 0x000D70D4
		public void SetupCubeVertexFace3(int x, int y, int z, float height, int corner, int textureSlot, int textureSlotCount, Color color, ref TerrainVertex vertex)
		{
			float y2 = (float)y + height - 1f;
			int light = this.CalculateVertexLightFace3(x, y, z);
			BlockGeometryGenerator.SetupCornerVertex((float)x, y2, (float)z, color, light, 3, textureSlot, textureSlotCount, corner, ref vertex);
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x000D8F10 File Offset: 0x000D7110
		public void SetupCubeVertexFace4(int x, int y, int z, float height, int corner, int textureSlot, int textureSlotCount, Color color, ref TerrainVertex vertex)
		{
			float y2 = (float)y + height - 1f;
			int light = this.CalculateVertexLightFace4(x, y, z);
			BlockGeometryGenerator.SetupCornerVertex((float)x, y2, (float)z, color, light, 4, textureSlot, textureSlotCount, corner, ref vertex);
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x000D8F4C File Offset: 0x000D714C
		public void SetupCubeVertexFace5(int x, int y, int z, float height, int corner, int textureSlot, int textureSlotCount, Color color, ref TerrainVertex vertex)
		{
			float y2 = (float)y + height - 1f;
			int light = this.CalculateVertexLightFace5(x, y, z);
			BlockGeometryGenerator.SetupCornerVertex((float)x, y2, (float)z, color, light, 5, textureSlot, textureSlotCount, corner, ref vertex);
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x000D8F88 File Offset: 0x000D7188
		public static Vector3 GetRandomWireOffset(Vector3 position, Vector3 normal)
		{
			int hashCode = Vector3.Round(2f * position).GetHashCode();
			return new Vector3
			{
				X = ((normal.X == 0f) ? ((float)(MathUtils.Hash((uint)hashCode) % 255U) / 255f - 0.5f) : 0f),
				Y = ((normal.Y == 0f) ? ((float)(MathUtils.Hash((uint)(hashCode + 1)) % 255U) / 255f - 0.5f) : 0f),
				Z = ((normal.Z == 0f) ? ((float)(MathUtils.Hash((uint)(hashCode + 2)) % 255U) / 255f - 0.5f) : 0f)
			};
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x000D9064 File Offset: 0x000D7264
		public void CalculateCornerLights(int x, int y, int z)
		{
			if (!(this.m_cornerLightsPosition == new Point3(x, y, z)))
			{
				this.m_cornerLightsPosition = new Point3(x, y, z);
				this.m_cornerLightsByFace[0].L000 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace0(x, y, z)];
				this.m_cornerLightsByFace[0].L001 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace0(x, y, z + 1)];
				this.m_cornerLightsByFace[0].L010 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace0(x, y + 1, z)];
				this.m_cornerLightsByFace[0].L011 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace0(x, y + 1, z + 1)];
				this.m_cornerLightsByFace[0].L100 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace0(x + 1, y, z)];
				this.m_cornerLightsByFace[0].L101 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace0(x + 1, y, z + 1)];
				this.m_cornerLightsByFace[0].L110 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace0(x + 1, y + 1, z)];
				this.m_cornerLightsByFace[0].L111 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace0(x + 1, y + 1, z + 1)];
				this.m_cornerLightsByFace[1].L000 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace1(x, y, z)];
				this.m_cornerLightsByFace[1].L001 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace1(x, y, z + 1)];
				this.m_cornerLightsByFace[1].L010 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace1(x, y + 1, z)];
				this.m_cornerLightsByFace[1].L011 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace1(x, y + 1, z + 1)];
				this.m_cornerLightsByFace[1].L100 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace1(x + 1, y, z)];
				this.m_cornerLightsByFace[1].L101 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace1(x + 1, y, z + 1)];
				this.m_cornerLightsByFace[1].L110 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace1(x + 1, y + 1, z)];
				this.m_cornerLightsByFace[1].L111 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace1(x + 1, y + 1, z + 1)];
				this.m_cornerLightsByFace[2].L000 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace2(x, y, z)];
				this.m_cornerLightsByFace[2].L001 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace2(x, y, z + 1)];
				this.m_cornerLightsByFace[2].L010 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace2(x, y + 1, z)];
				this.m_cornerLightsByFace[2].L011 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace2(x, y + 1, z + 1)];
				this.m_cornerLightsByFace[2].L100 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace2(x + 1, y, z)];
				this.m_cornerLightsByFace[2].L101 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace2(x + 1, y, z + 1)];
				this.m_cornerLightsByFace[2].L110 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace2(x + 1, y + 1, z)];
				this.m_cornerLightsByFace[2].L111 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace2(x + 1, y + 1, z + 1)];
				this.m_cornerLightsByFace[3].L000 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace3(x, y, z)];
				this.m_cornerLightsByFace[3].L001 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace3(x, y, z + 1)];
				this.m_cornerLightsByFace[3].L010 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace3(x, y + 1, z)];
				this.m_cornerLightsByFace[3].L011 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace3(x, y + 1, z + 1)];
				this.m_cornerLightsByFace[3].L100 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace3(x + 1, y, z)];
				this.m_cornerLightsByFace[3].L101 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace3(x + 1, y, z + 1)];
				this.m_cornerLightsByFace[3].L110 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace3(x + 1, y + 1, z)];
				this.m_cornerLightsByFace[3].L111 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace3(x + 1, y + 1, z + 1)];
				this.m_cornerLightsByFace[4].L000 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace4(x, y, z)];
				this.m_cornerLightsByFace[4].L001 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace4(x, y, z + 1)];
				this.m_cornerLightsByFace[4].L010 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace4(x, y + 1, z)];
				this.m_cornerLightsByFace[4].L011 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace4(x, y + 1, z + 1)];
				this.m_cornerLightsByFace[4].L100 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace4(x + 1, y, z)];
				this.m_cornerLightsByFace[4].L101 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace4(x + 1, y, z + 1)];
				this.m_cornerLightsByFace[4].L110 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace4(x + 1, y + 1, z)];
				this.m_cornerLightsByFace[4].L111 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace4(x + 1, y + 1, z + 1)];
				this.m_cornerLightsByFace[5].L000 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace5(x, y, z)];
				this.m_cornerLightsByFace[5].L001 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace5(x, y, z + 1)];
				this.m_cornerLightsByFace[5].L010 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace5(x, y + 1, z)];
				this.m_cornerLightsByFace[5].L011 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace5(x, y + 1, z + 1)];
				this.m_cornerLightsByFace[5].L100 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace5(x + 1, y, z)];
				this.m_cornerLightsByFace[5].L101 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace5(x + 1, y, z + 1)];
				this.m_cornerLightsByFace[5].L110 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace5(x + 1, y + 1, z)];
				this.m_cornerLightsByFace[5].L111 = LightingManager.LightIntensityByLightValue[this.CalculateVertexLightFace5(x + 1, y + 1, z + 1)];
			}
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x000D9728 File Offset: 0x000D7928
		public float InterpolateCornerLights(int face, Vector3 position)
		{
			float x = position.X;
			float y = position.Y;
			float z = position.Z;
			float num = 1f - x;
			float num2 = 1f - y;
			float num3 = 1f - z;
			return this.m_cornerLightsByFace[face].L000 * num * num2 * num3 + this.m_cornerLightsByFace[face].L001 * num * num2 * z + this.m_cornerLightsByFace[face].L010 * num * y * num3 + this.m_cornerLightsByFace[face].L011 * num * y * z + this.m_cornerLightsByFace[face].L100 * x * num2 * num3 + this.m_cornerLightsByFace[face].L101 * x * num2 * z + this.m_cornerLightsByFace[face].L110 * x * y * num3 + this.m_cornerLightsByFace[face].L111 * x * y * z;
		}

		// Token: 0x04000F4A RID: 3914
		public static Vector2[] m_textureCoordinates = new Vector2[]
		{
			new Vector2(0.001f, 0.999f),
			new Vector2(0.999f, 0.999f),
			new Vector2(0.999f, 0.001f),
			new Vector2(0.001f, 0.001f),
			new Vector2(0.001f, 0.999f),
			new Vector2(0.999f, 0.999f),
			new Vector2(0.999f, 0.001f),
			new Vector2(0.001f, 0.001f)
		};

		// Token: 0x04000F4B RID: 3915
		public readonly Terrain Terrain;

		// Token: 0x04000F4C RID: 3916
		public readonly SubsystemTerrain SubsystemTerrain;

		// Token: 0x04000F4D RID: 3917
		public readonly SubsystemElectricity SubsystemElectricity;

		// Token: 0x04000F4E RID: 3918
		public readonly SubsystemFurnitureBlockBehavior SubsystemFurnitureBlockBehavior;

		// Token: 0x04000F4F RID: 3919
		public readonly SubsystemMetersBlockBehavior SubsystemMetersBlockBehavior;

		// Token: 0x04000F50 RID: 3920
		public readonly SubsystemPalette SubsystemPalette;

		// Token: 0x04000F51 RID: 3921
		public DynamicArray<ElectricConnectionPath> m_tmpConnectionPaths = new DynamicArray<ElectricConnectionPath>();

		// Token: 0x04000F52 RID: 3922
		public Point3 m_cornerLightsPosition;

		// Token: 0x04000F53 RID: 3923
		public BlockGeometryGenerator.CornerLights[] m_cornerLightsByFace = new BlockGeometryGenerator.CornerLights[6];

		// Token: 0x04000F54 RID: 3924
		public bool[] m_visibleSides = new bool[6];

		// Token: 0x02000646 RID: 1606
		public struct CornerLights
		{
			// Token: 0x0400211C RID: 8476
			public float L000;

			// Token: 0x0400211D RID: 8477
			public float L001;

			// Token: 0x0400211E RID: 8478
			public float L010;

			// Token: 0x0400211F RID: 8479
			public float L011;

			// Token: 0x04002120 RID: 8480
			public float L100;

			// Token: 0x04002121 RID: 8481
			public float L101;

			// Token: 0x04002122 RID: 8482
			public float L110;

			// Token: 0x04002123 RID: 8483
			public float L111;
		}
	}
}
