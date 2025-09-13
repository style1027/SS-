using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000360 RID: 864
	public class TerrainChunk : IDisposable
	{
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x00101C7A File Offset: 0x000FFE7A
		// (set) Token: 0x06001CF0 RID: 7408 RVA: 0x00101C82 File Offset: 0x000FFE82
		public TerrainChunkState ThreadState { get; set; }

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00101C8C File Offset: 0x000FFE8C
		public TerrainChunk(Terrain terrain, int x, int z)
		{
			this.Terrain = terrain;
			this.Coords = new Point2(x, z);
			this.Origin = new Point2(x * 16, z * 16);
			this.BoundingBox = new BoundingBox(new Vector3((float)this.Origin.X, 0f, (float)this.Origin.Y), new Vector3((float)(this.Origin.X + 16), 256f, (float)(this.Origin.Y + 16)));
			this.Center = new Vector2((float)this.Origin.X + 8f, (float)this.Origin.Y + 8f);
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x00101DBC File Offset: 0x000FFFBC
		public void Dispose()
		{
			for (int i = 0; i < this.Buffers.Count; i++)
			{
				this.Buffers[i].Dispose();
			}
			KeyValuePair<Texture2D, TerrainGeometry[]>[] j = this.Draws.ToArray<KeyValuePair<Texture2D, TerrainGeometry[]>>();
			for (int k = 0; k < j.Length; k++)
			{
				TerrainGeometry[] ll = j[k].Value.ToArray<TerrainGeometry>();
				for (int l = 0; l < ll.Length; l++)
				{
					ll[l].Dispose();
				}
			}
			this.Draws = null;
			this.Cells = null;
			this.Shafts = null;
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x00101E4C File Offset: 0x0010004C
		public void InvalidateSliceContentsHashes()
		{
			for (int i = 0; i < this.GeneratedSliceContentsHashes.Length; i++)
			{
				this.GeneratedSliceContentsHashes[i] = 0;
			}
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x00101E78 File Offset: 0x00100078
		public void CopySliceContentsHashes()
		{
			for (int i = 0; i < this.GeneratedSliceContentsHashes.Length; i++)
			{
				this.GeneratedSliceContentsHashes[i] = this.SliceContentsHashes[i];
			}
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x00101EA8 File Offset: 0x001000A8
		public static bool IsCellValid(int x, int y, int z)
		{
			return x >= 0 && x < 16 && y >= 0 && y < 256 && z >= 0 && z < 16;
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x00101ECA File Offset: 0x001000CA
		public static bool IsShaftValid(int x, int z)
		{
			return x >= 0 && x < 16 && z >= 0 && z < 16;
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x00101EE0 File Offset: 0x001000E0
		public static int CalculateCellIndex(int x, int y, int z)
		{
			return y + x * 256 + z * 256 * 16;
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x00101EF8 File Offset: 0x001000F8
		public int CalculateTopmostCellHeight(int x, int z)
		{
			int num = TerrainChunk.CalculateCellIndex(x, 255, z);
			int num2 = 255;
			while (num2 >= 0)
			{
				if (Terrain.ExtractContents(this.GetCellValueFast(num)) != 0)
				{
					return num2;
				}
				num2--;
				num--;
			}
			return 0;
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x00101F37 File Offset: 0x00100137
		public int GetCellValueFast(int index)
		{
			return this.Cells[index];
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x00101F41 File Offset: 0x00100141
		public int GetCellValueFast(int x, int y, int z)
		{
			return this.Cells[y + x * 256 + z * 256 * 16];
		}

		// Token: 0x06001CFB RID: 7419 RVA: 0x00101F5E File Offset: 0x0010015E
		public void SetCellValueFast(int x, int y, int z, int value)
		{
			this.Cells[y + x * 256 + z * 256 * 16] = value;
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x00101F7D File Offset: 0x0010017D
		public void SetCellValueFast(int index, int value)
		{
			this.Cells[index] = value;
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x00101F88 File Offset: 0x00100188
		public int GetCellContentsFast(int x, int y, int z)
		{
			return Terrain.ExtractContents(this.GetCellValueFast(x, y, z));
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x00101F98 File Offset: 0x00100198
		public int GetCellLightFast(int x, int y, int z)
		{
			return Terrain.ExtractLight(this.GetCellValueFast(x, y, z));
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x00101FA8 File Offset: 0x001001A8
		public int GetShaftValueFast(int x, int z)
		{
			return this.Shafts[x + z * 16];
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x00101FB7 File Offset: 0x001001B7
		public void SetShaftValueFast(int x, int z, int value)
		{
			this.Shafts[x + z * 16] = value;
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x00101FC7 File Offset: 0x001001C7
		public int GetTemperatureFast(int x, int z)
		{
			return Terrain.ExtractTemperature(this.GetShaftValueFast(x, z));
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x00101FD6 File Offset: 0x001001D6
		public void SetTemperatureFast(int x, int z, int temperature)
		{
			this.SetShaftValueFast(x, z, Terrain.ReplaceTemperature(this.GetShaftValueFast(x, z), temperature));
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x00101FEE File Offset: 0x001001EE
		public int GetHumidityFast(int x, int z)
		{
			return Terrain.ExtractHumidity(this.GetShaftValueFast(x, z));
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x00101FFD File Offset: 0x001001FD
		public void SetHumidityFast(int x, int z, int humidity)
		{
			this.SetShaftValueFast(x, z, Terrain.ReplaceHumidity(this.GetShaftValueFast(x, z), humidity));
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x00102015 File Offset: 0x00100215
		public int GetTopHeightFast(int x, int z)
		{
			return Terrain.ExtractTopHeight(this.GetShaftValueFast(x, z));
		}

		// Token: 0x06001D06 RID: 7430 RVA: 0x00102024 File Offset: 0x00100224
		public void SetTopHeightFast(int x, int z, int topHeight)
		{
			this.SetShaftValueFast(x, z, Terrain.ReplaceTopHeight(this.GetShaftValueFast(x, z), topHeight));
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x0010203C File Offset: 0x0010023C
		public int GetBottomHeightFast(int x, int z)
		{
			return Terrain.ExtractBottomHeight(this.GetShaftValueFast(x, z));
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x0010204B File Offset: 0x0010024B
		public void SetBottomHeightFast(int x, int z, int bottomHeight)
		{
			this.SetShaftValueFast(x, z, Terrain.ReplaceBottomHeight(this.GetShaftValueFast(x, z), bottomHeight));
		}

		// Token: 0x06001D09 RID: 7433 RVA: 0x00102063 File Offset: 0x00100263
		public int GetSunlightHeightFast(int x, int z)
		{
			return Terrain.ExtractSunlightHeight(this.GetShaftValueFast(x, z));
		}

		// Token: 0x06001D0A RID: 7434 RVA: 0x00102072 File Offset: 0x00100272
		public void SetSunlightHeightFast(int x, int z, int sunlightHeight)
		{
			this.SetShaftValueFast(x, z, Terrain.ReplaceSunlightHeight(this.GetShaftValueFast(x, z), sunlightHeight));
		}

		// Token: 0x06001D0B RID: 7435 RVA: 0x0010208C File Offset: 0x0010028C
		public void AddBrushPaint(int x, int y, int z, TerrainBrush brush)
		{
			this.m_brushPaints.Add(new TerrainChunk.BrushPaint
			{
				Position = new Point3(x, y, z),
				Brush = brush
			});
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x001020C8 File Offset: 0x001002C8
		public void ApplyBrushPaints(TerrainChunk chunk)
		{
			foreach (TerrainChunk.BrushPaint brushPaint in this.m_brushPaints)
			{
				brushPaint.Brush.PaintFast(chunk, brushPaint.Position.X, brushPaint.Position.Y, brushPaint.Position.Z);
			}
		}

		// Token: 0x0400140C RID: 5132
		public const int SizeBits = 4;

		// Token: 0x0400140D RID: 5133
		public const int Size = 16;

		// Token: 0x0400140E RID: 5134
		public const int HeightBits = 8;

		// Token: 0x0400140F RID: 5135
		public const int Height = 256;

		// Token: 0x04001410 RID: 5136
		public const int SizeMinusOne = 15;

		// Token: 0x04001411 RID: 5137
		public const int HeightMinusOne = 255;

		// Token: 0x04001412 RID: 5138
		public const int SliceHeight = 16;

		// Token: 0x04001413 RID: 5139
		public const int SlicesCount = 16;

		// Token: 0x04001414 RID: 5140
		public Terrain Terrain;

		// Token: 0x04001415 RID: 5141
		public Point2 Coords;

		// Token: 0x04001416 RID: 5142
		public Point2 Origin;

		// Token: 0x04001417 RID: 5143
		public BoundingBox BoundingBox;

		// Token: 0x04001418 RID: 5144
		public Vector2 Center;

		// Token: 0x04001419 RID: 5145
		public TerrainChunkState State;

		// Token: 0x0400141B RID: 5147
		public bool WasDowngraded;

		// Token: 0x0400141C RID: 5148
		public TerrainChunkState? DowngradedState;

		// Token: 0x0400141D RID: 5149
		public bool WasUpgraded;

		// Token: 0x0400141E RID: 5150
		public TerrainChunkState? UpgradedState;

		// Token: 0x0400141F RID: 5151
		public float DrawDistanceSquared;

		// Token: 0x04001420 RID: 5152
		public int LightPropagationMask;

		// Token: 0x04001421 RID: 5153
		public int ModificationCounter;

		// Token: 0x04001422 RID: 5154
		public int[] SliceContentsHashes = new int[16];

		// Token: 0x04001423 RID: 5155
		public bool AreBehaviorsNotified;

		// Token: 0x04001424 RID: 5156
		public bool IsLoaded;

		// Token: 0x04001425 RID: 5157
		public bool IsRequested;

		// Token: 0x04001426 RID: 5158
		public volatile bool NewGeometryData;

		// Token: 0x04001427 RID: 5159
		public int[] Cells = new int[65536];

		// Token: 0x04001428 RID: 5160
		public int[] Shafts = new int[256];

		// Token: 0x04001429 RID: 5161
		public long StartTime;

		// Token: 0x0400142A RID: 5162
		public int[] GeneratedSliceContentsHashes = new int[16];

		// Token: 0x0400142B RID: 5163
		public Dictionary<int, float> HazeEnds = new Dictionary<int, float>();

		// Token: 0x0400142C RID: 5164
		public TerrainChunkGeometry Geometry = new TerrainChunkGeometry();

		// Token: 0x0400142D RID: 5165
		public Dictionary<Texture2D, TerrainGeometry[]> Draws = new Dictionary<Texture2D, TerrainGeometry[]>();

		// Token: 0x0400142E RID: 5166
		public DynamicArray<TerrainChunkGeometry.Buffer> Buffers = new DynamicArray<TerrainChunkGeometry.Buffer>();

		// Token: 0x0400142F RID: 5167
		public DynamicArray<TerrainChunk.BrushPaint> m_brushPaints = new DynamicArray<TerrainChunk.BrushPaint>();

		// Token: 0x020006DA RID: 1754
		public struct BrushPaint
		{
			// Token: 0x040022DF RID: 8927
			public Point3 Position;

			// Token: 0x040022E0 RID: 8928
			public TerrainBrush Brush;
		}
	}
}
