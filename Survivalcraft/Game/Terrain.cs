using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Engine;

namespace Game
{
	// Token: 0x0200035E RID: 862
	public class Terrain : IDisposable
	{
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001C9F RID: 7327 RVA: 0x00100C57 File Offset: 0x000FEE57
		public TerrainChunk[] AllocatedChunks
		{
			get
			{
				if (this.m_allocatedChunksArray == null)
				{
					this.m_allocatedChunksArray = this.m_allocatedChunks.ToArray<TerrainChunk>();
				}
				return this.m_allocatedChunksArray;
			}
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x00100C78 File Offset: 0x000FEE78
		public Terrain()
		{
			this.m_allChunks = new Terrain.ChunksStorage();
			this.m_allocatedChunks = new HashSet<TerrainChunk>();
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x00100C98 File Offset: 0x000FEE98
		public void Dispose()
		{
			foreach (TerrainChunk allocatedChunk in this.m_allocatedChunks)
			{
				allocatedChunk.Dispose();
			}
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x00100CEC File Offset: 0x000FEEEC
		public TerrainChunk GetNextChunk(int chunkX, int chunkZ)
		{
			TerrainChunk terrainChunk = this.GetChunkAtCoords(chunkX, chunkZ);
			if (terrainChunk != null)
			{
				return terrainChunk;
			}
			TerrainChunk[] allocatedChunks = this.AllocatedChunks;
			for (int i = 0; i < allocatedChunks.Length; i++)
			{
				if (Terrain.ComparePoints(allocatedChunks[i].Coords, new Point2(chunkX, chunkZ)) >= 0 && (terrainChunk == null || Terrain.ComparePoints(allocatedChunks[i].Coords, terrainChunk.Coords) < 0))
				{
					terrainChunk = allocatedChunks[i];
				}
			}
			if (terrainChunk == null)
			{
				for (int j = 0; j < allocatedChunks.Length; j++)
				{
					if (terrainChunk == null || Terrain.ComparePoints(allocatedChunks[j].Coords, terrainChunk.Coords) < 0)
					{
						terrainChunk = allocatedChunks[j];
					}
				}
			}
			return terrainChunk;
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x00100D7F File Offset: 0x000FEF7F
		public TerrainChunk GetChunkAtCoords(int chunkX, int chunkZ)
		{
			return this.m_allChunks.Get(chunkX, chunkZ);
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x00100D8E File Offset: 0x000FEF8E
		public TerrainChunk GetChunkAtCell(int x, int z)
		{
			return this.GetChunkAtCoords(x >> 4, z >> 4);
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x00100D9C File Offset: 0x000FEF9C
		public TerrainChunk AllocateChunk(int chunkX, int chunkZ)
		{
			if (this.GetChunkAtCoords(chunkX, chunkZ) != null)
			{
				throw new InvalidOperationException("Chunk already allocated.");
			}
			TerrainChunk terrainChunk = new TerrainChunk(this, chunkX, chunkZ);
			this.m_allocatedChunks.Add(terrainChunk);
			this.m_allChunks.Add(chunkX, chunkZ, terrainChunk);
			this.m_allocatedChunksArray = null;
			return terrainChunk;
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x00100DEC File Offset: 0x000FEFEC
		public void FreeChunk(TerrainChunk chunk)
		{
			if (!this.m_allocatedChunks.Remove(chunk))
			{
				throw new InvalidOperationException("Chunk not allocated.");
			}
			this.m_allChunks.Remove(chunk.Coords.X, chunk.Coords.Y);
			this.m_allocatedChunksArray = null;
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x00100E3A File Offset: 0x000FF03A
		public static int ComparePoints(Point2 c1, Point2 c2)
		{
			if (c1.Y == c2.Y)
			{
				return c1.X - c2.X;
			}
			return c1.Y - c2.Y;
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x00100E65 File Offset: 0x000FF065
		public static Point2 ToChunk(Vector2 p)
		{
			return Terrain.ToChunk(Terrain.ToCell(p.X), Terrain.ToCell(p.Y));
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x00100E82 File Offset: 0x000FF082
		public static Point2 ToChunk(int x, int z)
		{
			return new Point2(x >> 4, z >> 4);
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x00100E8F File Offset: 0x000FF08F
		public static int ToCell(float x)
		{
			return (int)MathUtils.Floor(x);
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x00100E98 File Offset: 0x000FF098
		public static Point2 ToCell(float x, float y)
		{
			return new Point2((int)MathUtils.Floor(x), (int)MathUtils.Floor(y));
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x00100EAD File Offset: 0x000FF0AD
		public static Point2 ToCell(Vector2 p)
		{
			return new Point2((int)MathUtils.Floor(p.X), (int)MathUtils.Floor(p.Y));
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x00100ECC File Offset: 0x000FF0CC
		public static Point3 ToCell(float x, float y, float z)
		{
			return new Point3((int)MathUtils.Floor(x), (int)MathUtils.Floor(y), (int)MathUtils.Floor(z));
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x00100EE8 File Offset: 0x000FF0E8
		public static Point3 ToCell(Vector3 p)
		{
			return new Point3((int)MathUtils.Floor(p.X), (int)MathUtils.Floor(p.Y), (int)MathUtils.Floor(p.Z));
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x00100F13 File Offset: 0x000FF113
		public bool IsCellValid(int x, int y, int z)
		{
			return y >= 0 && y < 256;
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x00100F23 File Offset: 0x000FF123
		public int GetCellValue(int x, int y, int z)
		{
			if (!this.IsCellValid(x, y, z))
			{
				return 0;
			}
			return this.GetCellValueFast(x, y, z);
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x00100F3B File Offset: 0x000FF13B
		public int GetCellContents(int x, int y, int z)
		{
			if (!this.IsCellValid(x, y, z))
			{
				return 0;
			}
			return this.GetCellContentsFast(x, y, z);
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x00100F53 File Offset: 0x000FF153
		public int GetCellLight(int x, int y, int z)
		{
			if (!this.IsCellValid(x, y, z))
			{
				return 0;
			}
			return this.GetCellLightFast(x, y, z);
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x00100F6B File Offset: 0x000FF16B
		public int GetCellValueFast(int x, int y, int z)
		{
			TerrainChunk chunkAtCell = this.GetChunkAtCell(x, z);
			if (chunkAtCell == null)
			{
				return 0;
			}
			return chunkAtCell.GetCellValueFast(x & 15, y, z & 15);
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x00100F89 File Offset: 0x000FF189
		public int GetCellValueFastChunkExists(int x, int y, int z)
		{
			return this.GetChunkAtCell(x, z).GetCellValueFast(x & 15, y, z & 15);
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x00100FA1 File Offset: 0x000FF1A1
		public int GetCellContentsFast(int x, int y, int z)
		{
			return Terrain.ExtractContents(this.GetCellValueFast(x, y, z));
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x00100FB1 File Offset: 0x000FF1B1
		public int GetCellLightFast(int x, int y, int z)
		{
			return Terrain.ExtractLight(this.GetCellValueFast(x, y, z));
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x00100FC1 File Offset: 0x000FF1C1
		public void SetCellValueFast(int x, int y, int z, int value)
		{
			TerrainChunk chunkAtCell = this.GetChunkAtCell(x, z);
			if (chunkAtCell == null)
			{
				return;
			}
			chunkAtCell.SetCellValueFast(x & 15, y, z & 15, value);
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x00100FE0 File Offset: 0x000FF1E0
		public int CalculateTopmostCellHeight(int x, int z)
		{
			TerrainChunk chunkAtCell = this.GetChunkAtCell(x, z);
			if (chunkAtCell == null)
			{
				return 0;
			}
			return chunkAtCell.CalculateTopmostCellHeight(x & 15, z & 15);
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x00100FFD File Offset: 0x000FF1FD
		public int GetShaftValue(int x, int z)
		{
			TerrainChunk chunkAtCell = this.GetChunkAtCell(x, z);
			if (chunkAtCell == null)
			{
				return 0;
			}
			return chunkAtCell.GetShaftValueFast(x & 15, z & 15);
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x0010101A File Offset: 0x000FF21A
		public void SetShaftValue(int x, int z, int value)
		{
			TerrainChunk chunkAtCell = this.GetChunkAtCell(x, z);
			if (chunkAtCell == null)
			{
				return;
			}
			chunkAtCell.SetShaftValueFast(x & 15, z & 15, value);
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x00101037 File Offset: 0x000FF237
		public int GetTemperature(int x, int z)
		{
			return Terrain.ExtractTemperature(this.GetShaftValue(x, z));
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x00101046 File Offset: 0x000FF246
		public void SetTemperature(int x, int z, int temperature)
		{
			this.SetShaftValue(x, z, Terrain.ReplaceTemperature(this.GetShaftValue(x, z), temperature));
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x0010105E File Offset: 0x000FF25E
		public int GetHumidity(int x, int z)
		{
			return Terrain.ExtractHumidity(this.GetShaftValue(x, z));
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x0010106D File Offset: 0x000FF26D
		public void SetHumidity(int x, int z, int humidity)
		{
			this.SetShaftValue(x, z, Terrain.ReplaceHumidity(this.GetShaftValue(x, z), humidity));
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x00101085 File Offset: 0x000FF285
		public int GetTopHeight(int x, int z)
		{
			return Terrain.ExtractTopHeight(this.GetShaftValue(x, z));
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x00101094 File Offset: 0x000FF294
		public void SetTopHeight(int x, int z, int topHeight)
		{
			this.SetShaftValue(x, z, Terrain.ReplaceTopHeight(this.GetShaftValue(x, z), topHeight));
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x001010AC File Offset: 0x000FF2AC
		public int GetBottomHeight(int x, int z)
		{
			return Terrain.ExtractBottomHeight(this.GetShaftValue(x, z));
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x001010BB File Offset: 0x000FF2BB
		public void SetBottomHeight(int x, int z, int bottomHeight)
		{
			this.SetShaftValue(x, z, Terrain.ReplaceBottomHeight(this.GetShaftValue(x, z), bottomHeight));
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x001010D3 File Offset: 0x000FF2D3
		public int GetSunlightHeight(int x, int z)
		{
			return Terrain.ExtractSunlightHeight(this.GetShaftValue(x, z));
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x001010E2 File Offset: 0x000FF2E2
		public void SetSunlightHeight(int x, int z, int sunlightHeight)
		{
			this.SetShaftValue(x, z, Terrain.ReplaceSunlightHeight(this.GetShaftValue(x, z), sunlightHeight));
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x001010FA File Offset: 0x000FF2FA
		public static int MakeBlockValue(int contents)
		{
			return contents & 1023;
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x00101103 File Offset: 0x000FF303
		public static int MakeBlockValue(int contents, int light, int data)
		{
			return (contents & 1023) | (light << 10 & 15360) | (data << 14 & -16384);
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x00101122 File Offset: 0x000FF322
		public static int ExtractContents(int value)
		{
			return value & 1023;
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x0010112B File Offset: 0x000FF32B
		public static int ExtractLight(int value)
		{
			return (value & 15360) >> 10;
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x00101137 File Offset: 0x000FF337
		public static int ExtractData(int value)
		{
			return (value & -16384) >> 14;
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x00101143 File Offset: 0x000FF343
		public static int ExtractTopHeight(int value)
		{
			return value & 255;
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x0010114C File Offset: 0x000FF34C
		public static int ExtractBottomHeight(int value)
		{
			return (value & 16711680) >> 16;
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x00101158 File Offset: 0x000FF358
		public static int ExtractSunlightHeight(int value)
		{
			return (value & -16777216) >> 24;
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x00101164 File Offset: 0x000FF364
		public static int ExtractHumidity(int value)
		{
			return (value & 61440) >> 12;
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x00101170 File Offset: 0x000FF370
		public static int ExtractTemperature(int value)
		{
			return (value & 3840) >> 8;
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x0010117B File Offset: 0x000FF37B
		public static int ReplaceContents(int value, int contents)
		{
			return value ^ ((value ^ contents) & 1023);
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x00101188 File Offset: 0x000FF388
		public static int ReplaceLight(int value, int light)
		{
			return value ^ ((value ^ light << 10) & 15360);
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x00101198 File Offset: 0x000FF398
		public static int ReplaceData(int value, int data)
		{
			return value ^ ((value ^ data << 14) & -16384);
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x001011A8 File Offset: 0x000FF3A8
		public static int ReplaceTopHeight(int value, int topHeight)
		{
			return value ^ ((value ^ topHeight) & 255);
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x001011B5 File Offset: 0x000FF3B5
		public static int ReplaceBottomHeight(int value, int bottomHeight)
		{
			return value ^ ((value ^ bottomHeight << 16) & 16711680);
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x001011C5 File Offset: 0x000FF3C5
		public static int ReplaceSunlightHeight(int value, int sunlightHeight)
		{
			return value ^ ((value ^ sunlightHeight << 24) & -16777216);
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x001011D5 File Offset: 0x000FF3D5
		public static int ReplaceHumidity(int value, int humidity)
		{
			return value ^ ((value ^ humidity << 12) & 61440);
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x001011E5 File Offset: 0x000FF3E5
		public static int ReplaceTemperature(int value, int temperature)
		{
			return value ^ ((value ^ temperature << 8) & 3840);
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x001011F4 File Offset: 0x000FF3F4
		public int GetSeasonalTemperature(int x, int z)
		{
			return this.GetTemperature(x, z) + this.SeasonTemperature;
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x00101205 File Offset: 0x000FF405
		public int GetSeasonalTemperature(int shaftValue)
		{
			return Terrain.ExtractTemperature(shaftValue) + this.SeasonTemperature;
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x00101214 File Offset: 0x000FF414
		public int GetSeasonalHumidity(int x, int z)
		{
			return this.GetHumidity(x, z) + this.SeasonHumidity;
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x00101225 File Offset: 0x000FF425
		public int GetSeasonalHumidity(int shaftValue)
		{
			return Terrain.ExtractHumidity(shaftValue) + this.SeasonHumidity;
		}

		// Token: 0x040013F6 RID: 5110
		public const int ContentsMask = 1023;

		// Token: 0x040013F7 RID: 5111
		public const int LightMask = 15360;

		// Token: 0x040013F8 RID: 5112
		public const int LightShift = 10;

		// Token: 0x040013F9 RID: 5113
		public const int DataMask = -16384;

		// Token: 0x040013FA RID: 5114
		public const int DataShift = 14;

		// Token: 0x040013FB RID: 5115
		public const int TopHeightMask = 255;

		// Token: 0x040013FC RID: 5116
		public const int TopHeightShift = 0;

		// Token: 0x040013FD RID: 5117
		public const int TemperatureMask = 3840;

		// Token: 0x040013FE RID: 5118
		public const int TemperatureShift = 8;

		// Token: 0x040013FF RID: 5119
		public const int HumidityMask = 61440;

		// Token: 0x04001400 RID: 5120
		public const int HumidityShift = 12;

		// Token: 0x04001401 RID: 5121
		public const int BottomHeightMask = 16711680;

		// Token: 0x04001402 RID: 5122
		public const int BottomHeightShift = 16;

		// Token: 0x04001403 RID: 5123
		public const int SunlightHeightMask = -16777216;

		// Token: 0x04001404 RID: 5124
		public const int SunlightHeightShift = 24;

		// Token: 0x04001405 RID: 5125
		public Terrain.ChunksStorage m_allChunks;

		// Token: 0x04001406 RID: 5126
		public HashSet<TerrainChunk> m_allocatedChunks;

		// Token: 0x04001407 RID: 5127
		public TerrainChunk[] m_allocatedChunksArray;

		// Token: 0x04001408 RID: 5128
		public int SeasonTemperature;

		// Token: 0x04001409 RID: 5129
		public int SeasonHumidity;

		// Token: 0x020006D6 RID: 1750
		public class ChunksStorage
		{
			// Token: 0x0600306E RID: 12398 RVA: 0x00166C18 File Offset: 0x00164E18
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public TerrainChunk Get(int x, int y)
			{
				int num = x + (y << 8) & 65535;
				for (;;)
				{
					TerrainChunk terrainChunk = this.m_array[num];
					if (terrainChunk == null)
					{
						break;
					}
					if (terrainChunk.Coords.X == x && terrainChunk.Coords.Y == y)
					{
						return terrainChunk;
					}
					num = (num + 1 & 65535);
				}
				return null;
			}

			// Token: 0x0600306F RID: 12399 RVA: 0x00166C68 File Offset: 0x00164E68
			public void Add(int x, int y, TerrainChunk chunk)
			{
				int num = x + (y << 8) & 65535;
				while (this.m_array[num] != null)
				{
					num = (num + 1 & 65535);
				}
				this.m_array[num] = chunk;
			}

			// Token: 0x06003070 RID: 12400 RVA: 0x00166CA0 File Offset: 0x00164EA0
			public void Remove(int x, int y)
			{
				int num = x + (y << 8) & 65535;
				for (;;)
				{
					TerrainChunk terrainChunk = this.m_array[num];
					if (terrainChunk == null)
					{
						break;
					}
					if (terrainChunk.Coords.X == x && terrainChunk.Coords.Y == y)
					{
						goto IL_41;
					}
					num = (num + 1 & 65535);
				}
				return;
				IL_41:
				this.m_array[num].Dispose();
				this.m_array[num] = null;
			}

			// Token: 0x040022D1 RID: 8913
			public const int Shift = 8;

			// Token: 0x040022D2 RID: 8914
			public const int Capacity = 65536;

			// Token: 0x040022D3 RID: 8915
			public const int CapacityMinusOne = 65535;

			// Token: 0x040022D4 RID: 8916
			public TerrainChunk[] m_array = new TerrainChunk[65536];
		}
	}
}
