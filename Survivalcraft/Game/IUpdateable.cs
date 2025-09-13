using System;

namespace Game
{
	// Token: 0x020002F2 RID: 754
	public interface IUpdateable
	{
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060019BF RID: 6591
		UpdateOrder UpdateOrder { get; }

		// Token: 0x060019C0 RID: 6592
		void Update(float dt);
	}
}
