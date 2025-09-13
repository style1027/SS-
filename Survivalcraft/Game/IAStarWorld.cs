using System;
using Engine;

namespace Game
{
	// Token: 0x020002E6 RID: 742
	public interface IAStarWorld<T>
	{
		// Token: 0x06001973 RID: 6515
		float Cost(T p1, T p2);

		// Token: 0x06001974 RID: 6516
		void Neighbors(T p, DynamicArray<T> neighbors);

		// Token: 0x06001975 RID: 6517
		float Heuristic(T p1, T p2);

		// Token: 0x06001976 RID: 6518
		bool IsGoal(T p);
	}
}
