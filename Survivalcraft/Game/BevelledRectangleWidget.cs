using System;
using System.Linq;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003C1 RID: 961
	public class BevelledRectangleWidget : Widget
	{
		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x001227A5 File Offset: 0x001209A5
		// (set) Token: 0x06001FD8 RID: 8152 RVA: 0x001227AD File Offset: 0x001209AD
		public Vector2 Size { get; set; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x001227B6 File Offset: 0x001209B6
		// (set) Token: 0x06001FDA RID: 8154 RVA: 0x001227BE File Offset: 0x001209BE
		public float RoundingRadius
		{
			get
			{
				return this.m_roundingRadius;
			}
			set
			{
				if (value != this.m_roundingRadius)
				{
					this.m_roundingRadius = value;
					this.m_cachedBatchesValid = false;
				}
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001FDB RID: 8155 RVA: 0x001227D7 File Offset: 0x001209D7
		// (set) Token: 0x06001FDC RID: 8156 RVA: 0x001227DF File Offset: 0x001209DF
		public int RoundingCount
		{
			get
			{
				return this.m_roundingCount;
			}
			set
			{
				if (value != this.m_roundingCount)
				{
					this.m_roundingCount = value;
					this.m_cachedBatchesValid = false;
				}
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001FDD RID: 8157 RVA: 0x001227F8 File Offset: 0x001209F8
		// (set) Token: 0x06001FDE RID: 8158 RVA: 0x00122800 File Offset: 0x00120A00
		public float BevelSize
		{
			get
			{
				return this.m_bevelSize;
			}
			set
			{
				if (value != this.m_bevelSize)
				{
					this.m_bevelSize = value;
					this.m_cachedBatchesValid = false;
				}
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001FDF RID: 8159 RVA: 0x00122819 File Offset: 0x00120A19
		// (set) Token: 0x06001FE0 RID: 8160 RVA: 0x00122821 File Offset: 0x00120A21
		public float DirectionalLight
		{
			get
			{
				return this.m_directionalLight;
			}
			set
			{
				if (value != this.m_directionalLight)
				{
					this.m_directionalLight = value;
					this.m_cachedBatchesValid = false;
				}
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x0012283A File Offset: 0x00120A3A
		// (set) Token: 0x06001FE2 RID: 8162 RVA: 0x00122842 File Offset: 0x00120A42
		public float AmbientLight
		{
			get
			{
				return this.m_ambientLight;
			}
			set
			{
				if (value != this.m_ambientLight)
				{
					this.m_ambientLight = value;
					this.m_cachedBatchesValid = false;
				}
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001FE3 RID: 8163 RVA: 0x0012285B File Offset: 0x00120A5B
		// (set) Token: 0x06001FE4 RID: 8164 RVA: 0x00122863 File Offset: 0x00120A63
		public Texture2D Texture
		{
			get
			{
				return this.m_texture;
			}
			set
			{
				if (value != this.m_texture)
				{
					this.m_texture = value;
				}
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001FE5 RID: 8165 RVA: 0x00122875 File Offset: 0x00120A75
		// (set) Token: 0x06001FE6 RID: 8166 RVA: 0x0012287D File Offset: 0x00120A7D
		public float TextureScale { get; set; }

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001FE7 RID: 8167 RVA: 0x00122886 File Offset: 0x00120A86
		// (set) Token: 0x06001FE8 RID: 8168 RVA: 0x0012288E File Offset: 0x00120A8E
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

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001FE9 RID: 8169 RVA: 0x001228A0 File Offset: 0x00120AA0
		// (set) Token: 0x06001FEA RID: 8170 RVA: 0x001228A8 File Offset: 0x00120AA8
		public Color CenterColor
		{
			get
			{
				return this.m_centerColor;
			}
			set
			{
				if (value != this.m_centerColor)
				{
					this.m_centerColor = value;
					this.m_cachedBatchesValid = false;
				}
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001FEB RID: 8171 RVA: 0x001228C6 File Offset: 0x00120AC6
		// (set) Token: 0x06001FEC RID: 8172 RVA: 0x001228CE File Offset: 0x00120ACE
		public Color BevelColor
		{
			get
			{
				return this.m_bevelColor;
			}
			set
			{
				if (value != this.m_bevelColor)
				{
					this.m_bevelColor = value;
					this.m_cachedBatchesValid = false;
				}
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001FED RID: 8173 RVA: 0x001228EC File Offset: 0x00120AEC
		// (set) Token: 0x06001FEE RID: 8174 RVA: 0x001228F4 File Offset: 0x00120AF4
		public Color ShadowColor
		{
			get
			{
				return this.m_shadowColor;
			}
			set
			{
				if (value != this.m_shadowColor)
				{
					this.m_shadowColor = value;
					this.m_cachedBatchesValid = false;
				}
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001FEF RID: 8175 RVA: 0x00122912 File Offset: 0x00120B12
		// (set) Token: 0x06001FF0 RID: 8176 RVA: 0x0012291A File Offset: 0x00120B1A
		public float ShadowSize
		{
			get
			{
				return this.m_shadowSize;
			}
			set
			{
				if (value != this.m_shadowSize)
				{
					this.m_shadowSize = value;
					this.m_cachedBatchesValid = false;
				}
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001FF1 RID: 8177 RVA: 0x00122933 File Offset: 0x00120B33
		public Vector2 TextureOffset
		{
			get
			{
				return Vector2.Zero;
			}
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x0012293C File Offset: 0x00120B3C
		public BevelledRectangleWidget()
		{
			this.Size = new Vector2(float.PositiveInfinity);
			this.TextureLinearFilter = false;
			this.TextureScale = 1f;
			this.RoundingRadius = 6f;
			this.RoundingCount = 3;
			this.BevelSize = 2f;
			this.AmbientLight = 0.6f;
			this.DirectionalLight = 0.4f;
			this.CenterColor = new Color(181, 172, 154);
			this.BevelColor = new Color(181, 172, 154);
			this.ShadowColor = new Color(0, 0, 0, 32);
			this.ShadowSize = 2f;
			this.IsHitTestVisible = false;
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x00122A28 File Offset: 0x00120C28
		public override void Draw(Widget.DrawContext dc)
		{
			Color centerColor = this.CenterColor * new Vector4(0.6f, 0.6f, 0.6f, 1f);
			Color bevelColor = this.BevelColor;
			Color shadowColor = this.ShadowColor;
			bool flag = shadowColor != Color.Transparent && this.BevelSize > 0f;
			float globalScale = base.GlobalScale;
			if (globalScale != this.m_cachedPixelsPerUnit)
			{
				this.m_cachedPixelsPerUnit = globalScale;
				this.m_cachedBatchesValid = false;
			}
			Vector2 vector = new Vector2(this.TextureScale) / base.RootWidget.GlobalScale;
			if (vector != this.m_cachedTextureScale)
			{
				this.m_cachedTextureScale = vector;
				this.m_cachedBatchesValid = false;
			}
			float antialiasSize = 1f / globalScale;
			if (this.Texture != null)
			{
				if (!this.m_cachedBatchesValid)
				{
					bool flatShading = this.m_points.Any((BevelledShapeRenderer.Point p) => p.RoundingCount == 0);
					this.m_cachedShadowBatch.Clear();
					this.m_cachedTexturedBatch.Clear();
					this.m_cachedTexturedBatch.Texture = this.Texture;
					if (flag)
					{
						BevelledShapeRenderer.QueueShapeShadow(this.m_cachedShadowBatch, this.m_points, globalScale, this.ShadowSize, shadowColor);
					}
					BevelledShapeRenderer.QueueShape(this.m_cachedTexturedBatch, this.m_points, vector, this.TextureOffset, globalScale, antialiasSize, this.BevelSize, flatShading, centerColor, bevelColor, this.DirectionalLight, this.AmbientLight);
					this.m_cachedBatchesValid = true;
				}
				if (flag)
				{
					if (this.m_flatBatch == null)
					{
						this.m_flatBatch = dc.PrimitivesRenderer2D.FlatBatch(0, DepthStencilState.None, null, null);
					}
					this.m_flatBatch.QueueBatch(this.m_cachedShadowBatch, new Matrix?(Matrix.CreateTranslation(this.ShadowSize, this.ShadowSize, 0f) * base.GlobalTransform), new Color?(base.GlobalColorTransform));
				}
				if (this.m_texturedBatch == null)
				{
					this.m_texturedBatch = dc.PrimitivesRenderer2D.TexturedBatch(this.Texture, false, 1, null, null, null, this.TextureLinearFilter ? SamplerState.LinearWrap : SamplerState.PointWrap);
				}
				this.m_texturedBatch.QueueBatch(this.m_cachedTexturedBatch, new Matrix?(base.GlobalTransform), new Color?(base.GlobalColorTransform));
				return;
			}
			if (!this.m_cachedBatchesValid)
			{
				bool flatShading2 = this.m_points.Any((BevelledShapeRenderer.Point p) => p.RoundingCount == 0);
				this.m_cachedShadowBatch.Clear();
				this.m_cachedFlatBatch.Clear();
				if (flag)
				{
					BevelledShapeRenderer.QueueShapeShadow(this.m_cachedShadowBatch, this.m_points, globalScale, this.ShadowSize, shadowColor);
				}
				BevelledShapeRenderer.QueueShape(this.m_cachedFlatBatch, this.m_points, globalScale, antialiasSize, this.BevelSize, flatShading2, centerColor, bevelColor, this.DirectionalLight, this.AmbientLight);
				this.m_cachedBatchesValid = true;
			}
			if (this.m_flatBatch == null)
			{
				this.m_flatBatch = dc.PrimitivesRenderer2D.FlatBatch(0, DepthStencilState.None, null, null);
			}
			if (flag)
			{
				this.m_flatBatch.QueueBatch(this.m_cachedShadowBatch, new Matrix?(Matrix.CreateTranslation(this.ShadowSize, this.ShadowSize, 0f) * base.GlobalTransform), new Color?(base.GlobalColorTransform));
			}
			this.m_flatBatch.QueueBatch(this.m_cachedFlatBatch, new Matrix?(base.GlobalTransform), new Color?(base.GlobalColorTransform));
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x00122D9C File Offset: 0x00120F9C
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = (this.BevelColor.A != 0 || this.CenterColor.A > 0);
			base.DesiredSize = this.Size;
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x00122DE0 File Offset: 0x00120FE0
		public override void ArrangeOverride()
		{
			Vector2 vector = new Vector2(0f, 0f);
			Vector2 vector2 = new Vector2(base.ActualSize.X, 0f);
			Vector2 vector3 = new Vector2(base.ActualSize.X, base.ActualSize.Y);
			Vector2 vector4 = new Vector2(0f, base.ActualSize.Y);
			if (vector != this.m_points[0].Position || vector2 != this.m_points[1].Position || vector3 != this.m_points[2].Position || vector4 != this.m_points[3].Position)
			{
				this.m_points[0] = new BevelledShapeRenderer.Point
				{
					Position = vector,
					RoundingRadius = this.RoundingRadius,
					RoundingCount = this.RoundingCount
				};
				this.m_points[1] = new BevelledShapeRenderer.Point
				{
					Position = vector2,
					RoundingRadius = this.RoundingRadius,
					RoundingCount = this.RoundingCount
				};
				this.m_points[2] = new BevelledShapeRenderer.Point
				{
					Position = vector3,
					RoundingRadius = this.RoundingRadius,
					RoundingCount = this.RoundingCount
				};
				this.m_points[3] = new BevelledShapeRenderer.Point
				{
					Position = vector4,
					RoundingRadius = this.RoundingRadius,
					RoundingCount = this.RoundingCount
				};
				this.m_cachedBatchesValid = false;
			}
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x00122F98 File Offset: 0x00121198
		public static void QueueBevelledRectangle(TexturedBatch2D texturedBatch, FlatBatch2D flatBatch, Vector2 c1, Vector2 c2, float depth, float bevelSize, Color color, Color bevelColor, Color shadowColor, float ambientLight, float directionalLight, float textureScale)
		{
			float num = MathUtils.Abs(bevelSize);
			Vector2 vector2 = c1 + new Vector2(num);
			Vector2 vector3 = c2 - new Vector2(num);
			Vector2 vector4 = c2 + new Vector2(1.5f * num);
			float x = c1.X;
			float x2 = vector2.X;
			float x3 = vector3.X;
			float x4 = c2.X;
			float x5 = vector4.X;
			float y = c1.Y;
			float y2 = vector2.Y;
			float y3 = vector3.Y;
			float y4 = c2.Y;
			float y5 = vector4.Y;
			float num2 = MathUtils.Saturate(((bevelSize > 0f) ? 1f : -0.75f) * directionalLight + ambientLight);
			float num3 = MathUtils.Saturate(((bevelSize > 0f) ? -0.75f : 1f) * directionalLight + ambientLight);
			float num4 = MathUtils.Saturate(((bevelSize > 0f) ? -0.375f : 0.5f) * directionalLight + ambientLight);
			float num5 = MathUtils.Saturate(((bevelSize > 0f) ? 0.5f : -0.375f) * directionalLight + ambientLight);
			float num6 = MathUtils.Saturate(0f * directionalLight + ambientLight);
			Color color2 = new Color((byte)(num4 * (float)bevelColor.R), (byte)(num4 * (float)bevelColor.G), (byte)(num4 * (float)bevelColor.B), bevelColor.A);
			Color color3 = new Color((byte)(num5 * (float)bevelColor.R), (byte)(num5 * (float)bevelColor.G), (byte)(num5 * (float)bevelColor.B), bevelColor.A);
			Color color4 = new Color((byte)(num2 * (float)bevelColor.R), (byte)(num2 * (float)bevelColor.G), (byte)(num2 * (float)bevelColor.B), bevelColor.A);
			Color color5 = new Color((byte)(num3 * (float)bevelColor.R), (byte)(num3 * (float)bevelColor.G), (byte)(num3 * (float)bevelColor.B), bevelColor.A);
			Color color6 = new Color((byte)(num6 * (float)color.R), (byte)(num6 * (float)color.G), (byte)(num6 * (float)color.B), color.A);
			if (texturedBatch != null)
			{
				float num7 = textureScale / (float)texturedBatch.Texture.Width;
				float num8 = textureScale / (float)texturedBatch.Texture.Height;
				float num9 = x * num7;
				float num10 = y * num8;
				float x6 = num9;
				float x7 = (x2 - x) * num7 + num9;
				float x8 = (x3 - x) * num7 + num9;
				float x9 = (x4 - x) * num7 + num9;
				float y6 = num10;
				float y7 = (y2 - y) * num8 + num10;
				float y8 = (y3 - y) * num8 + num10;
				float y9 = (y4 - y) * num8 + num10;
				if (bevelColor.A > 0)
				{
					texturedBatch.QueueQuad(new Vector2(x, y), new Vector2(x2, y2), new Vector2(x3, y2), new Vector2(x4, y), depth, new Vector2(x6, y6), new Vector2(x7, y7), new Vector2(x8, y7), new Vector2(x9, y6), color4);
					texturedBatch.QueueQuad(new Vector2(x3, y2), new Vector2(x3, y3), new Vector2(x4, y4), new Vector2(x4, y), depth, new Vector2(x8, y7), new Vector2(x8, y8), new Vector2(x9, y9), new Vector2(x9, y6), color3);
					texturedBatch.QueueQuad(new Vector2(x, y4), new Vector2(x4, y4), new Vector2(x3, y3), new Vector2(x2, y3), depth, new Vector2(x6, y9), new Vector2(x9, y9), new Vector2(x8, y8), new Vector2(x7, y8), color5);
					texturedBatch.QueueQuad(new Vector2(x, y), new Vector2(x, y4), new Vector2(x2, y3), new Vector2(x2, y2), depth, new Vector2(x6, y6), new Vector2(x6, y9), new Vector2(x7, y8), new Vector2(x7, y7), color2);
				}
				if (color6.A > 0)
				{
					texturedBatch.QueueQuad(new Vector2(x2, y2), new Vector2(x3, y3), depth, new Vector2(x7, y7), new Vector2(x8, y8), color6);
				}
			}
			else if (flatBatch != null)
			{
				if (bevelColor.A > 0)
				{
					flatBatch.QueueQuad(new Vector2(x, y), new Vector2(x2, y2), new Vector2(x3, y2), new Vector2(x4, y), depth, color4);
					flatBatch.QueueQuad(new Vector2(x3, y2), new Vector2(x3, y3), new Vector2(x4, y4), new Vector2(x4, y), depth, color3);
					flatBatch.QueueQuad(new Vector2(x, y4), new Vector2(x4, y4), new Vector2(x3, y3), new Vector2(x2, y3), depth, color5);
					flatBatch.QueueQuad(new Vector2(x, y), new Vector2(x, y4), new Vector2(x2, y3), new Vector2(x2, y2), depth, color2);
				}
				if (color6.A > 0)
				{
					flatBatch.QueueQuad(new Vector2(x2, y2), new Vector2(x3, y3), depth, color6);
				}
			}
			if (bevelSize > 0f && flatBatch != null && shadowColor.A > 0)
			{
				Color color7 = shadowColor;
				Color color8 = new Color(0, 0, 0, 0);
				flatBatch.QueueTriangle(new Vector2(x, y4), new Vector2(x2, y5), new Vector2(x2, y4), depth, color8, color8, color7);
				flatBatch.QueueTriangle(new Vector2(x4, y), new Vector2(x4, y2), new Vector2(x5, y2), depth, color8, color7, color8);
				flatBatch.QueueTriangle(new Vector2(x4, y4), new Vector2(x4, y5), new Vector2(x5, y4), depth, color7, color8, color8);
				flatBatch.QueueQuad(new Vector2(x2, y4), new Vector2(x2, y5), new Vector2(x4, y5), new Vector2(x4, y4), depth, color7, color8, color8, color7);
				flatBatch.QueueQuad(new Vector2(x4, y2), new Vector2(x4, y4), new Vector2(x5, y4), new Vector2(x5, y2), depth, color7, color7, color8, color8);
			}
		}

		// Token: 0x0400162B RID: 5675
		public Texture2D m_texture;

		// Token: 0x0400162C RID: 5676
		public bool m_textureLinearFilter;

		// Token: 0x0400162D RID: 5677
		private float m_roundingRadius;

		// Token: 0x0400162E RID: 5678
		private int m_roundingCount;

		// Token: 0x0400162F RID: 5679
		private float m_bevelSize;

		// Token: 0x04001630 RID: 5680
		private float m_ambientLight;

		// Token: 0x04001631 RID: 5681
		private float m_directionalLight;

		// Token: 0x04001632 RID: 5682
		private Color m_centerColor;

		// Token: 0x04001633 RID: 5683
		private Color m_bevelColor;

		// Token: 0x04001634 RID: 5684
		private Color m_shadowColor;

		// Token: 0x04001635 RID: 5685
		private float m_shadowSize;

		// Token: 0x04001636 RID: 5686
		private FlatBatch2D m_flatBatch;

		// Token: 0x04001637 RID: 5687
		private TexturedBatch2D m_texturedBatch;

		// Token: 0x04001638 RID: 5688
		private BevelledShapeRenderer.Point[] m_points = new BevelledShapeRenderer.Point[4];

		// Token: 0x04001639 RID: 5689
		private FlatBatch2D m_cachedShadowBatch = new FlatBatch2D();

		// Token: 0x0400163A RID: 5690
		private FlatBatch2D m_cachedFlatBatch = new FlatBatch2D();

		// Token: 0x0400163B RID: 5691
		private TexturedBatch2D m_cachedTexturedBatch = new TexturedBatch2D();

		// Token: 0x0400163C RID: 5692
		private bool m_cachedBatchesValid;

		// Token: 0x0400163D RID: 5693
		private float m_cachedPixelsPerUnit;

		// Token: 0x0400163E RID: 5694
		private Vector2 m_cachedTextureScale;
	}
}
