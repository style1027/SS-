using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x020000A1 RID: 161
	public class LargeDryBushBlock : CrossBlock
	{
		// Token: 0x06000373 RID: 883 RVA: 0x000168B0 File Offset: 0x00014AB0
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			dropValues.Add(new BlockDropValue
			{
				Value = 23,
				Count = 1
			});
			showDebris = true;
		}

		// Token: 0x040001AD RID: 429
		public const int Index = 99;
	}
}
