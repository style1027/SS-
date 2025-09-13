using System;
using System.Collections.Generic;

namespace Engine.Graphics
{
	// Token: 0x02000124 RID: 292
	public abstract class GraphicsResource : IDisposable
	{
		// Token: 0x06000B08 RID: 2824 RVA: 0x000383CB File Offset: 0x000365CB
		internal GraphicsResource()
		{
			GraphicsResource.m_resources.Add(this);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x000383E4 File Offset: 0x000365E4
		~GraphicsResource()
		{
			Dispatcher.Dispatch(delegate
			{
				this.Dispose();
			}, false);
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00038420 File Offset: 0x00036620
		public virtual void Dispose()
		{
			this.m_isDisposed = true;
			GraphicsResource.m_resources.Remove(this);
		}

		// Token: 0x06000B0B RID: 2827
		public abstract int GetGpuMemoryUsage();

		// Token: 0x06000B0C RID: 2828
		public abstract void HandleDeviceLost();

		// Token: 0x06000B0D RID: 2829
		public abstract void HandleDeviceReset();

		// Token: 0x06000B0E RID: 2830 RVA: 0x00038438 File Offset: 0x00036638
		internal void VerifyNotDisposed()
		{
			bool isDisposed = this.m_isDisposed;
			if (isDisposed)
			{
				throw new InvalidOperationException("GraphicsResource is disposed.");
			}
		}

		// Token: 0x040004B9 RID: 1209
		internal static HashSet<GraphicsResource> m_resources = new HashSet<GraphicsResource>();

		// Token: 0x040004BA RID: 1210
		internal bool m_isDisposed;
	}
}
