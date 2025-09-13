using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x020000D5 RID: 213
	public class PumpkinBlock : BasePumpkinBlock
	{
		// Token: 0x060004A0 RID: 1184 RVA: 0x0001B893 File Offset: 0x00019A93
		public PumpkinBlock() : base(false)
		{
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001B89C File Offset: 0x00019A9C
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			base.GetDropValues(subsystemTerrain, oldValue, newValue, toolLevel, dropValues, out showDebris);
			int data = Terrain.ExtractData(oldValue);
			if (BasePumpkinBlock.GetSize(data) == 7 && !BasePumpkinBlock.GetIsDead(data) && this.Random.Bool(0.5f))
			{
				dropValues.Add(new BlockDropValue
				{
					Value = 248,
					Count = 1
				});
			}
		}

		// Token: 0x0400021F RID: 543
		public const int Index = 131;
	}
}
