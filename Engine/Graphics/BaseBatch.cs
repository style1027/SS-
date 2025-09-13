using System;

namespace Engine.Graphics
{
	// Token: 0x0200011B RID: 283
	public abstract class BaseBatch
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000A7E RID: 2686 RVA: 0x00034E87 File Offset: 0x00033087
		// (set) Token: 0x06000A7F RID: 2687 RVA: 0x00034E8F File Offset: 0x0003308F
		public int Layer { get; set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x00034E98 File Offset: 0x00033098
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x00034EA0 File Offset: 0x000330A0
		public DepthStencilState DepthStencilState { get; set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x00034EA9 File Offset: 0x000330A9
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x00034EB1 File Offset: 0x000330B1
		public RasterizerState RasterizerState { get; set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00034EBA File Offset: 0x000330BA
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x00034EC2 File Offset: 0x000330C2
		public BlendState BlendState { get; set; }

		// Token: 0x06000A86 RID: 2694 RVA: 0x00034ECB File Offset: 0x000330CB
		public BaseBatch()
		{
		}

		// Token: 0x06000A87 RID: 2695
		public abstract bool IsEmpty();

		// Token: 0x06000A88 RID: 2696
		public abstract void Clear();

		// Token: 0x06000A89 RID: 2697
		public abstract void Flush(Matrix matrix, Vector4 color, bool clearAfterFlush = true);
	}
}
