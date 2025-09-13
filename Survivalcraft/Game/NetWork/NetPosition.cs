using System;
using Engine;

namespace Game.NetWork
{
	// Token: 0x02000441 RID: 1089
	public class NetPosition
	{
		// Token: 0x0600252D RID: 9517 RVA: 0x00141A2F File Offset: 0x0013FC2F
		public NetPosition(Vector3 v)
		{
			this.Base = v;
			this.Next = v;
			this.ElapsedTime = 0f;
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x00141A50 File Offset: 0x0013FC50
		public void SetNext(Vector3 v)
		{
			this.Base = this.Next;
			this.Next = v;
			this.ElapsedTime = 0f;
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x00141A70 File Offset: 0x0013FC70
		public Vector3 Get(float dt)
		{
			this.ElapsedTime += dt * 8f;
			if (this.ElapsedTime >= 1f)
			{
				return this.Next;
			}
			return Vector3.Lerp(this.Base, this.Next, this.ElapsedTime);
		}

		// Token: 0x040018E9 RID: 6377
		protected Vector3 Base;

		// Token: 0x040018EA RID: 6378
		protected Vector3 Next;

		// Token: 0x040018EB RID: 6379
		private float ElapsedTime;
	}
}
