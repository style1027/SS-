using System;

namespace Game
{
	// Token: 0x0200008B RID: 139
	public interface IPaintableBlock
	{
		// Token: 0x06000343 RID: 835
		int? GetPaintColor(int value);

		// Token: 0x06000344 RID: 836
		int Paint(SubsystemTerrain subsystemTerrain, int value, int? color);
	}
}
