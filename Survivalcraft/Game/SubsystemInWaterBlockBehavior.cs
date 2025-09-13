using System;

namespace Game
{
	// Token: 0x020001DC RID: 476
	public class SubsystemInWaterBlockBehavior : SubsystemWaterBlockBehavior
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x0008BC9A File Offset: 0x00089E9A
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0008BCA4 File Offset: 0x00089EA4
		public override void OnItemHarvested(int x, int y, int z, int blockValue, ref BlockDropValue dropValue, ref int newBlockValue)
		{
			int level = FluidBlock.GetLevel(Terrain.ExtractData(blockValue));
			newBlockValue = Terrain.MakeBlockValue(18, 0, FluidBlock.SetLevel(0, level));
			dropValue.Value = Terrain.MakeBlockValue(Terrain.ExtractContents(blockValue));
			dropValue.Count = 1;
		}
	}
}
