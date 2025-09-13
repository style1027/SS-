using System;
using Engine;
using Game.NetWork;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001F6 RID: 502
	public class SubsystemRotBlockBehavior : SubsystemPollableBlockBehavior
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000F31 RID: 3889 RVA: 0x00098355 File Offset: 0x00096555
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00098360 File Offset: 0x00096560
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemItemsScanner = base.Project.FindSubsystem<SubsystemItemsScanner>(true);
			this.m_lastRotTime = valuesDictionary.GetValue<double>("LastRotTime");
			this.m_rotStep = valuesDictionary.GetValue<int>("RotStep");
			this.m_subsystemItemsScanner.ItemsScanned += this.ItemsScanned;
			this.m_isRotEnabled = (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative && this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Adventure);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00098402 File Offset: 0x00096602
		public override void Save(ValuesDictionary valuesDictionary)
		{
			base.Save(valuesDictionary);
			valuesDictionary.SetValue<double>("LastRotTime", this.m_lastRotTime);
			valuesDictionary.SetValue<int>("RotStep", this.m_rotStep);
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00098430 File Offset: 0x00096630
		public override void OnPoll(int value, int x, int y, int z, int pollPass)
		{
			if (this.m_isRotEnabled && CommonLib.WorkType != WorkType.Client)
			{
				int num = Terrain.ExtractContents(value);
				Block block = BlocksManager.Blocks[num];
				int rotPeriod = block.GetRotPeriod(value);
				if (rotPeriod > 0 && pollPass % rotPeriod == 0)
				{
					int num2 = block.GetDamage(value) + 1;
					value = ((num2 > 1) ? block.GetDamageDestructionValue(value) : block.SetDamage(value, num2));
					base.SubsystemTerrain.ChangeCell(x, y, z, value, true, null);
				}
			}
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x000984A4 File Offset: 0x000966A4
		public void ItemsScanned(ReadOnlyList<ScannedItemData> items)
		{
			int num = (int)((this.m_subsystemGameInfo.TotalElapsedGameTime - this.m_lastRotTime) / 60.0);
			if (num > 0)
			{
				if (this.m_isRotEnabled && CommonLib.WorkType != WorkType.Client)
				{
					foreach (ScannedItemData item in items)
					{
						int num2 = Terrain.ExtractContents(item.Value);
						Block block = BlocksManager.Blocks[num2];
						int rotPeriod = block.GetRotPeriod(item.Value);
						if (rotPeriod > 0)
						{
							int num3 = block.GetDamage(item.Value);
							int i = 0;
							while (i < num && num3 <= 1)
							{
								if ((i + this.m_rotStep) % rotPeriod == 0)
								{
									num3++;
								}
								i++;
							}
							if (num3 <= 1)
							{
								this.m_subsystemItemsScanner.TryModifyItem(item, block.SetDamage(item.Value, num3));
							}
							else
							{
								this.m_subsystemItemsScanner.TryModifyItem(item, block.GetDamageDestructionValue(item.Value));
							}
						}
					}
				}
				this.m_rotStep += num;
				this.m_lastRotTime += (double)((float)num * 60f);
			}
		}

		// Token: 0x040008F9 RID: 2297
		public const int MaxRot = 1;

		// Token: 0x040008FA RID: 2298
		public SubsystemItemsScanner m_subsystemItemsScanner;

		// Token: 0x040008FB RID: 2299
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040008FC RID: 2300
		public double m_lastRotTime;

		// Token: 0x040008FD RID: 2301
		public int m_rotStep;

		// Token: 0x040008FE RID: 2302
		public const float m_rotPeriod = 60f;

		// Token: 0x040008FF RID: 2303
		public bool m_isRotEnabled;
	}
}
