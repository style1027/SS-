using System;

namespace Engine.Graphics
{
	// Token: 0x02000139 RID: 313
	public class LockOnFirstUse
	{
		// Token: 0x06000BC3 RID: 3011 RVA: 0x0003BF3C File Offset: 0x0003A13C
		protected void ThrowIfLocked()
		{
			bool isLocked = this.IsLocked;
			if (isLocked)
			{
				throw new InvalidOperationException("Object was attached to a device and can no longer be modified.");
			}
		}

		// Token: 0x0400054B RID: 1355
		internal bool IsLocked;
	}
}
