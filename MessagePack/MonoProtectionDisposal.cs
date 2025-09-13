using System;
using System.Threading;

namespace MessagePack
{
	// Token: 0x02000025 RID: 37
	internal struct MonoProtectionDisposal : IDisposable
	{
		// Token: 0x0600017E RID: 382 RVA: 0x000095D8 File Offset: 0x000077D8
		internal MonoProtectionDisposal(object lockObject)
		{
			this.lockObject = lockObject;
			Monitor.Enter(lockObject);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000095E7 File Offset: 0x000077E7
		public void Dispose()
		{
			if (this.lockObject != null)
			{
				Monitor.Exit(this.lockObject);
			}
		}

		// Token: 0x040000B7 RID: 183
		private readonly object lockObject;
	}
}
