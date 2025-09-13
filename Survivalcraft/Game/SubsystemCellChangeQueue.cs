using System;
using System.Collections.Generic;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000174 RID: 372
	public class SubsystemCellChangeQueue : Subsystem, IUpdateable
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x0003120C File Offset: 0x0002F40C
		UpdateOrder IUpdateable.UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0003120F File Offset: 0x0002F40F
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00031238 File Offset: 0x0002F438
		public void QueueCellChange(int x, int y, int z, int value, bool applyImmediately = false)
		{
			if (applyImmediately)
			{
				this.m_subsystemTerrain.ChangeCell(x, y, z, value, true, null);
			}
			else
			{
				this.m_toChange[new Point3(x, y, z)] = new SubsystemCellChangeQueue.CellChange
				{
					Value = value,
					RequiredValue = this.m_subsystemTerrain.Terrain.GetCellValue(x, y, z)
				};
			}
			if (this.m_toChange.Count >= 10000)
			{
				this.ApplyCellChanges();
			}
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x000312B4 File Offset: 0x0002F4B4
		void IUpdateable.Update(float dt)
		{
			if (this.m_subsystemTime.PeriodicGameTimeEvent(20.0, 0.0))
			{
				this.ApplyCellChanges();
			}
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x000312DC File Offset: 0x0002F4DC
		private void ApplyCellChanges()
		{
			foreach (KeyValuePair<Point3, SubsystemCellChangeQueue.CellChange> item in this.m_toChange)
			{
				Point3 key = item.Key;
				if (Terrain.ReplaceLight(this.m_subsystemTerrain.Terrain.GetCellValue(key.X, key.Y, key.Z), 0) == Terrain.ReplaceLight(item.Value.RequiredValue, 0))
				{
					this.m_subsystemTerrain.ChangeCell(key.X, key.Y, key.Z, item.Value.Value, true, null);
				}
			}
			this.m_toChange.Clear();
		}

		// Token: 0x040003D6 RID: 982
		private SubsystemTime m_subsystemTime;

		// Token: 0x040003D7 RID: 983
		private SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040003D8 RID: 984
		private Dictionary<Point3, SubsystemCellChangeQueue.CellChange> m_toChange = new Dictionary<Point3, SubsystemCellChangeQueue.CellChange>();

		// Token: 0x02000550 RID: 1360
		private struct CellChange
		{
			// Token: 0x04001DD1 RID: 7633
			public int RequiredValue;

			// Token: 0x04001DD2 RID: 7634
			public int Value;
		}
	}
}
