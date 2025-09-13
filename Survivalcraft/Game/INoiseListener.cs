using System;
using Engine;

namespace Game
{
	// Token: 0x020002EB RID: 747
	public interface INoiseListener
	{
		// Token: 0x0600199C RID: 6556
		void HearNoise(ComponentBody sourceBody, Vector3 sourcePosition, float loudness);
	}
}
