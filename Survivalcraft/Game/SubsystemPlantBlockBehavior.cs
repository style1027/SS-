using System;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001EF RID: 495
	public class SubsystemPlantBlockBehavior : SubsystemPollableBlockBehavior
	{
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000EDF RID: 3807 RVA: 0x00094975 File Offset: 0x00092B75
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					19,
					20,
					24,
					25,
					28,
					99,
					131,
					244,
					132,
					174,
					204
				};
			}
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x00094989 File Offset: 0x00092B89
		public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
		{
			this.Lifecycle(value, x, y, z, true);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00094998 File Offset: 0x00092B98
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int num = Terrain.ExtractContents(base.SubsystemTerrain.Terrain.GetCellValue(x, y, z));
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y - 1, z);
			int num2 = Terrain.ExtractContents(cellValue);
			if (num != 131)
			{
				if (num != 132)
				{
					if (num != 244)
					{
						if (num2 != 8 && num2 != 2 && num2 != 7 && num2 != 168)
						{
							base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
							return;
						}
						return;
					}
				}
				else
				{
					Block block = BlocksManager.Blocks[num2];
					if (block.IsFaceTransparent(base.SubsystemTerrain, 4, cellValue) && !(block is FenceBlock))
					{
						base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
						return;
					}
					return;
				}
			}
			if (num2 != 8 && num2 != 2 && num2 != 168)
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
				return;
			}
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00094A72 File Offset: 0x00092C72
		public override void OnPoll(int value, int x, int y, int z, int pollPass)
		{
			if (this.m_subsystemGameInfo.WorldSettings.EnvironmentBehaviorMode == EnvironmentBehaviorMode.Living)
			{
				this.Grow(value, x, y, z, pollPass);
				this.Lifecycle(value, x, y, z, false);
			}
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00094AA0 File Offset: 0x00092CA0
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemCellChangeQueue = base.Project.FindSubsystem<SubsystemCellChangeQueue>(true);
			this.m_subsystemSeasons = base.Project.FindSubsystem<SubsystemSeasons>(true);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00094AFC File Offset: 0x00092CFC
		public void Grow(int value, int x, int y, int z, int pollPass)
		{
			if (y <= 0 || y >= 255)
			{
				return;
			}
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			if (num == 19)
			{
				this.GrowTallGrass(value, x, y, z, pollPass);
				return;
			}
			if (block is FlowerBlock)
			{
				this.GrowFlower(value, x, y, z, pollPass);
				return;
			}
			if (num == 131)
			{
				this.GrowPumpkin(value, x, y, z, pollPass);
				return;
			}
			if (num == 174)
			{
				this.GrowRye(value, x, y, z, pollPass);
				return;
			}
			if (num != 204)
			{
				return;
			}
			this.GrowCotton(value, x, y, z, pollPass);
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00094B90 File Offset: 0x00092D90
		public void GrowTallGrass(int value, int x, int y, int z, int pollPass)
		{
			int data = Terrain.ExtractData(value);
			if (TallGrassBlock.GetIsSmall(data) && Terrain.ExtractLight(base.SubsystemTerrain.Terrain.GetCellValueFast(x, y + 1, z)) >= 9)
			{
				int data2 = TallGrassBlock.SetIsSmall(data, false);
				int value2 = Terrain.ReplaceData(value, data2);
				this.m_subsystemCellChangeQueue.QueueCellChange(x, y, z, value2, false);
			}
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x00094BEC File Offset: 0x00092DEC
		public void GrowFlower(int value, int x, int y, int z, int pollPass)
		{
			int data = Terrain.ExtractData(value);
			if (FlowerBlock.GetIsSmall(data) && Terrain.ExtractLight(base.SubsystemTerrain.Terrain.GetCellValueFast(x, y + 1, z)) >= 9)
			{
				int data2 = FlowerBlock.SetIsSmall(data, false);
				int value2 = Terrain.ReplaceData(value, data2);
				this.m_subsystemCellChangeQueue.QueueCellChange(x, y, z, value2, false);
			}
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00094C48 File Offset: 0x00092E48
		public void GrowRye(int value, int x, int y, int z, int pollPass)
		{
			if (Terrain.ExtractLight(base.SubsystemTerrain.Terrain.GetCellValueFast(x, y + 1, z)) < 9)
			{
				return;
			}
			int data = Terrain.ExtractData(value);
			int size = RyeBlock.GetSize(data);
			if (size == 7)
			{
				return;
			}
			if (RyeBlock.GetIsWild(data))
			{
				if (size < 7)
				{
					int data2 = RyeBlock.SetSize(RyeBlock.SetIsWild(data, true), size + 1);
					int value2 = Terrain.ReplaceData(value, data2);
					this.m_subsystemCellChangeQueue.QueueCellChange(x, y, z, value2, false);
				}
				return;
			}
			int cellValueFast = base.SubsystemTerrain.Terrain.GetCellValueFast(x, y - 1, z);
			if (Terrain.ExtractContents(cellValueFast) == 168)
			{
				int data3 = Terrain.ExtractData(cellValueFast);
				bool hydration = SoilBlock.GetHydration(data3);
				int nitrogen = SoilBlock.GetNitrogen(data3);
				int num = base.SubsystemTerrain.Terrain.GetSeasonalTemperature(x, z) + SubsystemWeather.GetTemperatureAdjustmentAtHeight(y);
				int num2 = 4;
				float num3 = 0.8f;
				if (nitrogen > 0)
				{
					num2--;
					num3 -= 0.4f;
				}
				if (hydration)
				{
					num2--;
					num3 -= 0.4f;
				}
				if (num <= 4)
				{
					num2 += 4;
				}
				if (pollPass % MathUtils.Max(num2, 1) == 0 || num3 >= 1f)
				{
					int data4 = RyeBlock.SetSize(data, MathUtils.Min(size + 1, 7));
					if (this.m_random.Float(0f, 1f) < num3 && size == 3)
					{
						data4 = RyeBlock.SetIsWild(data4, true);
					}
					int value3 = Terrain.ReplaceData(value, data4);
					this.m_subsystemCellChangeQueue.QueueCellChange(x, y, z, value3, false);
					if (size + 1 == 7)
					{
						int data5 = SoilBlock.SetNitrogen(data3, MathUtils.Max(nitrogen - 1, 0));
						int value4 = Terrain.ReplaceData(cellValueFast, data5);
						this.m_subsystemCellChangeQueue.QueueCellChange(x, y - 1, z, value4, false);
						return;
					}
				}
			}
			else
			{
				int value5 = Terrain.ReplaceData(value, RyeBlock.SetIsWild(data, true));
				this.m_subsystemCellChangeQueue.QueueCellChange(x, y, z, value5, false);
			}
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x00094E24 File Offset: 0x00093024
		public void GrowCotton(int value, int x, int y, int z, int pollPass)
		{
			if (Terrain.ExtractLight(base.SubsystemTerrain.Terrain.GetCellValueFast(x, y + 1, z)) < 9)
			{
				return;
			}
			int data = Terrain.ExtractData(value);
			int size = CottonBlock.GetSize(data);
			if (size >= 2)
			{
				return;
			}
			if (CottonBlock.GetIsWild(data))
			{
				if (size < 2)
				{
					int data2 = CottonBlock.SetSize(CottonBlock.SetIsWild(data, true), size + 1);
					int value2 = Terrain.ReplaceData(value, data2);
					this.m_subsystemCellChangeQueue.QueueCellChange(x, y, z, value2, false);
				}
				return;
			}
			int cellValueFast = base.SubsystemTerrain.Terrain.GetCellValueFast(x, y - 1, z);
			if (Terrain.ExtractContents(cellValueFast) == 168)
			{
				int data3 = Terrain.ExtractData(cellValueFast);
				bool hydration = SoilBlock.GetHydration(data3);
				int nitrogen = SoilBlock.GetNitrogen(data3);
				int num = base.SubsystemTerrain.Terrain.GetSeasonalTemperature(x, z) + SubsystemWeather.GetTemperatureAdjustmentAtHeight(y);
				int num2 = 8;
				float num3 = 0.8f;
				if (nitrogen > 0)
				{
					num2 -= 2;
					num3 -= 0.4f;
				}
				if (hydration)
				{
					num2 -= 2;
					num3 -= 0.4f;
				}
				if (num <= 4)
				{
					num2 += 8;
				}
				if (pollPass % MathUtils.Max(num2, 1) == 0 || num3 >= 1f)
				{
					int data4 = CottonBlock.SetSize(data, MathUtils.Min(size + 1, 2));
					if (this.m_random.Float(0f, 1f) < num3 && size == 1)
					{
						data4 = CottonBlock.SetIsWild(data4, true);
					}
					int value3 = Terrain.ReplaceData(value, data4);
					this.m_subsystemCellChangeQueue.QueueCellChange(x, y, z, value3, false);
					if (size + 1 == 2)
					{
						int data5 = SoilBlock.SetNitrogen(data3, MathUtils.Max(nitrogen - 1, 0));
						int value4 = Terrain.ReplaceData(cellValueFast, data5);
						this.m_subsystemCellChangeQueue.QueueCellChange(x, y - 1, z, value4, false);
						return;
					}
				}
			}
			else
			{
				int value5 = Terrain.ReplaceData(value, CottonBlock.SetIsWild(data, true));
				this.m_subsystemCellChangeQueue.QueueCellChange(x, y, z, value5, false);
			}
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00095000 File Offset: 0x00093200
		public void GrowPumpkin(int value, int x, int y, int z, int pollPass)
		{
			if (Terrain.ExtractLight(base.SubsystemTerrain.Terrain.GetCellValueFast(x, y + 1, z)) < 9)
			{
				return;
			}
			int data = Terrain.ExtractData(value);
			int size = BasePumpkinBlock.GetSize(data);
			if (BasePumpkinBlock.GetIsDead(data) || size >= 7)
			{
				return;
			}
			int cellValueFast = base.SubsystemTerrain.Terrain.GetCellValueFast(x, y - 1, z);
			int num = Terrain.ExtractContents(cellValueFast);
			int data2 = Terrain.ExtractData(cellValueFast);
			bool flag = num == 168 && SoilBlock.GetHydration(data2);
			int num2 = (num == 168) ? SoilBlock.GetNitrogen(data2) : 0;
			int num3 = base.SubsystemTerrain.Terrain.GetSeasonalTemperature(x, z) + SubsystemWeather.GetTemperatureAdjustmentAtHeight(y);
			int num4 = 4;
			float num5 = 0.15f;
			if (num == 168)
			{
				num4--;
				num5 -= 0.05f;
			}
			if (num2 > 0)
			{
				num4--;
				num5 -= 0.05f;
			}
			if (flag)
			{
				num4--;
				num5 -= 0.05f;
			}
			if (num3 <= 4)
			{
				num4 += 5;
			}
			if (pollPass % MathUtils.Max(num4, 1) == 0 || num5 >= 1f)
			{
				int data3 = BasePumpkinBlock.SetSize(data, MathUtils.Min(size + 1, 7));
				if (this.m_random.Float(0f, 1f) < num5)
				{
					data3 = BasePumpkinBlock.SetIsDead(data3, true);
				}
				int value2 = Terrain.ReplaceData(value, data3);
				this.m_subsystemCellChangeQueue.QueueCellChange(x, y, z, value2, false);
				if (num == 168 && size + 1 == 7)
				{
					int data4 = SoilBlock.SetNitrogen(data2, MathUtils.Max(num2 - 3, 0));
					int value3 = Terrain.ReplaceData(cellValueFast, data4);
					this.m_subsystemCellChangeQueue.QueueCellChange(x, y - 1, z, value3, false);
				}
			}
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x000951B0 File Offset: 0x000933B0
		public void Lifecycle(int value, int x, int y, int z, bool applyImmediately)
		{
		}

		// Token: 0x040008C6 RID: 2246
		public SubsystemTime m_subsystemTime;

		// Token: 0x040008C7 RID: 2247
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040008C8 RID: 2248
		public SubsystemSeasons m_subsystemSeasons;

		// Token: 0x040008C9 RID: 2249
		public Game.Random m_random = new Game.Random();

		// Token: 0x040008CA RID: 2250
		public SubsystemCellChangeQueue m_subsystemCellChangeQueue;
	}
}
