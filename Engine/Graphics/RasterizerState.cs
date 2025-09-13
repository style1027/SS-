using System;

namespace Engine.Graphics
{
	// Token: 0x0200013D RID: 317
	public sealed class RasterizerState : LockOnFirstUse
	{
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x0003C210 File Offset: 0x0003A410
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x0003C228 File Offset: 0x0003A428
		public CullMode CullMode
		{
			get
			{
				return this.m_cullMode;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_cullMode = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x0003C23C File Offset: 0x0003A43C
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x0003C254 File Offset: 0x0003A454
		public bool ScissorTestEnable
		{
			get
			{
				return this.m_scissorTestEnable;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_scissorTestEnable = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x0003C268 File Offset: 0x0003A468
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x0003C280 File Offset: 0x0003A480
		public float DepthBias
		{
			get
			{
				return this.m_depthBias;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_depthBias = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x0003C294 File Offset: 0x0003A494
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x0003C2AC File Offset: 0x0003A4AC
		public float SlopeScaleDepthBias
		{
			get
			{
				return this.m_slopeScaleDepthBias;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_slopeScaleDepthBias = value;
			}
		}

		// Token: 0x04000551 RID: 1361
		private CullMode m_cullMode = CullMode.CullCounterClockwise;

		// Token: 0x04000552 RID: 1362
		private bool m_scissorTestEnable;

		// Token: 0x04000553 RID: 1363
		private float m_depthBias;

		// Token: 0x04000554 RID: 1364
		private float m_slopeScaleDepthBias;

		// Token: 0x04000555 RID: 1365
		public static readonly RasterizerState CullNone = new RasterizerState
		{
			CullMode = CullMode.None,
			IsLocked = true
		};

		// Token: 0x04000556 RID: 1366
		public static readonly RasterizerState CullNoneScissor = new RasterizerState
		{
			CullMode = CullMode.None,
			ScissorTestEnable = true,
			IsLocked = true
		};

		// Token: 0x04000557 RID: 1367
		public static readonly RasterizerState CullClockwise = new RasterizerState
		{
			CullMode = CullMode.CullClockwise,
			IsLocked = true
		};

		// Token: 0x04000558 RID: 1368
		public static readonly RasterizerState CullClockwiseScissor = new RasterizerState
		{
			CullMode = CullMode.CullClockwise,
			ScissorTestEnable = true,
			IsLocked = true
		};

		// Token: 0x04000559 RID: 1369
		public static readonly RasterizerState CullCounterClockwise = new RasterizerState
		{
			CullMode = CullMode.CullCounterClockwise,
			IsLocked = true
		};

		// Token: 0x0400055A RID: 1370
		public static readonly RasterizerState CullCounterClockwiseScissor = new RasterizerState
		{
			CullMode = CullMode.CullCounterClockwise,
			ScissorTestEnable = true,
			IsLocked = true
		};
	}
}
