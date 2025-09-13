using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003FF RID: 1023
	public class ValueBarWidget : Widget
	{
		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060022FD RID: 8957 RVA: 0x00138928 File Offset: 0x00136B28
		// (set) Token: 0x060022FE RID: 8958 RVA: 0x00138930 File Offset: 0x00136B30
		public float Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = MathUtils.Saturate(value);
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060022FF RID: 8959 RVA: 0x0013893E File Offset: 0x00136B3E
		// (set) Token: 0x06002300 RID: 8960 RVA: 0x00138946 File Offset: 0x00136B46
		public int BarsCount
		{
			get
			{
				return this.m_barsCount;
			}
			set
			{
				this.m_barsCount = MathUtils.Clamp(value, 1, 1000);
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06002301 RID: 8961 RVA: 0x0013895A File Offset: 0x00136B5A
		// (set) Token: 0x06002302 RID: 8962 RVA: 0x00138962 File Offset: 0x00136B62
		public bool FlipDirection { get; set; }

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06002303 RID: 8963 RVA: 0x0013896B File Offset: 0x00136B6B
		// (set) Token: 0x06002304 RID: 8964 RVA: 0x00138973 File Offset: 0x00136B73
		public Vector2 BarSize { get; set; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06002305 RID: 8965 RVA: 0x0013897C File Offset: 0x00136B7C
		// (set) Token: 0x06002306 RID: 8966 RVA: 0x00138984 File Offset: 0x00136B84
		public float Spacing { get; set; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06002307 RID: 8967 RVA: 0x0013898D File Offset: 0x00136B8D
		// (set) Token: 0x06002308 RID: 8968 RVA: 0x00138995 File Offset: 0x00136B95
		public Color LitBarColor
		{
			get
			{
				return this.m_litBarColor;
			}
			set
			{
				this.m_litBarColor = value;
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06002309 RID: 8969 RVA: 0x0013899E File Offset: 0x00136B9E
		// (set) Token: 0x0600230A RID: 8970 RVA: 0x001389A6 File Offset: 0x00136BA6
		public Color LitBarColor2
		{
			get
			{
				return this.m_litBarColor2;
			}
			set
			{
				this.m_litBarColor2 = value;
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x0600230B RID: 8971 RVA: 0x001389AF File Offset: 0x00136BAF
		// (set) Token: 0x0600230C RID: 8972 RVA: 0x001389B7 File Offset: 0x00136BB7
		public Color UnlitBarColor
		{
			get
			{
				return this.m_unlitBarColor;
			}
			set
			{
				this.m_unlitBarColor = value;
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x0600230D RID: 8973 RVA: 0x001389C0 File Offset: 0x00136BC0
		// (set) Token: 0x0600230E RID: 8974 RVA: 0x001389C8 File Offset: 0x00136BC8
		public bool BarBlending { get; set; }

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x0600230F RID: 8975 RVA: 0x001389D1 File Offset: 0x00136BD1
		// (set) Token: 0x06002310 RID: 8976 RVA: 0x001389D9 File Offset: 0x00136BD9
		public bool HalfBars { get; set; }

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06002311 RID: 8977 RVA: 0x001389E2 File Offset: 0x00136BE2
		// (set) Token: 0x06002312 RID: 8978 RVA: 0x001389EA File Offset: 0x00136BEA
		public Subtexture BarSubtexture
		{
			get
			{
				return this.m_barSubtexture;
			}
			set
			{
				if (value != this.m_barSubtexture)
				{
					this.m_barSubtexture = value;
				}
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06002313 RID: 8979 RVA: 0x001389FC File Offset: 0x00136BFC
		// (set) Token: 0x06002314 RID: 8980 RVA: 0x00138A04 File Offset: 0x00136C04
		public bool TextureLinearFilter
		{
			get
			{
				return this.m_textureLinearFilter;
			}
			set
			{
				if (value != this.m_textureLinearFilter)
				{
					this.m_textureLinearFilter = value;
				}
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06002315 RID: 8981 RVA: 0x00138A16 File Offset: 0x00136C16
		// (set) Token: 0x06002316 RID: 8982 RVA: 0x00138A1E File Offset: 0x00136C1E
		public LayoutDirection LayoutDirection
		{
			get
			{
				return this.m_layoutDirection;
			}
			set
			{
				this.m_layoutDirection = value;
			}
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x00138A28 File Offset: 0x00136C28
		public ValueBarWidget()
		{
			this.IsHitTestVisible = false;
			this.BarSize = new Vector2(24f);
			this.BarBlending = true;
			this.TextureLinearFilter = true;
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x00138A96 File Offset: 0x00136C96
		public void Flash(int count)
		{
			this.m_flashCount = MathUtils.Max(this.m_flashCount, (float)count);
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x00138AAC File Offset: 0x00136CAC
		public override void Draw(Widget.DrawContext dc)
		{
			BaseBatch baseBatch = (this.BarSubtexture == null) ? dc.PrimitivesRenderer2D.FlatBatch(0, DepthStencilState.None, null, null) : dc.PrimitivesRenderer2D.TexturedBatch(this.BarSubtexture.Texture, false, 0, DepthStencilState.None, null, null, this.TextureLinearFilter ? SamplerState.LinearClamp : SamplerState.PointClamp);
			int start = 0;
			int num;
			if (baseBatch is TexturedBatch2D)
			{
				num = ((TexturedBatch2D)baseBatch).TriangleVertices.Count;
			}
			else
			{
				start = ((FlatBatch2D)baseBatch).LineVertices.Count;
				num = ((FlatBatch2D)baseBatch).TriangleVertices.Count;
			}
			Vector2 zero = Vector2.Zero;
			if (this.m_layoutDirection == LayoutDirection.Horizontal)
			{
				zero.X += this.Spacing / 2f;
			}
			else
			{
				zero.Y += this.Spacing / 2f;
			}
			int num2 = this.HalfBars ? 1 : 2;
			for (int i = 0; i < 2 * this.BarsCount; i += num2)
			{
				bool flag = i % 2 == 0;
				float num3 = 0.5f * (float)i;
				float num4 = (!this.FlipDirection) ? MathUtils.Clamp((this.Value - num3 / (float)this.BarsCount) * (float)this.BarsCount, 0f, 1f) : MathUtils.Clamp((this.Value - ((float)this.BarsCount - num3 - 1f) / (float)this.BarsCount) * (float)this.BarsCount, 0f, 1f);
				if (!this.BarBlending)
				{
					num4 = MathUtils.Ceiling(num4);
				}
				float s = (this.m_flashCount > 0f) ? (1f - MathUtils.Abs(MathUtils.Sin(this.m_flashCount * 3.1415927f))) : 1f;
				Color c = this.LitBarColor;
				if (this.LitBarColor2 != Color.Transparent && this.BarsCount > 1)
				{
					c = Color.Lerp(this.LitBarColor, this.LitBarColor2, num3 / (float)(this.BarsCount - 1));
				}
				Color color = Color.Lerp(this.UnlitBarColor, c, num4) * s * base.GlobalColorTransform;
				if (this.HalfBars)
				{
					if (flag)
					{
						Vector2 zero2 = Vector2.Zero;
						Vector2 v = (this.m_layoutDirection == LayoutDirection.Horizontal) ? new Vector2(0.5f, 1f) : new Vector2(1f, 0.5f);
						if (baseBatch is TexturedBatch2D)
						{
							Vector2 topLeft = this.BarSubtexture.TopLeft;
							Vector2 texCoord = new Vector2(MathUtils.Lerp(this.BarSubtexture.TopLeft.X, this.BarSubtexture.BottomRight.X, v.X), MathUtils.Lerp(this.BarSubtexture.TopLeft.Y, this.BarSubtexture.BottomRight.Y, v.Y));
							((TexturedBatch2D)baseBatch).QueueQuad(zero + zero2 * this.BarSize, zero + v * this.BarSize, 0f, topLeft, texCoord, color);
						}
						else
						{
							((FlatBatch2D)baseBatch).QueueQuad(zero + zero2 * this.BarSize, zero + v * this.BarSize, 0f, color);
						}
					}
					else
					{
						Vector2 v2 = (this.m_layoutDirection == LayoutDirection.Horizontal) ? new Vector2(0.5f, 0f) : new Vector2(0f, 0.5f);
						Vector2 one = Vector2.One;
						if (baseBatch is TexturedBatch2D)
						{
							Vector2 texCoord2 = new Vector2(MathUtils.Lerp(this.BarSubtexture.TopLeft.X, this.BarSubtexture.BottomRight.X, v2.X), MathUtils.Lerp(this.BarSubtexture.TopLeft.Y, this.BarSubtexture.BottomRight.Y, v2.Y));
							Vector2 bottomRight = this.BarSubtexture.BottomRight;
							((TexturedBatch2D)baseBatch).QueueQuad(zero + v2 * this.BarSize, zero + one * this.BarSize, 0f, texCoord2, bottomRight, color);
						}
						else
						{
							((FlatBatch2D)baseBatch).QueueQuad(zero + v2 * this.BarSize, zero + one * this.BarSize, 0f, color);
						}
					}
				}
				else
				{
					Vector2 zero3 = Vector2.Zero;
					Vector2 one2 = Vector2.One;
					if (baseBatch is TexturedBatch2D)
					{
						Vector2 topLeft2 = this.BarSubtexture.TopLeft;
						Vector2 bottomRight2 = this.BarSubtexture.BottomRight;
						((TexturedBatch2D)baseBatch).QueueQuad(zero + zero3 * this.BarSize, zero + one2 * this.BarSize, 0f, topLeft2, bottomRight2, color);
					}
					else
					{
						((FlatBatch2D)baseBatch).QueueQuad(zero + zero3 * this.BarSize, zero + one2 * this.BarSize, 0f, color);
						((FlatBatch2D)baseBatch).QueueRectangle(zero + zero3 * this.BarSize, zero + one2 * this.BarSize, 0f, Color.MultiplyColorOnly(color, 0.75f));
					}
				}
				if (!flag || !this.HalfBars)
				{
					if (this.m_layoutDirection == LayoutDirection.Horizontal)
					{
						zero.X += this.BarSize.X + this.Spacing;
					}
					else
					{
						zero.Y += this.BarSize.Y + this.Spacing;
					}
				}
			}
			if (baseBatch is TexturedBatch2D)
			{
				((TexturedBatch2D)baseBatch).TransformTriangles(base.GlobalTransform, num, -1);
			}
			else
			{
				((FlatBatch2D)baseBatch).TransformLines(base.GlobalTransform, start, -1);
				((FlatBatch2D)baseBatch).TransformTriangles(base.GlobalTransform, num, -1);
			}
			this.m_flashCount = MathUtils.Max(this.m_flashCount - 4f * Time.FrameDuration, 0f);
		}

		// Token: 0x0600231A RID: 8986 RVA: 0x001390D4 File Offset: 0x001372D4
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = true;
			base.DesiredSize = ((this.m_layoutDirection == LayoutDirection.Horizontal) ? new Vector2((this.BarSize.X + this.Spacing) * (float)this.BarsCount, this.BarSize.Y) : new Vector2(this.BarSize.X, (this.BarSize.Y + this.Spacing) * (float)this.BarsCount));
		}

		// Token: 0x04001825 RID: 6181
		public float m_value;

		// Token: 0x04001826 RID: 6182
		public int m_barsCount = 8;

		// Token: 0x04001827 RID: 6183
		public Color m_litBarColor = new Color(16, 140, 0);

		// Token: 0x04001828 RID: 6184
		public Color m_litBarColor2 = Color.Transparent;

		// Token: 0x04001829 RID: 6185
		public Color m_unlitBarColor = new Color(48, 48, 48);

		// Token: 0x0400182A RID: 6186
		public Subtexture m_barSubtexture;

		// Token: 0x0400182B RID: 6187
		public LayoutDirection m_layoutDirection;

		// Token: 0x0400182C RID: 6188
		public float m_flashCount;

		// Token: 0x0400182D RID: 6189
		public bool m_textureLinearFilter;
	}
}
