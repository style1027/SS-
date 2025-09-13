using System;

namespace Engine.Graphics
{
	// Token: 0x0200012E RID: 302
	public sealed class BlendState : LockOnFirstUse
	{
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0003A300 File Offset: 0x00038500
		// (set) Token: 0x06000B6E RID: 2926 RVA: 0x0003A318 File Offset: 0x00038518
		public BlendFunction AlphaBlendFunction
		{
			get
			{
				return this.m_alphaBlendFunction;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_alphaBlendFunction = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0003A32C File Offset: 0x0003852C
		// (set) Token: 0x06000B70 RID: 2928 RVA: 0x0003A344 File Offset: 0x00038544
		public Blend AlphaSourceBlend
		{
			get
			{
				return this.m_alphaSourceBlend;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_alphaSourceBlend = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0003A358 File Offset: 0x00038558
		// (set) Token: 0x06000B72 RID: 2930 RVA: 0x0003A370 File Offset: 0x00038570
		public Blend AlphaDestinationBlend
		{
			get
			{
				return this.m_alphaDestinationBlend;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_alphaDestinationBlend = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0003A384 File Offset: 0x00038584
		// (set) Token: 0x06000B74 RID: 2932 RVA: 0x0003A39C File Offset: 0x0003859C
		public BlendFunction ColorBlendFunction
		{
			get
			{
				return this.m_colorBlendFunction;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_colorBlendFunction = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0003A3B0 File Offset: 0x000385B0
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x0003A3C8 File Offset: 0x000385C8
		public Blend ColorSourceBlend
		{
			get
			{
				return this.m_colorSourceBlend;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_colorSourceBlend = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0003A3DC File Offset: 0x000385DC
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x0003A3F4 File Offset: 0x000385F4
		public Blend ColorDestinationBlend
		{
			get
			{
				return this.m_colorDestinationBlend;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_colorDestinationBlend = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0003A408 File Offset: 0x00038608
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x0003A420 File Offset: 0x00038620
		public Vector4 BlendFactor
		{
			get
			{
				return this.m_blendFactor;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_blendFactor = value;
			}
		}

		// Token: 0x040004FF RID: 1279
		private BlendFunction m_alphaBlendFunction;

		// Token: 0x04000500 RID: 1280
		private Blend m_alphaSourceBlend = Blend.One;

		// Token: 0x04000501 RID: 1281
		private Blend m_alphaDestinationBlend;

		// Token: 0x04000502 RID: 1282
		private BlendFunction m_colorBlendFunction;

		// Token: 0x04000503 RID: 1283
		private Blend m_colorSourceBlend = Blend.One;

		// Token: 0x04000504 RID: 1284
		private Blend m_colorDestinationBlend;

		// Token: 0x04000505 RID: 1285
		private Vector4 m_blendFactor = Vector4.Zero;

		// Token: 0x04000506 RID: 1286
		public static readonly BlendState Opaque = new BlendState
		{
			IsLocked = true
		};

		// Token: 0x04000507 RID: 1287
		public static readonly BlendState Additive = new BlendState
		{
			ColorSourceBlend = Blend.SourceAlpha,
			ColorDestinationBlend = Blend.One,
			AlphaSourceBlend = Blend.SourceAlpha,
			AlphaDestinationBlend = Blend.One,
			IsLocked = true
		};

		// Token: 0x04000508 RID: 1288
		public static readonly BlendState AlphaBlend = new BlendState
		{
			ColorSourceBlend = Blend.One,
			ColorDestinationBlend = Blend.InverseSourceAlpha,
			AlphaSourceBlend = Blend.One,
			AlphaDestinationBlend = Blend.InverseSourceAlpha,
			IsLocked = true
		};

		// Token: 0x04000509 RID: 1289
		public static readonly BlendState NonPremultiplied = new BlendState
		{
			ColorSourceBlend = Blend.SourceAlpha,
			ColorDestinationBlend = Blend.InverseSourceAlpha,
			AlphaSourceBlend = Blend.SourceAlpha,
			AlphaDestinationBlend = Blend.InverseSourceAlpha,
			IsLocked = true
		};
	}
}
