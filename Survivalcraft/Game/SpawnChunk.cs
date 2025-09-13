using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x02000151 RID: 337
	public class SpawnChunk
	{
		// Token: 0x04000320 RID: 800
		public Point2 Point;

		// Token: 0x04000321 RID: 801
		public bool IsSpawned;

		// Token: 0x04000322 RID: 802
		public double? LastVisitedTime;

		// Token: 0x04000323 RID: 803
		public List<SpawnEntityData> SpawnsData = new List<SpawnEntityData>();
	}
}
