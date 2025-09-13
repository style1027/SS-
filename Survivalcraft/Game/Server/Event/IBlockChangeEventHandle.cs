using System;

namespace Game.Server.Event
{
	// Token: 0x02000427 RID: 1063
	public interface IBlockChangeEventHandle
	{
		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x060024A4 RID: 9380
		byte FirstLevel { get; }

		// Token: 0x060024A5 RID: 9381
		bool ChangeCell(int x, int y, int z, int oldValue, int newValue, ComponentMiner componentMiner);

		// Token: 0x060024A6 RID: 9382
		void OnTerrainContentsGenerated(TerrainUpdater terrainUpdater, TerrainChunk chunk);
	}
}
