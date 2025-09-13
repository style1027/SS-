using System;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000176 RID: 374
	public class SubsystemFallenLeavesBlockBehavior : SubsystemPollableBlockBehavior
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x00031840 File Offset: 0x0002FA40
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00031848 File Offset: 0x0002FA48
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			if (!SubsystemFallenLeavesBlockBehavior.CanSupportFallenLeaves(base.SubsystemTerrain.Terrain.GetCellValue(x, y - 1, z)))
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00031884 File Offset: 0x0002FA84
		public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
		{
			this.UpdateFallenLeaves(x, y, z);
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00031890 File Offset: 0x0002FA90
		public override void OnPoll(int value, int x, int y, int z, int pollPass)
		{
			if (this.m_random.Bool(0.5f))
			{
				this.UpdateFallenLeaves(x, y, z);
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x000318AE File Offset: 0x0002FAAE
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemSeasons = base.Project.FindSubsystem<SubsystemSeasons>(true);
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x000318DC File Offset: 0x0002FADC
		public static bool CanSupportFallenLeaves(int value)
		{
			int num = Terrain.ExtractContents(value);
			return !BlocksManager.Blocks[num].IsTransparent;
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00031900 File Offset: 0x0002FB00
		public static bool StopsFallenLeaves(int value)
		{
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			return !(block is AirBlock) && !(block is LeavesBlock24);
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00031932 File Offset: 0x0002FB32
		public static bool CanBeReplacedByFallenLeaves(int value)
		{
			return Terrain.ExtractContents(value) == 0;
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00031940 File Offset: 0x0002FB40
		private void UpdateFallenLeaves(int x, int y, int z)
		{
			if (this.m_subsystemSeasons.Season == Season.Spring || this.m_subsystemSeasons.Season == Season.Summer)
			{
				this.m_subsystemTerrain.DestroyCell(0, x, y, z, Terrain.MakeBlockValue(0), true, true, null);
			}
		}

		// Token: 0x040003E3 RID: 995
		private SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040003E4 RID: 996
		private SubsystemSeasons m_subsystemSeasons;

		// Token: 0x040003E5 RID: 997
		private Random m_random = new Random();
	}
}
