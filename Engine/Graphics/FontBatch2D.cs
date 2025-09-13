using System;
using Engine.Media;

namespace Engine.Graphics
{
	// Token: 0x02000122 RID: 290
	public class FontBatch2D : BaseFontBatch
	{
		// Token: 0x06000AFE RID: 2814 RVA: 0x000377B0 File Offset: 0x000359B0
		public FontBatch2D()
		{
			base.Font = BitmapFont.DebugFont;
			base.DepthStencilState = DepthStencilState.None;
			base.RasterizerState = RasterizerState.CullNoneScissor;
			base.BlendState = BlendState.AlphaBlend;
			base.SamplerState = SamplerState.LinearClamp;
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x00037804 File Offset: 0x00035A04
		public void QueueBatch(FontBatch2D batch, Matrix? matrix = null, Color? color = null)
		{
			int count = this.TriangleVertices.Count;
			this.TriangleVertices.AddRange(batch.TriangleVertices);
			for (int i = 0; i < batch.TriangleIndices.Count; i++)
			{
				this.TriangleIndices.Add((int)((ushort)(batch.TriangleIndices[i] + count)));
			}
			bool flag = matrix != null && matrix != Matrix.Identity;
			if (flag)
			{
				this.TransformTriangles(matrix.Value, count, -1);
			}
			bool flag2 = color != null && color != Color.White;
			if (flag2)
			{
				base.TransformTrianglesColors(color.Value, count, -1);
			}
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x000378F8 File Offset: 0x00035AF8
		public void QueueText(string text, Vector2 position, float depth, Color color, TextAnchor anchor = TextAnchor.Default)
		{
			this.QueueText(text, position, depth, color, anchor, Vector2.One, Vector2.Zero, 0f);
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x00037924 File Offset: 0x00035B24
		public void QueueText(string text, Vector2 position, float depth, Color color, TextAnchor anchor, Vector2 scale, Vector2 spacing, float angle = 0f)
		{
			bool flag = angle != 0f;
			Vector2 v;
			Vector2 v2;
			Vector2 vector3;
			if (flag)
			{
				Vector2 vector = new Vector2(MathUtils.Cos(angle), MathUtils.Sin(angle));
				v = vector;
				v2 = new Vector2(0f - vector.Y, vector.X);
				Vector2 vector2 = base.CalculateTextOffset(text, 0, text.Length, anchor, scale, spacing);
				Vector2 v3 = v * vector2.X + v2 * vector2.Y;
				v *= scale.X * base.Font.Scale;
				v2 *= scale.Y * base.Font.Scale;
				vector3 = position + v3;
			}
			else
			{
				v = new Vector2(scale.X * base.Font.Scale, 0f);
				v2 = new Vector2(0f, scale.Y * base.Font.Scale);
				vector3 = position + base.CalculateTextOffset(text, 0, text.Length, anchor, scale, spacing);
			}
			spacing += base.Font.Spacing;
			vector3 += 0.5f * (v * spacing.X + v2 * spacing.Y);
			bool flag2 = (anchor & TextAnchor.DisableSnapToPixels) == TextAnchor.Default;
			if (flag2)
			{
				vector3 = Vector2.Round(vector3);
			}
			Vector2 v4 = vector3;
			int num = 0;
			foreach (char c in text)
			{
				char c2 = c;
				char c3 = c2;
				if (c3 != '\n')
				{
					if (c3 != '\r')
					{
						BitmapFont.Glyph glyph = base.Font.GetGlyph(c);
						bool flag3 = !glyph.IsBlank;
						if (flag3)
						{
							Vector2 v5 = v * (glyph.TexCoord2.X - glyph.TexCoord1.X) * (float)base.Font.Texture.Width;
							Vector2 v6 = v2 * (glyph.TexCoord2.Y - glyph.TexCoord1.Y) * (float)base.Font.Texture.Height;
							Vector2 v7 = v * glyph.Offset.X + v2 * glyph.Offset.Y;
							Vector2 v8 = v4 + v7;
							Vector2 vector4 = v8 + v5;
							Vector2 vector5 = v8 + v6;
							Vector2 vector6 = v8 + v5 + v6;
							int count = this.TriangleVertices.Count;
							this.TriangleVertices.Count += 4;
							this.TriangleVertices.Array[count] = new VertexPositionColorTexture(new Vector3(v8.X, v8.Y, depth), color, new Vector2(glyph.TexCoord1.X, glyph.TexCoord1.Y));
							this.TriangleVertices.Array[count + 1] = new VertexPositionColorTexture(new Vector3(vector4.X, vector4.Y, depth), color, new Vector2(glyph.TexCoord2.X, glyph.TexCoord1.Y));
							this.TriangleVertices.Array[count + 2] = new VertexPositionColorTexture(new Vector3(vector6.X, vector6.Y, depth), color, new Vector2(glyph.TexCoord2.X, glyph.TexCoord2.Y));
							this.TriangleVertices.Array[count + 3] = new VertexPositionColorTexture(new Vector3(vector5.X, vector5.Y, depth), color, new Vector2(glyph.TexCoord1.X, glyph.TexCoord2.Y));
							int count2 = this.TriangleIndices.Count;
							this.TriangleIndices.Count += 6;
							this.TriangleIndices.Array[count2] = (int)((ushort)count);
							this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
							this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
							this.TriangleIndices.Array[count2 + 3] = (int)((ushort)(count + 2));
							this.TriangleIndices.Array[count2 + 4] = (int)((ushort)(count + 3));
							this.TriangleIndices.Array[count2 + 5] = (int)((ushort)count);
						}
						v4 += v * (glyph.Width + spacing.X);
					}
				}
				else
				{
					num++;
					v4 = vector3 + (float)num * (base.Font.GlyphHeight + spacing.Y) * v2;
				}
			}
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00037E1C File Offset: 0x0003601C
		public new void TransformTriangles(Matrix matrix, int start = 0, int end = -1)
		{
			VertexPositionColorTexture[] array = this.TriangleVertices.Array;
			bool flag = end < 0;
			if (flag)
			{
				end = this.TriangleVertices.Count;
			}
			for (int i = start; i < end; i++)
			{
				Vector2 v = array[i].Position.XY;
				Vector2.Transform(ref v, ref matrix, out v);
				array[i].Position.X = v.X;
				array[i].Position.Y = v.Y;
			}
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00037EAD File Offset: 0x000360AD
		public void Flush(bool clearAfterFlush = true)
		{
			base.Flush(PrimitivesRenderer2D.ViewportMatrix(), clearAfterFlush);
		}
	}
}
