using System;

namespace OpenTK
{
	// Token: 0x02000055 RID: 85
	public class FrameEventArgs : EventArgs
	{
		// Token: 0x06000627 RID: 1575 RVA: 0x000168FC File Offset: 0x00014AFC
		public FrameEventArgs()
		{
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00016904 File Offset: 0x00014B04
		public FrameEventArgs(double elapsed)
		{
			this.Time = elapsed;
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x00016914 File Offset: 0x00014B14
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0001691C File Offset: 0x00014B1C
		public double Time
		{
			get
			{
				return this.elapsed;
			}
			internal set
			{
				if (value <= 0.0)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.elapsed = value;
			}
		}

		// Token: 0x04000194 RID: 404
		private double elapsed;
	}
}
