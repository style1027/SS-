using System;
using System.Threading;

namespace Game
{
	// Token: 0x0200028B RID: 651
	public class CancellableProgress : Progress
	{
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06001784 RID: 6020 RVA: 0x000DDA04 File Offset: 0x000DBC04
		// (remove) Token: 0x06001785 RID: 6021 RVA: 0x000DDA3C File Offset: 0x000DBC3C
		public event Action Cancelled;

		// Token: 0x06001786 RID: 6022 RVA: 0x000DDA71 File Offset: 0x000DBC71
		public CancellableProgress()
		{
			this.CancellationToken = this.CancellationTokenSource.Token;
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x000DDA95 File Offset: 0x000DBC95
		public void Cancel()
		{
			this.CancellationTokenSource.Cancel();
			Action cancelled = this.Cancelled;
			if (cancelled == null)
			{
				return;
			}
			cancelled();
		}

		// Token: 0x04000F95 RID: 3989
		public readonly CancellationToken CancellationToken;

		// Token: 0x04000F96 RID: 3990
		public readonly CancellationTokenSource CancellationTokenSource = new CancellationTokenSource();
	}
}
