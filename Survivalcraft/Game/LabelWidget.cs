using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;
using Engine.Media;

namespace Game
{
	// Token: 0x020003E4 RID: 996
	public class LabelWidget : Widget
	{
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x0012DB6B File Offset: 0x0012BD6B
		// (set) Token: 0x0600215E RID: 8542 RVA: 0x0012DB73 File Offset: 0x0012BD73
		public Vector2 Size { get; set; } = new Vector2(-1f);

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x0600215F RID: 8543 RVA: 0x0012DB7C File Offset: 0x0012BD7C
		// (set) Token: 0x06002160 RID: 8544 RVA: 0x0012DB84 File Offset: 0x0012BD84
		public string Text
		{
			get
			{
				return this.m_text;
			}
			set
			{
				if (this.m_text != value && value != null)
				{
					if (value.StartsWith("[") && value.EndsWith("]"))
					{
						string[] xp = value.Substring(1, value.Length - 2).Split(new char[]
						{
							':'
						});
						this.m_text = ((xp.Length > 1) ? LanguageControl.GetContentWidgets(xp[0], xp[1]) : value);
					}
					else
					{
						this.m_text = LanguageControl.Get(new string[]
						{
							"Usual",
							value
						});
					}
					this.m_linesSize = null;
				}
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x0012DC24 File Offset: 0x0012BE24
		// (set) Token: 0x06002162 RID: 8546 RVA: 0x0012DC2C File Offset: 0x0012BE2C
		public TextAnchor TextAnchor { get; set; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x0012DC35 File Offset: 0x0012BE35
		// (set) Token: 0x06002164 RID: 8548 RVA: 0x0012DC3D File Offset: 0x0012BE3D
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

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x0012DC5B File Offset: 0x0012BE5B
		// (set) Token: 0x06002166 RID: 8550 RVA: 0x0012DC63 File Offset: 0x0012BE63
		public BitmapFont Font
		{
			get
			{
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

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x0012DC81 File Offset: 0x0012BE81
		// (set) Token: 0x06002168 RID: 8552 RVA: 0x0012DC89 File Offset: 0x0012BE89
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

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x0012DCA7 File Offset: 0x0012BEA7
		// (set) Token: 0x0600216A RID: 8554 RVA: 0x0012DCAF File Offset: 0x0012BEAF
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

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600216B RID: 8555 RVA: 0x0012DCD2 File Offset: 0x0012BED2
		// (set) Token: 0x0600216C RID: 8556 RVA: 0x0012DCDA File Offset: 0x0012BEDA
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

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x0012DCF8 File Offset: 0x0012BEF8
		// (set) Token: 0x0600216E RID: 8558 RVA: 0x0012DD00 File Offset: 0x0012BF00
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

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600216F RID: 8559 RVA: 0x0012DD1E File Offset: 0x0012BF1E
		// (set) Token: 0x06002170 RID: 8560 RVA: 0x0012DD26 File Offset: 0x0012BF26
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

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x0012DD44 File Offset: 0x0012BF44
		// (set) Token: 0x06002172 RID: 8562 RVA: 0x0012DD4C File Offset: 0x0012BF4C
		public Color Color { get; set; }

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06002173 RID: 8563 RVA: 0x0012DD55 File Offset: 0x0012BF55
		// (set) Token: 0x06002174 RID: 8564 RVA: 0x0012DD5D File Offset: 0x0012BF5D
		public bool DropShadow { get; set; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06002175 RID: 8565 RVA: 0x0012DD66 File Offset: 0x0012BF66
		// (set) Token: 0x06002176 RID: 8566 RVA: 0x0012DD6E File Offset: 0x0012BF6E
		public bool TextureLinearFilter { get; set; }

		// Token: 0x06002177 RID: 8567 RVA: 0x0012DD78 File Offset: 0x0012BF78
		public LabelWidget()
		{
			this.IsHitTestVisible = false;
			this.Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null);
			this.Text = string.Empty;
			this.FontScale = 1f;
			this.Color = Color.White;
			this.TextureLinearFilter = true;
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x0012DDF4 File Offset: 0x0012BFF4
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
							fontBatch2D.QueueText(line, vector + this.Margin + 1f * new Vector2(this.FontScale), 0f, new Color(0, 0, 0, color.A), anchor, new Vector2(this.FontScale), this.FontSpacing, angle);
						}
						fontBatch2D.QueueText(line, vector + this.Margin, 0f, color, anchor, new Vector2(this.FontScale), this.FontSpacing, angle);
					}
					num += num4;
				}
				fontBatch2D.TransformTriangles(base.GlobalTransform, count, -1);
			}
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x0012E144 File Offset: 0x0012C344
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

		// Token: 0x0600217A RID: 8570 RVA: 0x0012E280 File Offset: 0x0012C480
		public float CalculateLineHeight()
		{
			return (this.Font.GlyphHeight + this.Font.Spacing.Y + this.FontSpacing.Y) * this.FontScale * this.Font.Scale;
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x0012E2C0 File Offset: 0x0012C4C0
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
			string[] array = (this.Text ?? string.Empty).Split(new char[]
			{
				'\n'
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

		// Token: 0x04001724 RID: 5924
		public static BitmapFont BitmapFont;

		// Token: 0x04001725 RID: 5925
		public string m_text;

		// Token: 0x04001726 RID: 5926
		public TextOrientation m_textOrientation;

		// Token: 0x04001727 RID: 5927
		public BitmapFont m_font;

		// Token: 0x04001728 RID: 5928
		public Vector2 m_fontSpacing;

		// Token: 0x04001729 RID: 5929
		public float m_fontScale;

		// Token: 0x0400172A RID: 5930
		public int m_maxLines = int.MaxValue;

		// Token: 0x0400172B RID: 5931
		public bool m_wordWrap;

		// Token: 0x0400172C RID: 5932
		public bool m_ellipsis;

		// Token: 0x0400172D RID: 5933
		public List<string> m_lines = new List<string>();

		// Token: 0x0400172E RID: 5934
		public Vector2? m_linesSize;

		// Token: 0x0400172F RID: 5935
		public float? m_linesAvailableWidth;

		// Token: 0x04001730 RID: 5936
		public float? m_linesAvailableHeight;
	}
}
