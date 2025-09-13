using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Engine;
using Engine.Serialization;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001F8 RID: 504
	public class SubsystemSaplingBlockBehavior : SubsystemBlockBehavior, IUpdateable
	{
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x0009879A File Offset: 0x0009699A
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					119
				};
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000F3C RID: 3900 RVA: 0x000987A7 File Offset: 0x000969A7
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x000987AC File Offset: 0x000969AC
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z);
			if (BlocksManager.Blocks[cellContents].IsTransparent)
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000987F0 File Offset: 0x000969F0
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			float num = (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative) ? this.m_random.Float(8f, 12f) : this.m_random.Float(480f, 600f);
			this.AddSapling(new SubsystemSaplingBlockBehavior.SaplingData
			{
				Point = new Point3(x, y, z),
				Type = (TreeType)Terrain.ExtractData(value),
				MatureTime = this.m_subsystemGameInfo.TotalElapsedGameTime + (double)num
			});
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00098877 File Offset: 0x00096A77
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			this.RemoveSapling(new Point3(x, y, z));
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0009888C File Offset: 0x00096A8C
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_enumerator = this.m_saplings.Values.GetEnumerator();
			foreach (object obj in valuesDictionary.GetValue<ValuesDictionary>("Saplings").Values)
			{
				string value = (string)obj;
				this.AddSapling(this.LoadSaplingData(value));
			}
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00098920 File Offset: 0x00096B20
		public override void Save(ValuesDictionary valuesDictionary)
		{
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Saplings", valuesDictionary2);
			int num = 0;
			foreach (SubsystemSaplingBlockBehavior.SaplingData value in this.m_saplings.Values)
			{
				valuesDictionary2.SetValue<string>(num++.ToString(CultureInfo.InvariantCulture), this.SaveSaplingData(value));
			}
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x000989A8 File Offset: 0x00096BA8
		public void Update(float dt)
		{
			for (int num = 0; num < 10; num++)
			{
				if (!this.m_enumerator.MoveNext())
				{
					this.m_enumerator = this.m_saplings.Values.GetEnumerator();
					return;
				}
				this.MatureSapling(this.m_enumerator.Current);
			}
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x000989F8 File Offset: 0x00096BF8
		public SubsystemSaplingBlockBehavior.SaplingData LoadSaplingData(string data)
		{
			string[] array = data.Split(new string[]
			{
				";"
			}, StringSplitOptions.None);
			if (array.Length != 3)
			{
				throw new InvalidOperationException("Invalid sapling data string.");
			}
			return new SubsystemSaplingBlockBehavior.SaplingData
			{
				Point = HumanReadableConverter.ConvertFromString<Point3>(array[0]),
				Type = HumanReadableConverter.ConvertFromString<TreeType>(array[1]),
				MatureTime = HumanReadableConverter.ConvertFromString<double>(array[2])
			};
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00098A5C File Offset: 0x00096C5C
		public string SaveSaplingData(SubsystemSaplingBlockBehavior.SaplingData saplingData)
		{
			this.m_stringBuilder.Length = 0;
			this.m_stringBuilder.Append(HumanReadableConverter.ConvertToString(saplingData.Point));
			this.m_stringBuilder.Append(';');
			this.m_stringBuilder.Append(HumanReadableConverter.ConvertToString(saplingData.Type));
			this.m_stringBuilder.Append(';');
			this.m_stringBuilder.Append(HumanReadableConverter.ConvertToString(saplingData.MatureTime));
			return this.m_stringBuilder.ToString();
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00098AF0 File Offset: 0x00096CF0
		public void MatureSapling(SubsystemSaplingBlockBehavior.SaplingData saplingData)
		{
			if (this.m_subsystemGameInfo.TotalElapsedGameTime < saplingData.MatureTime)
			{
				return;
			}
			int x = saplingData.Point.X;
			int y = saplingData.Point.Y;
			int z = saplingData.Point.Z;
			Territoriy territoriy;
			if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(x, z, out territoriy) && !territoriy.AllowBlockBehavior)
			{
				return;
			}
			TerrainChunk chunkAtCell = base.SubsystemTerrain.Terrain.GetChunkAtCell(x - 6, z - 6);
			TerrainChunk chunkAtCell2 = base.SubsystemTerrain.Terrain.GetChunkAtCell(x - 6, z + 6);
			TerrainChunk chunkAtCell3 = base.SubsystemTerrain.Terrain.GetChunkAtCell(x + 6, z - 6);
			TerrainChunk chunkAtCell4 = base.SubsystemTerrain.Terrain.GetChunkAtCell(x + 6, z + 6);
			if (chunkAtCell != null && chunkAtCell.State == TerrainChunkState.Valid && chunkAtCell2 != null && chunkAtCell2.State == TerrainChunkState.Valid && chunkAtCell3 != null && chunkAtCell3.State == TerrainChunkState.Valid && chunkAtCell4 != null && chunkAtCell4.State == TerrainChunkState.Valid)
			{
				int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z);
				if (cellContents != 2 && cellContents != 8)
				{
					base.SubsystemTerrain.ChangeCell(x, y, z, Terrain.MakeBlockValue(28, 0, 0), true, null);
					return;
				}
				if (base.SubsystemTerrain.Terrain.GetCellLight(x, y + 1, z) >= 9)
				{
					bool flag = false;
					for (int i = x - 1; i <= x + 1; i++)
					{
						for (int j = z - 1; j <= z + 1; j++)
						{
							int cellContents2 = base.SubsystemTerrain.Terrain.GetCellContents(i, y - 1, j);
							if (BlocksManager.Blocks[cellContents2] is WaterBlock)
							{
								flag = true;
								break;
							}
						}
					}
					float num;
					if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative)
					{
						num = 1f;
					}
					else
					{
						int num2 = base.SubsystemTerrain.Terrain.GetTemperature(x, z) + SubsystemWeather.GetTemperatureAdjustmentAtHeight(y);
						int num3 = base.SubsystemTerrain.Terrain.GetHumidity(x, z);
						if (flag)
						{
							num2 = (num2 + 10) / 2;
							num3 = MathUtils.Max(num3, 12);
						}
						num = 2f * PlantsManager.CalculateTreeProbability(saplingData.Type, num2, num3, y);
					}
					if (!this.m_random.Bool(num))
					{
						base.SubsystemTerrain.ChangeCell(x, y, z, Terrain.MakeBlockValue(28, 0, 0), true, null);
						return;
					}
					base.SubsystemTerrain.ChangeCell(x, y, z, Terrain.MakeBlockValue(0, 0, 0), true, null);
					if (!this.GrowTree(x, y, z, saplingData.Type))
					{
						base.SubsystemTerrain.ChangeCell(x, y, z, Terrain.MakeBlockValue(28, 0, 0), true, null);
						return;
					}
				}
				else if (this.m_subsystemGameInfo.TotalElapsedGameTime > saplingData.MatureTime + 1200.0)
				{
					base.SubsystemTerrain.ChangeCell(x, y, z, Terrain.MakeBlockValue(28, 0, 0), true, null);
					return;
				}
			}
			else
			{
				saplingData.MatureTime = this.m_subsystemGameInfo.TotalElapsedGameTime;
			}
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00098DE0 File Offset: 0x00096FE0
		public bool GrowTree(int x, int y, int z, TreeType treeType)
		{
			ReadOnlyList<TerrainBrush> treeBrushes = PlantsManager.GetTreeBrushes(treeType);
			for (int i = 0; i < 20; i++)
			{
				TerrainBrush terrainBrush = treeBrushes[this.m_random.Int(0, treeBrushes.Count - 1)];
				bool flag = true;
				foreach (TerrainBrush.Cell cell in terrainBrush.Cells)
				{
					if (cell.Y >= 0 && (cell.X != 0 || cell.Y != 0 || cell.Z != 0))
					{
						int cellContents = base.SubsystemTerrain.Terrain.GetCellContents((int)cell.X + x, (int)cell.Y + y, (int)cell.Z + z);
						if (cellContents != 0 && !(BlocksManager.Blocks[cellContents] is LeavesBlock24))
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					terrainBrush.Paint(base.SubsystemTerrain, x, y, z);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00098ECE File Offset: 0x000970CE
		public void AddSapling(SubsystemSaplingBlockBehavior.SaplingData saplingData)
		{
			this.m_saplings[saplingData.Point] = saplingData;
			this.m_enumerator = this.m_saplings.Values.GetEnumerator();
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00098EF8 File Offset: 0x000970F8
		public void RemoveSapling(Point3 point)
		{
			this.m_saplings.Remove(point);
			this.m_enumerator = this.m_saplings.Values.GetEnumerator();
		}

		// Token: 0x04000902 RID: 2306
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000903 RID: 2307
		public Dictionary<Point3, SubsystemSaplingBlockBehavior.SaplingData> m_saplings = new Dictionary<Point3, SubsystemSaplingBlockBehavior.SaplingData>();

		// Token: 0x04000904 RID: 2308
		public Dictionary<Point3, SubsystemSaplingBlockBehavior.SaplingData>.ValueCollection.Enumerator m_enumerator;

		// Token: 0x04000905 RID: 2309
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000906 RID: 2310
		public StringBuilder m_stringBuilder = new StringBuilder();

		// Token: 0x020005F1 RID: 1521
		public class SaplingData
		{
			// Token: 0x04002008 RID: 8200
			public Point3 Point;

			// Token: 0x04002009 RID: 8201
			public TreeType Type;

			// Token: 0x0400200A RID: 8202
			public double MatureTime;
		}
	}
}
