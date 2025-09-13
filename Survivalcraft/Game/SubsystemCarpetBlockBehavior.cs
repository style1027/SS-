using System;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001BE RID: 446
	public class SubsystemCarpetBlockBehavior : SubsystemPollableBlockBehavior
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00077193 File Offset: 0x00075393
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0007719B File Offset: 0x0007539B
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemWeather = base.Project.FindSubsystem<SubsystemWeather>(true);
			base.Load(valuesDictionary);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x000771B8 File Offset: 0x000753B8
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z);
			if (BlocksManager.Blocks[cellContents].IsTransparent)
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x000771FC File Offset: 0x000753FC
		public override void OnPoll(int value, int x, int y, int z, int pollPass)
		{
			if (this.m_random.Float(0f, 1f) < 0.25f)
			{
				PrecipitationShaftInfo precipitationShaftInfo = this.m_subsystemWeather.GetPrecipitationShaftInfo(x, z);
				if (precipitationShaftInfo.Intensity > 0f && y >= precipitationShaftInfo.YLimit - 1)
				{
					base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, true, false, null);
				}
			}
		}

		// Token: 0x0400078E RID: 1934
		public SubsystemWeather m_subsystemWeather;

		// Token: 0x0400078F RID: 1935
		public Random m_random = new Random();
	}
}
