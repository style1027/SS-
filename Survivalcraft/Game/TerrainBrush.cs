using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x0200035F RID: 863
	public class TerrainBrush
	{
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001CDB RID: 7387 RVA: 0x00101234 File Offset: 0x000FF434
		public TerrainBrush.Cell[] Cells
		{
			get
			{
				return this.m_cells;
			}
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x0010123C File Offset: 0x000FF43C
		public static int Key(int x, int y, int z)
		{
			return y + 128 + (x + 128 << 8) + (z + 128 << 16);
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x0010125C File Offset: 0x000FF45C
		public void Compile()
		{
			this.m_cells = new TerrainBrush.Cell[this.m_cellsDictionary.Values.Count];
			int num = 0;
			foreach (TerrainBrush.Cell value in this.m_cellsDictionary.Values)
			{
				this.m_cells[num++] = value;
			}
			Array.Sort<TerrainBrush.Cell>(this.m_cells);
			this.m_cellsDictionary = null;
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x001012F0 File Offset: 0x000FF4F0
		public int CountNonDiagonalNeighbors(int x, int y, int z, TerrainBrush.Counter counter)
		{
			return counter.Count(this, new Point3(x - 1, y, z)) + counter.Count(this, new Point3(x + 1, y, z)) + counter.Count(this, new Point3(x, y - 1, z)) + counter.Count(this, new Point3(x, y + 1, z)) + counter.Count(this, new Point3(x, y, z - 1)) + counter.Count(this, new Point3(x, y, z + 1));
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x00101370 File Offset: 0x000FF570
		public int CountBox(int x, int y, int z, int sizeX, int sizeY, int sizeZ, TerrainBrush.Counter counter)
		{
			int num = 0;
			for (int i = x; i < x + sizeX; i++)
			{
				for (int j = y; j < y + sizeY; j++)
				{
					for (int k = z; k < z + sizeZ; k++)
					{
						num += counter.Count(this, new Point3(i, j, k));
					}
				}
			}
			return num;
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x001013C0 File Offset: 0x000FF5C0
		public void Replace(int oldValue, int newValue)
		{
			Dictionary<int, TerrainBrush.Cell> dictionary = new Dictionary<int, TerrainBrush.Cell>();
			foreach (KeyValuePair<int, TerrainBrush.Cell> item in this.m_cellsDictionary)
			{
				TerrainBrush.Cell value = item.Value;
				if (value.Value == oldValue)
				{
					value.Value = newValue;
				}
				dictionary[item.Key] = value;
			}
			this.m_cellsDictionary = dictionary;
			this.m_cells = null;
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x00101448 File Offset: 0x000FF648
		public void CalculateBounds(out Point3 min, out Point3 max)
		{
			min = Point3.Zero;
			max = Point3.Zero;
			bool flag = true;
			foreach (TerrainBrush.Cell value in this.m_cellsDictionary.Values)
			{
				if (flag)
				{
					flag = false;
					min.X = (max.X = (int)value.X);
					min.Y = (max.Y = (int)value.Y);
					min.Z = (max.Z = (int)value.Z);
				}
				else
				{
					min.X = MathUtils.Min(min.X, (int)value.X);
					min.Y = MathUtils.Min(min.Y, (int)value.Y);
					min.Z = MathUtils.Min(min.Z, (int)value.Z);
					max.X = MathUtils.Max(max.X, (int)value.X);
					max.Y = MathUtils.Max(max.Y, (int)value.Y);
					max.Z = MathUtils.Max(max.Z, (int)value.Z);
				}
			}
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x0010158C File Offset: 0x000FF78C
		public int? GetValue(Point3 p)
		{
			return this.GetValue(p.X, p.Y, p.Z);
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x001015A8 File Offset: 0x000FF7A8
		public int? GetValue(int x, int y, int z)
		{
			int key = TerrainBrush.Key(x, y, z);
			TerrainBrush.Cell value;
			if (this.m_cellsDictionary.TryGetValue(key, out value))
			{
				return new int?(value.Value);
			}
			return null;
		}

		// Token: 0x06001CE4 RID: 7396 RVA: 0x001015E4 File Offset: 0x000FF7E4
		public void AddCell(int x, int y, int z, TerrainBrush.Brush brush)
		{
			int? num = brush.Paint(this, new Point3(x, y, z));
			if (num != null)
			{
				int key = TerrainBrush.Key(x, y, z);
				this.m_cellsDictionary[key] = new TerrainBrush.Cell
				{
					X = (sbyte)x,
					Y = (sbyte)y,
					Z = (sbyte)z,
					Value = num.Value
				};
				this.m_cells = null;
			}
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x0010165C File Offset: 0x000FF85C
		public void AddBox(int x, int y, int z, int sizeX, int sizeY, int sizeZ, TerrainBrush.Brush brush)
		{
			for (int i = x; i < x + sizeX; i++)
			{
				for (int j = y; j < y + sizeY; j++)
				{
					for (int k = z; k < z + sizeZ; k++)
					{
						this.AddCell(i, j, k, brush);
					}
				}
			}
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x001016A4 File Offset: 0x000FF8A4
		public void AddRay(int x1, int y1, int z1, int x2, int y2, int z2, int sizeX, int sizeY, int sizeZ, TerrainBrush.Brush brush)
		{
			Vector3 vector = new Vector3((float)x1, (float)y1, (float)z1) + new Vector3(0.5f);
			Vector3 vector2 = new Vector3((float)x2, (float)y2, (float)z2) + new Vector3(0.5f);
			Vector3 vector3 = 0.33f * Vector3.Normalize(vector2 - vector);
			int num = (int)MathUtils.Round(3f * Vector3.Distance(vector, vector2));
			Vector3 vector4 = vector;
			for (int i = 0; i < num; i++)
			{
				int x3 = Terrain.ToCell(vector4.X);
				int y3 = Terrain.ToCell(vector4.Y);
				int z3 = Terrain.ToCell(vector4.Z);
				this.AddBox(x3, y3, z3, sizeX, sizeY, sizeZ, brush);
				vector4 += vector3;
			}
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x00101770 File Offset: 0x000FF970
		public void PaintFastSelective(TerrainChunk chunk, int x, int y, int z, int onlyInValue)
		{
			x -= chunk.Origin.X;
			z -= chunk.Origin.Y;
			foreach (TerrainBrush.Cell cell in this.Cells)
			{
				int num = (int)cell.X + x;
				int num2 = (int)cell.Y + y;
				int num3 = (int)cell.Z + z;
				if (num >= 0 && num < 16 && num2 >= 0 && num2 < 256 && num3 >= 0 && num3 < 16)
				{
					int index = TerrainChunk.CalculateCellIndex(num, num2, num3);
					int cellValueFast = chunk.GetCellValueFast(index);
					if (onlyInValue == cellValueFast)
					{
						chunk.SetCellValueFast(index, cell.Value);
					}
				}
			}
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x00101824 File Offset: 0x000FFA24
		public void PaintFastSelective(Terrain terrain, int x, int y, int z, int minX, int maxX, int minY, int maxY, int minZ, int maxZ, int onlyInValue)
		{
			foreach (TerrainBrush.Cell cell in this.Cells)
			{
				int num = (int)cell.X + x;
				int num2 = (int)cell.Y + y;
				int num3 = (int)cell.Z + z;
				if (num >= minX && num < maxX && num2 >= minY && num2 < maxY && num3 >= minZ && num3 < maxZ)
				{
					int cellValueFast = terrain.GetCellValueFast(num, num2, num3);
					if (onlyInValue == cellValueFast)
					{
						terrain.SetCellValueFast(num, num2, num3, cell.Value);
					}
				}
			}
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x001018B4 File Offset: 0x000FFAB4
		public void PaintFastAvoidWater(TerrainChunk chunk, int x, int y, int z)
		{
			Terrain terrain = chunk.Terrain;
			x -= chunk.Origin.X;
			z -= chunk.Origin.Y;
			foreach (TerrainBrush.Cell cell in this.Cells)
			{
				int num = (int)cell.X + x;
				int num2 = (int)cell.Y + y;
				int num3 = (int)cell.Z + z;
				if (num >= 0 && num < 16 && num2 >= 0 && num2 < 255 && num3 >= 0 && num3 < 16)
				{
					int num4 = num + chunk.Origin.X;
					int y2 = num2;
					int num5 = num3 + chunk.Origin.Y;
					if (chunk.GetCellContentsFast(num, num2, num3) != 18 && terrain.GetCellContents(num4 - 1, y2, num5) != 18 && terrain.GetCellContents(num4 + 1, y2, num5) != 18 && terrain.GetCellContents(num4, y2, num5 - 1) != 18 && terrain.GetCellContents(num4, y2, num5 + 1) != 18 && chunk.GetCellContentsFast(num, num2 + 1, num3) != 18)
					{
						chunk.SetCellValueFast(num, num2, num3, cell.Value);
					}
				}
			}
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x00101A00 File Offset: 0x000FFC00
		public void PaintFastAvoidWater(Terrain terrain, int x, int y, int z, int minX, int maxX, int minY, int maxY, int minZ, int maxZ)
		{
			foreach (TerrainBrush.Cell cell in this.Cells)
			{
				int num = (int)cell.X + x;
				int num2 = (int)cell.Y + y;
				int num3 = (int)cell.Z + z;
				if (num >= minX && num < maxX && num2 >= minY && num2 < maxY && num3 >= minZ && num3 < maxZ && terrain.GetCellContentsFast(num, num2, num3) != 18 && terrain.GetCellContents(num - 1, num2, num3) != 18 && terrain.GetCellContents(num + 1, num2, num3) != 18 && terrain.GetCellContents(num, num2, num3 - 1) != 18 && terrain.GetCellContents(num, num2, num3 + 1) != 18 && terrain.GetCellContentsFast(num, num2 + 1, num3) != 18)
				{
					terrain.SetCellValueFast(num, num2, num3, cell.Value);
				}
			}
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x00101AF4 File Offset: 0x000FFCF4
		public void PaintFast(TerrainChunk chunk, int x, int y, int z)
		{
			x -= chunk.Origin.X;
			z -= chunk.Origin.Y;
			foreach (TerrainBrush.Cell cell in this.Cells)
			{
				int num = (int)cell.X + x;
				int num2 = (int)cell.Y + y;
				int num3 = (int)cell.Z + z;
				if (num >= 0 && num < 16 && num2 >= 0 && num2 < 256 && num3 >= 0 && num3 < 16)
				{
					chunk.SetCellValueFast(num, num2, num3, cell.Value);
				}
			}
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x00101B90 File Offset: 0x000FFD90
		public void PaintFast(Terrain terrain, int x, int y, int z, int minX, int maxX, int minY, int maxY, int minZ, int maxZ)
		{
			foreach (TerrainBrush.Cell cell in this.Cells)
			{
				int num = (int)cell.X + x;
				int num2 = (int)cell.Y + y;
				int num3 = (int)cell.Z + z;
				if (num >= minX && num < maxX && num2 >= minY && num2 < maxY && num3 >= minZ && num3 < maxZ)
				{
					terrain.SetCellValueFast(num, num2, num3, cell.Value);
				}
			}
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x00101C0C File Offset: 0x000FFE0C
		public void Paint(SubsystemTerrain terrain, int x, int y, int z)
		{
			foreach (TerrainBrush.Cell cell in this.Cells)
			{
				int x2 = (int)cell.X + x;
				int y2 = (int)cell.Y + y;
				int z2 = (int)cell.Z + z;
				terrain.ChangeCell(x2, y2, z2, cell.Value, true, null);
			}
		}

		// Token: 0x0400140A RID: 5130
		public Dictionary<int, TerrainBrush.Cell> m_cellsDictionary = new Dictionary<int, TerrainBrush.Cell>();

		// Token: 0x0400140B RID: 5131
		public TerrainBrush.Cell[] m_cells;

		// Token: 0x020006D7 RID: 1751
		public struct Cell : IComparable<TerrainBrush.Cell>
		{
			// Token: 0x06003072 RID: 12402 RVA: 0x00166D1C File Offset: 0x00164F1C
			public int CompareTo(TerrainBrush.Cell other)
			{
				return TerrainBrush.Key((int)this.X, (int)this.Y, (int)this.Z) - TerrainBrush.Key((int)other.X, (int)other.Y, (int)other.Z);
			}

			// Token: 0x040022D5 RID: 8917
			public sbyte X;

			// Token: 0x040022D6 RID: 8918
			public sbyte Y;

			// Token: 0x040022D7 RID: 8919
			public sbyte Z;

			// Token: 0x040022D8 RID: 8920
			public int Value;
		}

		// Token: 0x020006D8 RID: 1752
		public class Brush
		{
			// Token: 0x06003074 RID: 12404 RVA: 0x00166D55 File Offset: 0x00164F55
			public static implicit operator TerrainBrush.Brush(int value)
			{
				return new TerrainBrush.Brush
				{
					m_value = value
				};
			}

			// Token: 0x06003075 RID: 12405 RVA: 0x00166D63 File Offset: 0x00164F63
			public static implicit operator TerrainBrush.Brush(Func<int?, int?> handler)
			{
				return new TerrainBrush.Brush
				{
					m_handler1 = handler
				};
			}

			// Token: 0x06003076 RID: 12406 RVA: 0x00166D71 File Offset: 0x00164F71
			public static implicit operator TerrainBrush.Brush(Func<Point3, int?> handler)
			{
				return new TerrainBrush.Brush
				{
					m_handler2 = handler
				};
			}

			// Token: 0x06003077 RID: 12407 RVA: 0x00166D80 File Offset: 0x00164F80
			public int? Paint(TerrainBrush terrainBrush, Point3 p)
			{
				if (this.m_handler1 != null)
				{
					return this.m_handler1(terrainBrush.GetValue(p.X, p.Y, p.Z));
				}
				if (this.m_handler2 != null)
				{
					return this.m_handler2(p);
				}
				return new int?(this.m_value);
			}

			// Token: 0x040022D9 RID: 8921
			public int m_value;

			// Token: 0x040022DA RID: 8922
			public Func<int?, int?> m_handler1;

			// Token: 0x040022DB RID: 8923
			public Func<Point3, int?> m_handler2;
		}

		// Token: 0x020006D9 RID: 1753
		public class Counter
		{
			// Token: 0x06003079 RID: 12409 RVA: 0x00166DE1 File Offset: 0x00164FE1
			public static implicit operator TerrainBrush.Counter(int value)
			{
				return new TerrainBrush.Counter
				{
					m_value = value
				};
			}

			// Token: 0x0600307A RID: 12410 RVA: 0x00166DEF File Offset: 0x00164FEF
			public static implicit operator TerrainBrush.Counter(Func<int?, int> handler)
			{
				return new TerrainBrush.Counter
				{
					m_handler1 = handler
				};
			}

			// Token: 0x0600307B RID: 12411 RVA: 0x00166DFD File Offset: 0x00164FFD
			public static implicit operator TerrainBrush.Counter(Func<Point3, int> handler)
			{
				return new TerrainBrush.Counter
				{
					m_handler2 = handler
				};
			}

			// Token: 0x0600307C RID: 12412 RVA: 0x00166E0C File Offset: 0x0016500C
			public int Count(TerrainBrush terrainBrush, Point3 p)
			{
				if (this.m_handler1 != null)
				{
					return this.m_handler1(terrainBrush.GetValue(p));
				}
				if (this.m_handler2 != null)
				{
					return this.m_handler2(p);
				}
				int? value = terrainBrush.GetValue(p);
				int value2 = this.m_value;
				if (!(value.GetValueOrDefault() == value2 & value != null))
				{
					return 0;
				}
				return 1;
			}

			// Token: 0x040022DC RID: 8924
			public int m_value;

			// Token: 0x040022DD RID: 8925
			public Func<int?, int> m_handler1;

			// Token: 0x040022DE RID: 8926
			public Func<Point3, int> m_handler2;
		}
	}
}
