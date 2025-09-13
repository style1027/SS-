using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003F3 RID: 1011
	public class RectangleWidget : Widget
	{
		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06002229 RID: 8745 RVA: 0x0013422A File Offset: 0x0013242A
		// (set) Token: 0x0600222A RID: 8746 RVA: 0x00134232 File Offset: 0x00132432
		public Vector2 Size { get; set; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x0600222B RID: 8747 RVA: 0x0013423B File Offset: 0x0013243B
		// (set) Token: 0x0600222C RID: 8748 RVA: 0x00134243 File Offset: 0x00132443
		public float Depth { get; set; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x0600222D RID: 8749 RVA: 0x0013424C File Offset: 0x0013244C
		// (set) Token: 0x0600222E RID: 8750 RVA: 0x00134254 File Offset: 0x00132454
		public bool DepthWriteEnabled
		{
			get
			{
				return this.m_depthWriteEnabled;
			}
			set
			{
				if (value != this.m_depthWriteEnabled)
				{
					this.m_depthWriteEnabled = value;
				}
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600222F RID: 8751 RVA: 0x00134266 File Offset: 0x00132466
		// (set) Token: 0x06002230 RID: 8752 RVA: 0x0013426E File Offset: 0x0013246E
		public Subtexture Subtexture
		{
			get
			{
				return this.m_subtexture;
			}
			set
			{
				if (value != this.m_subtexture)
				{
					this.m_subtexture = value;
				}
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06002231 RID: 8753 RVA: 0x00134280 File Offset: 0x00132480
		// (set) Token: 0x06002232 RID: 8754 RVA: 0x00134288 File Offset: 0x00132488
		public bool TextureWrap
		{
			get
			{
				return this.m_textureWrap;
			}
			set
			{
				if (value != this.m_textureWrap)
				{
					this.m_textureWrap = value;
				}
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06002233 RID: 8755 RVA: 0x0013429A File Offset: 0x0013249A
		// (set) Token: 0x06002234 RID: 8756 RVA: 0x001342A2 File Offset: 0x001324A2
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

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06002235 RID: 8757 RVA: 0x001342B4 File Offset: 0x001324B4
		// (set) Token: 0x06002236 RID: 8758 RVA: 0x001342BC File Offset: 0x001324BC
		public bool FlipHorizontal { get; set; }

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06002237 RID: 8759 RVA: 0x001342C5 File Offset: 0x001324C5
		// (set) Token: 0x06002238 RID: 8760 RVA: 0x001342CD File Offset: 0x001324CD
		public bool FlipVertical { get; set; }

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06002239 RID: 8761 RVA: 0x001342D6 File Offset: 0x001324D6
		// (set) Token: 0x0600223A RID: 8762 RVA: 0x001342DE File Offset: 0x001324DE
		public Color FillColor { get; set; }

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x0600223B RID: 8763 RVA: 0x001342E7 File Offset: 0x001324E7
		// (set) Token: 0x0600223C RID: 8764 RVA: 0x001342EF File Offset: 0x001324EF
		public Color OutlineColor { get; set; }

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x0600223D RID: 8765 RVA: 0x001342F8 File Offset: 0x001324F8
		// (set) Token: 0x0600223E RID: 8766 RVA: 0x00134300 File Offset: 0x00132500
		public float OutlineThickness { get; set; }

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x0600223F RID: 8767 RVA: 0x00134309 File Offset: 0x00132509
		// (set) Token: 0x06002240 RID: 8768 RVA: 0x00134311 File Offset: 0x00132511
		public Vector2 Texcoord1 { get; set; }

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06002241 RID: 8769 RVA: 0x0013431A File Offset: 0x0013251A
		// (set) Token: 0x06002242 RID: 8770 RVA: 0x00134322 File Offset: 0x00132522
		public Vector2 Texcoord2 { get; set; }

		// Token: 0x06002243 RID: 8771 RVA: 0x0013432C File Offset: 0x0013252C
		public RectangleWidget()
		{
			this.Size = new Vector2(float.PositiveInfinity);
			this.TextureLinearFilter = true;
			this.FillColor = Color.Black;
			this.OutlineColor = Color.White;
			this.OutlineThickness = 1f;
			this.IsHitTestVisible = false;
			this.Texcoord1 = Vector2.Zero;
			this.Texcoord2 = Vector2.One;
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x00134394 File Offset: 0x00132594
		public override void Draw(Widget.DrawContext dc)
		{
			if (this.FillColor.A == 0 && (this.OutlineColor.A == 0 || this.OutlineThickness <= 0f))
			{
				return;
			}
			DepthStencilState depthStencilState = this.DepthWriteEnabled ? DepthStencilState.DepthWrite : DepthStencilState.None;
			Matrix i = base.GlobalTransform;
			Vector2 v = Vector2.Zero;
			Vector2 v2 = new Vector2(base.ActualSize.X, 0f);
			Vector2 v3 = base.ActualSize;
			Vector2 v4 = new Vector2(0f, base.ActualSize.Y);
			Vector2 result;
			Vector2.Transform(ref v, ref i, out result);
			Vector2 result2;
			Vector2.Transform(ref v2, ref i, out result2);
			Vector2 result3;
			Vector2.Transform(ref v3, ref i, out result3);
			Vector2 result4;
			Vector2.Transform(ref v4, ref i, out result4);
			Color color = this.FillColor * base.GlobalColorTransform;
			if (color.A != 0)
			{
				if (this.Subtexture != null)
				{
					SamplerState samplerState = (!this.TextureWrap) ? (this.TextureLinearFilter ? SamplerState.LinearClamp : SamplerState.PointClamp) : (this.TextureLinearFilter ? SamplerState.LinearWrap : SamplerState.PointWrap);
					TexturedBatch2D texturedBatch2D = dc.PrimitivesRenderer2D.TexturedBatch(this.Subtexture.Texture, true, 0, depthStencilState, null, null, samplerState);
					Vector2 zero = default(Vector2);
					Vector2 texCoord2 = default(Vector2);
					Vector2 texCoord3;
					Vector2 texCoord4;
					if (this.TextureWrap)
					{
						zero = Vector2.Zero;
						texCoord3 = new Vector2(base.ActualSize.X / (float)this.Subtexture.Texture.Width, 0f);
						texCoord2 = new Vector2(base.ActualSize.X / (float)this.Subtexture.Texture.Width, base.ActualSize.Y / (float)this.Subtexture.Texture.Height);
						texCoord4 = new Vector2(0f, base.ActualSize.Y / (float)this.Subtexture.Texture.Height);
					}
					else
					{
						zero.X = MathUtils.Lerp(this.Subtexture.TopLeft.X, this.Subtexture.BottomRight.X, this.Texcoord1.X);
						zero.Y = MathUtils.Lerp(this.Subtexture.TopLeft.Y, this.Subtexture.BottomRight.Y, this.Texcoord1.Y);
						texCoord2.X = MathUtils.Lerp(this.Subtexture.TopLeft.X, this.Subtexture.BottomRight.X, this.Texcoord2.X);
						texCoord2.Y = MathUtils.Lerp(this.Subtexture.TopLeft.Y, this.Subtexture.BottomRight.Y, this.Texcoord2.Y);
						texCoord3 = new Vector2(texCoord2.X, zero.Y);
						texCoord4 = new Vector2(zero.X, texCoord2.Y);
					}
					if (this.FlipHorizontal)
					{
						Utilities.Swap<float>(ref zero.X, ref texCoord3.X);
						Utilities.Swap<float>(ref texCoord2.X, ref texCoord4.X);
					}
					if (this.FlipVertical)
					{
						Utilities.Swap<float>(ref zero.Y, ref texCoord2.Y);
						Utilities.Swap<float>(ref texCoord3.Y, ref texCoord4.Y);
					}
					texturedBatch2D.QueueQuad(result, result2, result3, result4, this.Depth, zero, texCoord3, texCoord2, texCoord4, color);
				}
				else
				{
					dc.PrimitivesRenderer2D.FlatBatch(1, depthStencilState, null, null).QueueQuad(result, result2, result3, result4, this.Depth, color);
				}
			}
			Color color2 = this.OutlineColor * base.GlobalColorTransform;
			if (color2.A != 0 && this.OutlineThickness > 0f)
			{
				FlatBatch2D flatBatch2D = dc.PrimitivesRenderer2D.FlatBatch(1, depthStencilState, null, null);
				Vector2 vector = Vector2.Normalize(base.GlobalTransform.Right.XY);
				Vector2 v5 = -Vector2.Normalize(base.GlobalTransform.Up.XY);
				int num = (int)MathUtils.Max(MathUtils.Round(this.OutlineThickness * base.GlobalTransform.Right.Length()), 1f);
				for (int j = 0; j < num; j++)
				{
					flatBatch2D.QueueLine(result, result2, this.Depth, color2);
					flatBatch2D.QueueLine(result2, result3, this.Depth, color2);
					flatBatch2D.QueueLine(result3, result4, this.Depth, color2);
					flatBatch2D.QueueLine(result4, result, this.Depth, color2);
					result += vector - v5;
					result2 += -vector - v5;
					result3 += -vector + v5;
					result4 += vector + v5;
				}
			}
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x0013489C File Offset: 0x00132A9C
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = (this.FillColor.A != 0 || (this.OutlineColor.A != 0 && this.OutlineThickness > 0f));
			base.DesiredSize = this.Size;
		}

		// Token: 0x040017B6 RID: 6070
		public Subtexture m_subtexture;

		// Token: 0x040017B7 RID: 6071
		public bool m_textureWrap;

		// Token: 0x040017B8 RID: 6072
		public bool m_textureLinearFilter;

		// Token: 0x040017B9 RID: 6073
		public bool m_depthWriteEnabled;
	}
}
