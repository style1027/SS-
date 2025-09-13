using System;
using Engine.Media;

namespace Engine.Graphics
{
	// Token: 0x02000123 RID: 291
	public class FontBatch3D : BaseFontBatch
	{
		// Token: 0x06000B04 RID: 2820 RVA: 0x00037EC0 File Offset: 0x000360C0
		public FontBatch3D()
		{
			base.Font = BitmapFont.DebugFont;
			base.DepthStencilState = DepthStencilState.Default;
			base.RasterizerState = RasterizerState.CullNoneScissor;
			base.BlendState = BlendState.AlphaBlend;
			base.SamplerState = SamplerState.LinearClamp;
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x00037F11 File Offset: 0x00036111
		public void QueueText(string text, Vector3 position, Vector3 right, Vector3 down, Color color, TextAnchor anchor = TextAnchor.Default)
		{
			this.QueueText(text, position, right, down, color, anchor, Vector2.Zero);
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00037F2C File Offset: 0x0003612C
		public void QueueText(string text, Vector3 position, Vector3 right, Vector3 down, Color color, TextAnchor anchor, Vector2 spacing)
		{
			Vector2 scale = new Vector2(right.Length(), down.Length());
			Vector2 vector = base.CalculateTextOffset(text, 0, text.Length, anchor, scale, spacing);
			Vector3 vector2 = position + vector.X * Vector3.Normalize(right) + vector.Y * Vector3.Normalize(down);
			Vector3 v = vector2;
			right *= base.Font.Scale;
			down *= base.Font.Scale;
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
						bool flag = !glyph.IsBlank;
						if (flag)
						{
							Vector3 v2 = right * (glyph.TexCoord2.X - glyph.TexCoord1.X) * (float)base.Font.Texture.Width;
							Vector3 v3 = down * (glyph.TexCoord2.Y - glyph.TexCoord1.Y) * (float)base.Font.Texture.Height;
							Vector3 v4 = right * glyph.Offset.X + down * glyph.Offset.Y;
							Vector3 v5 = v + v4;
							Vector3 vector3 = v5 + v2;
							Vector3 vector4 = v5 + v3;
							Vector3 vector5 = v5 + v2 + v3;
							int count = this.TriangleVertices.Count;
							this.TriangleVertices.Count += 4;
							this.TriangleVertices.Array[count] = new VertexPositionColorTexture(new Vector3(v5.X, v5.Y, v5.Z), color, new Vector2(glyph.TexCoord1.X, glyph.TexCoord1.Y));
							this.TriangleVertices.Array[count + 1] = new VertexPositionColorTexture(new Vector3(vector3.X, vector3.Y, vector3.Z), color, new Vector2(glyph.TexCoord2.X, glyph.TexCoord1.Y));
							this.TriangleVertices.Array[count + 2] = new VertexPositionColorTexture(new Vector3(vector5.X, vector5.Y, vector5.Z), color, new Vector2(glyph.TexCoord2.X, glyph.TexCoord2.Y));
							this.TriangleVertices.Array[count + 3] = new VertexPositionColorTexture(new Vector3(vector4.X, vector4.Y, vector4.Z), color, new Vector2(glyph.TexCoord1.X, glyph.TexCoord2.Y));
							int count2 = this.TriangleIndices.Count;
							this.TriangleIndices.Count += 6;
							this.TriangleIndices.Array[count2] = (int)((ushort)count);
							this.TriangleIndices.Array[count2 + 1] = (int)((ushort)(count + 1));
							this.TriangleIndices.Array[count2 + 2] = (int)((ushort)(count + 2));
							this.TriangleIndices.Array[count2 + 3] = (int)((ushort)(count + 2));
							this.TriangleIndices.Array[count2 + 4] = (int)((ushort)(count + 3));
							this.TriangleIndices.Array[count2 + 5] = (int)((ushort)count);
						}
						v += right * (glyph.Width + base.Font.Spacing.X + spacing.X);
					}
				}
				else
				{
					num++;
					v = vector2 + (float)num * (base.Font.GlyphHeight + base.Font.Spacing.Y + spacing.Y) * down;
				}
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00038368 File Offset: 0x00036568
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
				Vector3.Transform(ref array[i].Position, ref matrix, out array[i].Position);
			}
		}
	}
}
