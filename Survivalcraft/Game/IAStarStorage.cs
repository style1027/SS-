using System;

namespace Game
{
	// Token: 0x020002E5 RID: 741
	public interface IAStarStorage<T>
	{
		// Token: 0x06001970 RID: 6512
		void Clear();

		// Token: 0x06001971 RID: 6513
		object Get(T p);

		// Token: 0x06001972 RID: 6514
		void Set(T p, object data);
	}
}
