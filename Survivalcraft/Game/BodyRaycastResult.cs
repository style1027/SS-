using System;
using Engine;

namespace Game
{
	// Token: 0x02000281 RID: 641
	public struct BodyRaycastResult
	{
		// Token: 0x06001737 RID: 5943 RVA: 0x000DC2B6 File Offset: 0x000DA4B6
		public Vector3 HitPoint()
		{
			return this.Ray.Position + this.Ray.Direction * this.Distance;
		}

		// Token: 0x04000F63 RID: 3939
		public Ray3 Ray;

		// Token: 0x04000F64 RID: 3940
		public ComponentBody ComponentBody;

		// Token: 0x04000F65 RID: 3941
		public float Distance;
	}
}
