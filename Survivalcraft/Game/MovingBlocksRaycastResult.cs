using System;
using Engine;

namespace Game
{
	// Token: 0x020000BE RID: 190
	public struct MovingBlocksRaycastResult
	{
		// Token: 0x060003E5 RID: 997 RVA: 0x0001860A File Offset: 0x0001680A
		public Vector3 HitPoint()
		{
			return this.Ray.Position + this.Ray.Direction * this.Distance;
		}

		// Token: 0x040001E3 RID: 483
		public Ray3 Ray;

		// Token: 0x040001E4 RID: 484
		public IMovingBlockSet MovingBlockSet;

		// Token: 0x040001E5 RID: 485
		public float Distance;
	}
}
