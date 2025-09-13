using System;

namespace Game
{
	// Token: 0x020002E7 RID: 743
	public interface IDrawable
	{
		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06001977 RID: 6519
		int[] DrawOrders { get; }

		// Token: 0x06001978 RID: 6520
		void Draw(Camera camera, int drawOrder);
	}
}
