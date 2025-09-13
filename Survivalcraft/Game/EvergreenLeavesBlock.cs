using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x02000066 RID: 102
	public abstract class EvergreenLeavesBlock : LeavesBlock24
	{
		// Token: 0x06000246 RID: 582 RVA: 0x0000FDD0 File Offset: 0x0000DFD0
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			if (this.m_random.Bool(0.25f))
			{
				dropValues.Add(new BlockDropValue
				{
					Value = 23,
					Count = 1
				});
				showDebris = true;
				return;
			}
			base.GetDropValues(subsystemTerrain, oldValue, newValue, toolLevel, dropValues, out showDebris);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000FE24 File Offset: 0x0000E024
		public override IEnumerable<int> GetCreativeValues()
		{
			EvergreenLeavesBlock.<GetCreativeValues>d__1 <GetCreativeValues>d__ = new EvergreenLeavesBlock.<GetCreativeValues>d__1(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}
	}
}
