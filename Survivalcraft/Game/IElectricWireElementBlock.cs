using System;

namespace Game
{
	// Token: 0x02000087 RID: 135
	public interface IElectricWireElementBlock : IElectricElementBlock
	{
		// Token: 0x06000332 RID: 818
		int GetConnectedWireFacesMask(int value, int face);
	}
}
