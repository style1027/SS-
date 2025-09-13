using System;

namespace Engine.Graphics
{
	// Token: 0x02000133 RID: 307
	public sealed class DepthStencilState : LockOnFirstUse
	{
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x0003A508 File Offset: 0x00038708
		// (set) Token: 0x06000B7E RID: 2942 RVA: 0x0003A520 File Offset: 0x00038720
		public bool DepthBufferTestEnable
		{
			get
			{
				return this.m_depthBufferTestEnable;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_depthBufferTestEnable = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x0003A534 File Offset: 0x00038734
		// (set) Token: 0x06000B80 RID: 2944 RVA: 0x0003A54C File Offset: 0x0003874C
		public bool DepthBufferWriteEnable
		{
			get
			{
				return this.m_depthBufferWriteEnable;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_depthBufferWriteEnable = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x0003A560 File Offset: 0x00038760
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x0003A578 File Offset: 0x00038778
		public CompareFunction DepthBufferFunction
		{
			get
			{
				return this.m_depthBufferFunction;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_depthBufferFunction = value;
			}
		}

		// Token: 0x04000520 RID: 1312
		private bool m_depthBufferTestEnable = true;

		// Token: 0x04000521 RID: 1313
		private bool m_depthBufferWriteEnable = true;

		// Token: 0x04000522 RID: 1314
		private CompareFunction m_depthBufferFunction = CompareFunction.LessEqual;

		// Token: 0x04000523 RID: 1315
		public static readonly DepthStencilState Default = new DepthStencilState
		{
			IsLocked = true
		};

		// Token: 0x04000524 RID: 1316
		public static readonly DepthStencilState DepthRead = new DepthStencilState
		{
			DepthBufferWriteEnable = false,
			IsLocked = true
		};

		// Token: 0x04000525 RID: 1317
		public static readonly DepthStencilState DepthWrite = new DepthStencilState
		{
			DepthBufferTestEnable = false,
			IsLocked = true
		};

		// Token: 0x04000526 RID: 1318
		public static readonly DepthStencilState None = new DepthStencilState
		{
			DepthBufferTestEnable = false,
			DepthBufferWriteEnable = false,
			IsLocked = true
		};
	}
}
