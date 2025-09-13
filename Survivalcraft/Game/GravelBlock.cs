using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x0200007F RID: 127
	public class GravelBlock : CubeBlock
	{
		// Token: 0x06000308 RID: 776 RVA: 0x00014740 File Offset: 0x00012940
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			if (toolLevel < this.RequiredToolLevel)
			{
				return;
			}
			if (this.Random.Float(0f, 1f) < 0.33f)
			{
				base.GetDropValues(subsystemTerrain, oldValue, newValue, toolLevel, dropValues, out showDebris);
				return;
			}
			int num = this.Random.Int(1, 3);
			for (int i = 0; i < num; i++)
			{
				dropValues.Add(new BlockDropValue
				{
					Value = Terrain.MakeBlockValue(79),
					Count = 1
				});
			}
		}

		// Token: 0x04000175 RID: 373
		public const int Index = 6;
	}
}
