using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;
using Engine.Media;

namespace Game
{
	// Token: 0x020003D9 RID: 985
	public class FontTextWidget : Widget
	{
		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x00127B5C File Offset: 0x00125D5C
		// (set) Token: 0x060020CD RID: 8397 RVA: 0x00127B64 File Offset: 0x00125D64
		public Vector2 Size { get; set; }

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x00127B6D File Offset: 0x00125D6D
		// (set) Token: 0x060020CF RID: 8399 RVA: 0x00127B75 File Offset: 0x00125D75
		public virtual string Text
		{
			get
			{
				return this.m_text;
			}
			set
			{
				if (this.m_text != value && value != null)
				{
					this.m_text = value;
					this.m_linesSize = null;
				}
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x00127B9B File Offset: 0x00125D9B
		// (set) Token: 0x060020D1 RID: 8401 RVA: 0x00127BA3 File Offset: 0x00125DA3
		public TextAnchor TextAnchor { get; set; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x00127BAC File Offset: 0x00125DAC
		// (set) Token: 0x060020D3 RID: 8403 RVA: 0x00127BB4 File Offset: 0x00125DB4
		public TextOrientation TextOrientation
		{
			get
			{
				return this.m_textOrientation;
			}
			set
			{
				if (value != this.m_textOrientation)
				{
					this.m_textOrientation = value;
					this.m_linesSize = null;
				}
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x00127BD2 File Offset: 0x00125DD2
		// (set) Token: 0x060020D5 RID: 8405 RVA: 0x00127BE7 File Offset: 0x00125DE7
		public BitmapFont Font
		{
			get
			{
				if (LabelWidget.BitmapFont != null)
				{
					return LabelWidget.BitmapFont;
				}
				return this.m_font;
			}
			set
			{
				if (value != this.m_font)
				{
					this.m_font = value;
					this.m_linesSize = null;
				}
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x00127C05 File Offset: 0x00125E05
		// (set) Token: 0x060020D7 RID: 8407 RVA: 0x00127C0D File Offset: 0x00125E0D
		public float FontScale
		{
			get
			{
				return this.m_fontScale;
			}
			set
			{
				if (value != this.m_fontScale)
				{
					this.m_fontScale = value;
					this.m_linesSize = null;
				}
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060020D8 RID: 8408 RVA: 0x00127C2B File Offset: 0x00125E2B
		// (set) Token: 0x060020D9 RID: 8409 RVA: 0x00127C33 File Offset: 0x00125E33
		public Vector2 FontSpacing
		{
			get
			{
				return this.m_fontSpacing;
			}
			set
			{
				if (value != this.m_fontSpacing)
				{
					this.m_fontSpacing = value;
					this.m_linesSize = null;
				}
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060020DA RID: 8410 RVA: 0x00127C56 File Offset: 0x00125E56
		// (set) Token: 0x060020DB RID: 8411 RVA: 0x00127C5E File Offset: 0x00125E5E
		public bool WordWrap
		{
			get
			{
				return this.m_wordWrap;
			}
			set
			{
				if (value != this.m_wordWrap)
				{
					this.m_wordWrap = value;
					this.m_linesSize = null;
				}
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x00127C7C File Offset: 0x00125E7C
		// (set) Token: 0x060020DD RID: 8413 RVA: 0x00127C84 File Offset: 0x00125E84
		public bool Ellipsis
		{
			get
			{
				return this.m_ellipsis;
			}
			set
			{
				if (value != this.m_ellipsis)
				{
					this.m_ellipsis = value;
					this.m_linesSize = null;
				}
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060020DE RID: 8414 RVA: 0x00127CA2 File Offset: 0x00125EA2
		// (set) Token: 0x060020DF RID: 8415 RVA: 0x00127CAA File Offset: 0x00125EAA
		public int MaxLines
		{
			get
			{
				return this.m_maxLines;
			}
			set
			{
				if (value != this.m_maxLines)
				{
					this.m_maxLines = value;
					this.m_linesSize = null;
				}
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x00127CC8 File Offset: 0x00125EC8
		// (set) Token: 0x060020E1 RID: 8417 RVA: 0x00127CD0 File Offset: 0x00125ED0
		public Color Color { get; set; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060020E2 RID: 8418 RVA: 0x00127CD9 File Offset: 0x00125ED9
		// (set) Token: 0x060020E3 RID: 8419 RVA: 0x00127CE1 File Offset: 0x00125EE1
		public bool DropShadow { get; set; }

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060020E4 RID: 8420 RVA: 0x00127CEA File Offset: 0x00125EEA
		// (set) Token: 0x060020E5 RID: 8421 RVA: 0x00127CF2 File Offset: 0x00125EF2
		public bool TextureLinearFilter { get; set; }

		// Token: 0x060020E6 RID: 8422 RVA: 0x00127CFC File Offset: 0x00125EFC
		public FontTextWidget()
		{
			this.IsHitTestVisible = false;
			this.Text = string.Empty;
			this.FontScale = 1f;
			this.Color = Color.White;
			this.Font = BitmapFont.DebugFont;
			this.TextureLinearFilter = true;
			this.Size = new Vector2(-1f);
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x00127D70 File Offset: 0x00125F70
		public override void Draw(Widget.DrawContext dc)
		{
			if (!string.IsNullOrEmpty(this.Text) && this.Color.A != 0)
			{
				SamplerState samplerState = this.TextureLinearFilter ? SamplerState.LinearClamp : SamplerState.PointClamp;
				FontBatch2D fontBatch2D = dc.PrimitivesRenderer2D.FontBatch(this.Font, 1, DepthStencilState.None, null, null, samplerState);
				int count = fontBatch2D.TriangleVertices.Count;
				float num = 0f;
				if ((this.TextAnchor & TextAnchor.VerticalCenter) != TextAnchor.Default)
				{
					float num2 = this.Font.GlyphHeight * this.FontScale * this.Font.Scale + (float)(this.m_lines.Count - 1) * ((this.Font.GlyphHeight + this.Font.Spacing.Y) * this.FontScale * this.Font.Scale + this.FontSpacing.Y);
					num = (base.ActualSize.Y - num2) / 2f;
				}
				else if ((this.TextAnchor & TextAnchor.Bottom) != TextAnchor.Default)
				{
					float num3 = this.Font.GlyphHeight * this.FontScale * this.Font.Scale + (float)(this.m_lines.Count - 1) * ((this.Font.GlyphHeight + this.Font.Spacing.Y) * this.FontScale * this.Font.Scale + this.FontSpacing.Y);
					num = base.ActualSize.Y - num3;
				}
				TextAnchor anchor = this.TextAnchor & ~(TextAnchor.VerticalCenter | TextAnchor.Bottom);
				Color color = this.Color * base.GlobalColorTransform;
				float num4 = this.CalculateLineHeight();
				foreach (string line in this.m_lines)
				{
					float x = 0f;
					if ((this.TextAnchor & TextAnchor.HorizontalCenter) != TextAnchor.Default)
					{
						x = base.ActualSize.X / 2f;
					}
					else if ((this.TextAnchor & TextAnchor.Right) != TextAnchor.Default)
					{
						x = base.ActualSize.X;
					}
					bool flag = true;
					Vector2 vector = Vector2.Zero;
					float angle = 0f;
					if (this.TextOrientation == TextOrientation.Horizontal)
					{
						vector = new Vector2(x, num);
						angle = 0f;
						Rectangle scissorRectangle = Display.ScissorRectangle;
						flag = true;
					}
					else if (this.TextOrientation == TextOrientation.VerticalLeft)
					{
						vector = new Vector2(x, base.ActualSize.Y + num);
						angle = MathUtils.DegToRad(-90f);
						flag = true;
					}
					if (flag)
					{
						if (this.DropShadow)
						{
							fontBatch2D.QueueText(line, vector + 1f * new Vector2(this.FontScale), 0f, new Color(0, 0, 0, color.A), anchor, new Vector2(this.FontScale), this.FontSpacing, angle);
						}
						fontBatch2D.QueueText(line, vector, 0f, color, anchor, new Vector2(this.FontScale), this.FontSpacing, angle);
					}
					num += num4;
				}
				fontBatch2D.TransformTriangles(base.GlobalTransform, count, -1);
			}
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x001280AC File Offset: 0x001262AC
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = (!string.IsNullOrEmpty(this.Text) && this.Color.A > 0);
			if (this.TextOrientation == TextOrientation.Horizontal)
			{
				this.UpdateLines(parentAvailableSize.X, parentAvailableSize.Y);
				base.DesiredSize = new Vector2((this.Size.X < 0f) ? this.m_linesSize.Value.X : this.Size.X, (this.Size.Y < 0f) ? this.m_linesSize.Value.Y : this.Size.Y);
				return;
			}
			if (this.TextOrientation == TextOrientation.VerticalLeft)
			{
				this.UpdateLines(parentAvailableSize.Y, parentAvailableSize.X);
				base.DesiredSize = new Vector2((this.Size.X < 0f) ? this.m_linesSize.Value.Y : this.Size.X, (this.Size.Y < 0f) ? this.m_linesSize.Value.X : this.Size.Y);
			}
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x001281E8 File Offset: 0x001263E8
		public float CalculateLineHeight()
		{
			return (this.Font.GlyphHeight + this.Font.Spacing.Y + this.FontSpacing.Y) * this.FontScale * this.Font.Scale;
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x00128228 File Offset: 0x00126428
		public void UpdateLines(float availableWidth, float availableHeight)
		{
			if (this.m_linesAvailableHeight != null)
			{
				float? linesAvailableHeight = this.m_linesAvailableHeight;
				if ((linesAvailableHeight.GetValueOrDefault() == availableHeight & linesAvailableHeight != null) && this.m_linesAvailableWidth != null && this.m_linesSize != null)
				{
					float num = MathUtils.Min(this.m_linesSize.Value.X, this.m_linesAvailableWidth.Value) - 0.1f;
					float num2 = MathUtils.Max(this.m_linesSize.Value.X, this.m_linesAvailableWidth.Value) + 0.1f;
					if (availableWidth >= num && availableWidth <= num2)
					{
						return;
					}
				}
			}
			availableWidth += 0.1f;
			this.m_lines.Clear();
			string[] array = (this.Text ?? string.Empty).Split(new string[]
			{
				"\n"
			}, StringSplitOptions.None);
			string text = "...";
			float x = this.Font.MeasureText(text, new Vector2(this.FontScale), this.FontSpacing).X;
			if (this.WordWrap)
			{
				int num3 = (int)MathUtils.Min(MathUtils.Floor(availableHeight / this.CalculateLineHeight()), (float)this.MaxLines);
				for (int i = 0; i < array.Length; i++)
				{
					string text2 = array[i].TrimEnd(Array.Empty<char>());
					if (text2.Length == 0)
					{
						this.m_lines.Add(string.Empty);
					}
					else
					{
						while (text2.Length > 0)
						{
							int num4;
							bool flag;
							if (this.Ellipsis && this.m_lines.Count + 1 >= num3)
							{
								num4 = this.Font.FitText(MathUtils.Max(availableWidth - x, 0f), text2, 0, text2.Length, this.FontScale, this.FontSpacing.X);
								flag = true;
							}
							else
							{
								num4 = this.Font.FitText(availableWidth, text2, 0, text2.Length, this.FontScale, this.FontSpacing.X);
								num4 = MathUtils.Max(num4, 1);
								flag = false;
								if (num4 < text2.Length)
								{
									int num5 = num4;
									int num6 = num5 - 2;
									while (num6 >= 0 && !char.IsWhiteSpace(text2[num6]) && !char.IsPunctuation(text2[num6]))
									{
										num6--;
									}
									if (num6 < 0)
									{
										num6 = num5 - 1;
									}
									num4 = num6 + 1;
								}
							}
							string text3;
							if (num4 == text2.Length)
							{
								text3 = text2;
								text2 = string.Empty;
							}
							else
							{
								text3 = text2.Substring(0, num4).TrimEnd(Array.Empty<char>());
								if (flag)
								{
									text3 += text;
								}
								text2 = text2.Substring(num4, text2.Length - num4).TrimStart(Array.Empty<char>());
							}
							this.m_lines.Add(text3);
							if (flag && this.m_lines.Count > this.MaxLines)
							{
								this.m_lines = this.m_lines.Take(this.MaxLines).ToList<string>();
							}
						}
					}
				}
			}
			else if (this.Ellipsis)
			{
				for (int j = 0; j < array.Length; j++)
				{
					string text4 = array[j].TrimEnd(Array.Empty<char>());
					int num7 = this.Font.FitText(MathUtils.Max(availableWidth - x, 0f), text4, 0, text4.Length, this.FontScale, this.FontSpacing.X);
					if (num7 < text4.Length)
					{
						this.m_lines.Add(text4.Substring(0, num7).TrimEnd(Array.Empty<char>()) + text);
					}
					else
					{
						this.m_lines.Add(text4);
					}
				}
			}
			else
			{
				this.m_lines.AddRange(array);
			}
			if (this.m_lines.Count > this.MaxLines)
			{
				this.m_lines = this.m_lines.Take(this.MaxLines).ToList<string>();
			}
			Vector2 zero = Vector2.Zero;
			for (int k = 0; k < this.m_lines.Count; k++)
			{
				Vector2 vector = this.Font.MeasureText(this.m_lines[k], new Vector2(this.FontScale), this.FontSpacing);
				zero.X = MathUtils.Max(zero.X, vector.X);
				if (k < this.m_lines.Count - 1)
				{
					zero.Y += (this.Font.GlyphHeight + this.Font.Spacing.Y + this.FontSpacing.Y) * this.FontScale * this.Font.Scale;
				}
				else
				{
					zero.Y += this.Font.GlyphHeight * this.FontScale * this.Font.Scale;
				}
			}
			this.m_linesSize = new Vector2?(zero);
			this.m_linesAvailableWidth = new float?(availableWidth);
			this.m_linesAvailableHeight = new float?(availableHeight);
		}

		// Token: 0x040016C5 RID: 5829
		public string m_text;

		// Token: 0x040016C6 RID: 5830
		public TextOrientation m_textOrientation;

		// Token: 0x040016C7 RID: 5831
		public BitmapFont m_font;

		// Token: 0x040016C8 RID: 5832
		public Vector2 m_fontSpacing;

		// Token: 0x040016C9 RID: 5833
		public float m_fontScale;

		// Token: 0x040016CA RID: 5834
		public int m_maxLines = int.MaxValue;

		// Token: 0x040016CB RID: 5835
		public bool m_wordWrap;

		// Token: 0x040016CC RID: 5836
		public bool m_ellipsis;

		// Token: 0x040016CD RID: 5837
		public List<string> m_lines = new List<string>();

		// Token: 0x040016CE RID: 5838
		public Vector2? m_linesSize;

		// Token: 0x040016CF RID: 5839
		public float? m_linesAvailableWidth;

		// Token: 0x040016D0 RID: 5840
		public float? m_linesAvailableHeight;

		// Token: 0x040016D6 RID: 5846
		public bool m_usedebug;
	}
}
