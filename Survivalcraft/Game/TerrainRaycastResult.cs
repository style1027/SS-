using System;
using Engine;

namespace Game
{
	// Token: 0x0200036A RID: 874
	public struct TerrainRaycastResult
	{
		// Token: 0x06001D70 RID: 7536 RVA: 0x0010DFBC File Offset: 0x0010C1BC
		public Vector3 HitPoint(float offsetFromSurface = 0f)
		{
			return this.Ray.Position + this.Ray.Direction * this.Distance + CellFace.FaceToVector3(this.CellFace.Face) * offsetFromSurface;
		}

		// Token: 0x040014C4 RID: 5316
		public Ray3 Ray;

		// Token: 0x040014C5 RID: 5317
		public int Value;

		// Token: 0x040014C6 RID: 5318
		public CellFace CellFace;

		// Token: 0x040014C7 RID: 5319
		public int CollisionBoxIndex;

		// Token: 0x040014C8 RID: 5320
		public float Distance;
	}
}
