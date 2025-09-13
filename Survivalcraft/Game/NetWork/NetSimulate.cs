using System;

namespace Game.NetWork
{
	// Token: 0x02000443 RID: 1091
	public abstract class NetSimulate<T>
	{
		// Token: 0x06002532 RID: 9522 RVA: 0x00141AEB File Offset: 0x0013FCEB
		public NetSimulate(T v)
		{
			this.Base = v;
			this.Next = v;
			this.ElapsedTime = 0f;
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x00141B0C File Offset: 0x0013FD0C
		public virtual void SetNext(T v)
		{
			this.Base = this.Next;
			this.Next = v;
			this.ElapsedTime = 0f;
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x00141B2C File Offset: 0x0013FD2C
		public virtual T Get(float dt)
		{
			this.ElapsedTime += dt * 8f;
			return this.LerpFunc(this.Base, this.Next, this.ElapsedTime);
		}

		// Token: 0x040018EC RID: 6380
		protected T Base;

		// Token: 0x040018ED RID: 6381
		protected T Next;

		// Token: 0x040018EE RID: 6382
		private float ElapsedTime;

		// Token: 0x040018EF RID: 6383
		protected Func<T, T, float, T> LerpFunc;
	}
}
