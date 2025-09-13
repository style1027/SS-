using System;
using Engine;

namespace Game
{
	// Token: 0x0200031A RID: 794
	public class PathfindingResult
	{
		// Token: 0x0400120D RID: 4621
		public volatile bool IsCompleted;

		// Token: 0x0400120E RID: 4622
		public bool IsInProgress;

		// Token: 0x0400120F RID: 4623
		public float PathCost;

		// Token: 0x04001210 RID: 4624
		public int PositionsChecked;

		// Token: 0x04001211 RID: 4625
		public DynamicArray<Vector3> Path = new DynamicArray<Vector3>();
	}
}
