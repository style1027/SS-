using System;
using Engine;

namespace Game
{
	// Token: 0x020002F1 RID: 753
	public interface ITrailParticleSystem
	{
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060019BB RID: 6587
		// (set) Token: 0x060019BC RID: 6588
		Vector3 Position { get; set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060019BD RID: 6589
		// (set) Token: 0x060019BE RID: 6590
		bool IsStopped { get; set; }
	}
}
