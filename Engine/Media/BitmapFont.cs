using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Engine.Graphics;

namespace Engine.Media
{
	// Token: 0x020000FA RID: 250
	public class BitmapFont : IDisposable
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x0002F692 File Offset: 0x0002D892
		// (set) Token: 0x060009A0 RID: 2464 RVA: 0x0002F69A File Offset: 0x0002D89A
		public Texture2D Texture { get; private set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0002F6A3 File Offset: 0x0002D8A3
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x0002F6AB File Offset: 0x0002D8AB
		public float GlyphHeight { get; private set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0002F6B4 File Offset: 0x0002D8B4
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x0002F6BC File Offset: 0x0002D8BC
		public float LineHeight { get; private set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x0002F6C5 File Offset: 0x0002D8C5
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x0002F6CD File Offset: 0x0002D8CD
		public Vector2 Spacing { get; private set; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x0002F6D6 File Offset: 0x0002D8D6
		// (set) Token: 0x060009A8 RID: 2472 RVA: 0x0002F6DE File Offset: 0x0002D8DE
		public float Scale { get; private set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x0002F6E7 File Offset: 0x0002D8E7
		// (set) Token: 0x060009AA RID: 2474 RVA: 0x0002F6EF File Offset: 0x0002D8EF
		public BitmapFont.Glyph FallbackGlyph { get; private set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x0002F6F8 File Offset: 0x0002D8F8
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x0002F700 File Offset: 0x0002D900
		public char MaxGlyphCode { get; private set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0002F70C File Offset: 0x0002D90C
		public static BitmapFont DebugFont
		{
			get
			{
				bool flag = BitmapFont.m_debugFont == null;
				if (flag)
				{
					using (Stream stream = typeof(BitmapFont).GetTypeInfo().Assembly.GetManifestResourceStream("Engine.Resources.Debugfont.png"))
					{
						using (Stream stream2 = typeof(BitmapFont).GetTypeInfo().Assembly.GetManifestResourceStream("Engine.Resources.Debugfont.lst"))
						{
							BitmapFont.m_debugFont = BitmapFont.Initialize(stream, stream2, null);
						}
					}
				}
				return BitmapFont.m_debugFont;
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0002F7C0 File Offset: 0x0002D9C0
		public static BitmapFont Initialize(Stream TextureStream, Stream GlyphsStream, Vector2? customGlyphOffset = null)
		{
			BitmapFont result;
			try
			{
				Texture2D texture = Texture2D.Load(TextureStream, false, 1);
				BitmapFont bitmapFont = new BitmapFont();
				StreamReader streamReader = new StreamReader(GlyphsStream);
				int num = int.Parse(streamReader.ReadLine());
				BitmapFont.Glyph[] array = new BitmapFont.Glyph[num];
				for (int i = 0; i < num; i++)
				{
					string line = streamReader.ReadLine();
					string[] arr = line.Split(new char[]
					{
						' ',
						'\t'
					}, StringSplitOptions.None);
					bool flag = arr.Length == 9;
					if (flag)
					{
						string[] tmp = new string[8];
						tmp[0] = " ";
						for (int j = 2; j < arr.Length; j++)
						{
							tmp[j - 1] = arr[j];
						}
						arr = tmp;
					}
					char code = char.Parse(arr[0]);
					Vector2 texCoord = new Vector2(float.Parse(arr[1]), float.Parse(arr[2]));
					Vector2 texCoord2 = new Vector2(float.Parse(arr[3]), float.Parse(arr[4]));
					Vector2 offset = new Vector2(float.Parse(arr[5]), float.Parse(arr[6]));
					bool flag2 = customGlyphOffset != null;
					if (flag2)
					{
						offset += customGlyphOffset.Value;
					}
					float width = float.Parse(arr[7]);
					array[i] = new BitmapFont.Glyph(code, texCoord, texCoord2, offset, width);
				}
				float glyphHeight = float.Parse(streamReader.ReadLine());
				string line2 = streamReader.ReadLine();
				string[] arr2 = line2.Split(new char[]
				{
					' ',
					'\t'
				}, StringSplitOptions.None);
				Vector2 spacing = new Vector2(float.Parse(arr2[0]), float.Parse(arr2[1]));
				float scale = float.Parse(streamReader.ReadLine());
				char fallbackCode = char.Parse(streamReader.ReadLine());
				bitmapFont.Initialize(texture, null, array, fallbackCode, glyphHeight, spacing, scale);
				result = bitmapFont;
			}
			catch (Exception e)
			{
				Log.Error(e.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0002F9C8 File Offset: 0x0002DBC8
		public BitmapFont(Texture2D texture, IEnumerable<BitmapFont.Glyph> glyphs, char fallbackCode, float glyphHeight, Vector2 spacing, float scale)
		{
			this.Initialize(texture, null, glyphs, fallbackCode, glyphHeight, spacing, scale);
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0002F9E4 File Offset: 0x0002DBE4
		public void Dispose()
		{
			bool flag = this.Texture != null;
			if (flag)
			{
				this.Texture.Dispose();
				this.Texture = null;
			}
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0002FA18 File Offset: 0x0002DC18
		public BitmapFont.Glyph GetGlyph(char code)
		{
			bool flag = (int)code >= this.m_glyphsByCode.Length;
			BitmapFont.Glyph result;
			if (flag)
			{
				result = this.FallbackGlyph;
			}
			else
			{
				result = this.m_glyphsByCode[(int)code];
			}
			return result;
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0002FA50 File Offset: 0x0002DC50
		public Vector2 MeasureText(string text, Vector2 scale, Vector2 spacing)
		{
			return this.MeasureText(text, 0, text.Length, scale, spacing);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0002FA74 File Offset: 0x0002DC74
		public Vector2 MeasureText(string text, int start, int length, Vector2 scale, Vector2 spacing)
		{
			scale *= this.Scale;
			spacing += this.Spacing;
			Vector2 vector = new Vector2(0f, (this.GlyphHeight + spacing.Y) * scale.Y);
			Vector2 result = vector;
			for (int i = start; i < start + length; i++)
			{
				char c = text[i];
				char c2 = c;
				char c3 = c2;
				if (c3 != '\n')
				{
					if (c3 != '\r')
					{
						BitmapFont.Glyph glyph = this.GetGlyph(c);
						vector.X += (glyph.Width + spacing.X) * scale.X;
						bool flag = vector.X > result.X;
						if (flag)
						{
							result.X = vector.X;
						}
					}
				}
				else
				{
					vector.X = 0f;
					vector.Y += (this.GlyphHeight + spacing.Y) * scale.Y;
					bool flag2 = vector.Y > result.Y;
					if (flag2)
					{
						result.Y = vector.Y;
					}
				}
			}
			return result;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0002FBB0 File Offset: 0x0002DDB0
		public int FitText(float width, string text, float scale, float spacing)
		{
			return this.FitText(width, text, 0, text.Length, scale, spacing);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0002FBD4 File Offset: 0x0002DDD4
		public int FitText(float width, string text, int start, int length, float scale, float spacing)
		{
			scale *= this.Scale;
			spacing += this.Spacing.X;
			float num = 0f;
			for (int i = start; i < start + length; i++)
			{
				char c = text[i];
				char c2 = c;
				char c3 = c2;
				if (c3 != '\n')
				{
					if (c3 != '\r')
					{
						BitmapFont.Glyph glyph = this.GetGlyph(c);
						num += (glyph.Width + spacing) * scale;
						bool flag = num > width;
						if (flag)
						{
							return i - start;
						}
					}
				}
				else
				{
					num = 0f;
				}
			}
			return length;
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0002FC74 File Offset: 0x0002DE74
		public float CalculateCharacterPosition(string text, int characterIndex, Vector2 scale, Vector2 spacing)
		{
			characterIndex = MathUtils.Clamp(characterIndex, 0, text.Length);
			return this.MeasureText(text, 0, characterIndex, scale, spacing).X;
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0002FCA8 File Offset: 0x0002DEA8
		public static BitmapFont Load(Image image, char firstCode, char fallbackCode, Vector2 spacing, float scale, Vector2 offset, int mipLevelsCount = 1, bool premultiplyAlpha = true)
		{
			return BitmapFont.InternalLoad(image, firstCode, fallbackCode, spacing, scale, offset, mipLevelsCount, premultiplyAlpha, true);
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0002FCCC File Offset: 0x0002DECC
		public static BitmapFont Load(Stream stream, char firstCode, char fallbackCode, Vector2 spacing, float scale, Vector2 offset, int mipLevelsCount = 1, bool premultiplyAlpha = true)
		{
			return BitmapFont.Load(Image.Load(stream), firstCode, fallbackCode, spacing, scale, offset, mipLevelsCount, premultiplyAlpha);
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0002FCF4 File Offset: 0x0002DEF4
		public static BitmapFont Load(string fileName, char firstCode, char fallbackCode, Vector2 spacing, float scale, Vector2 offset, int mipLevelsCount = 1, bool premultiplyAlpha = true)
		{
			BitmapFont result;
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
			{
				result = BitmapFont.Load(stream, firstCode, fallbackCode, spacing, scale, offset, mipLevelsCount, premultiplyAlpha);
			}
			return result;
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0002FD3C File Offset: 0x0002DF3C
		static BitmapFont()
		{
			Display.DeviceReset += delegate()
			{
				bool flag = BitmapFont.m_debugFont != null;
				if (flag)
				{
					using (Stream stream = typeof(BitmapFont).GetTypeInfo().Assembly.GetManifestResourceStream("Engine.Resources.Debugfont.png"))
					{
						using (Stream stream2 = typeof(BitmapFont).GetTypeInfo().Assembly.GetManifestResourceStream("Engine.Resources.Debugfont.lst"))
						{
							BitmapFont.m_debugFont = BitmapFont.Initialize(stream, stream2, null);
						}
					}
				}
			};
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0002FD55 File Offset: 0x0002DF55
		internal BitmapFont()
		{
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0002FD60 File Offset: 0x0002DF60
		internal static BitmapFont InternalLoad(Image image, char firstCode, char fallbackCode, Vector2 spacing, float scale, Vector2 offset, int mipLevelsCount, bool premultiplyAlpha, bool createTexture)
		{
			List<Rectangle> list = new List<Rectangle>(BitmapFont.FindGlyphs(image));
			List<Rectangle> list2 = new List<Rectangle>(from r in list
			select BitmapFont.CropGlyph(image, r));
			bool flag = list.Count == 0;
			if (flag)
			{
				throw new InvalidOperationException("No glyphs found in BitmapFont image.");
			}
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			int num3 = int.MaxValue;
			int num4 = int.MaxValue;
			for (int i = 0; i < list2.Count; i++)
			{
				bool flag2 = list2[i].Width > 0 && list2[i].Height > 0;
				if (flag2)
				{
					num = Math.Min(num, list2[i].Left - list[i].Left);
					num2 = Math.Min(num2, list2[i].Top - list[i].Top);
					num3 = Math.Min(num3, list[i].Right - list2[i].Right);
					num4 = Math.Min(num4, list[i].Bottom - list2[i].Bottom);
				}
			}
			int num5 = (int)firstCode;
			float num6 = 0f;
			List<BitmapFont.Glyph> list3 = new List<BitmapFont.Glyph>();
			for (int j = 0; j < list2.Count; j++)
			{
				bool flag3 = list2[j].Width > 0 && list2[j].Height > 0;
				Vector2 texCoord;
				Vector2 texCoord2;
				Vector2 offset2;
				if (flag3)
				{
					texCoord = new Vector2(((float)list2[j].Left - 0.5f) / (float)image.Width, ((float)list2[j].Top - 0.5f) / (float)image.Height);
					texCoord2 = new Vector2(((float)list2[j].Right + 0.5f) / (float)image.Width, ((float)list2[j].Bottom + 0.5f) / (float)image.Height);
					offset2 = new Vector2((float)(list2[j].Left - list[j].Left - num) - 0.5f, (float)(list2[j].Top - list[j].Top - num2) - 0.5f);
				}
				else
				{
					texCoord = Vector2.Zero;
					texCoord2 = Vector2.Zero;
					offset2 = Vector2.Zero;
				}
				offset2 += offset;
				float width = (float)(list[j].Width - num - num3);
				num6 = MathUtils.Max(num6, (float)(list[j].Height - num2 - num4));
				list3.Add(new BitmapFont.Glyph((char)num5, texCoord, texCoord2, offset2, width));
				num5++;
			}
			Image image2 = new Image(image.Width, image.Height);
			for (int k = 0; k < image.Pixels.Length; k++)
			{
				image2.Pixels[k] = ((image.Pixels[k] == Color.Magenta) ? Color.Transparent : image.Pixels[k]);
			}
			if (premultiplyAlpha)
			{
				Image.PremultiplyAlpha(image2);
			}
			Texture2D texture = createTexture ? Texture2D.Load(image2, mipLevelsCount) : null;
			Image image3 = createTexture ? null : image2;
			BitmapFont bitmapFont = new BitmapFont();
			bitmapFont.Initialize(texture, image3, list3, fallbackCode, num6, spacing, scale);
			return bitmapFont;
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00030164 File Offset: 0x0002E364
		internal void Initialize(Texture2D texture, Image image, IEnumerable<BitmapFont.Glyph> glyphs, char fallbackCode, float glyphHeight, Vector2 spacing, float scale)
		{
			this.Dispose();
			this.Texture = texture;
			this.m_image = image;
			this.GlyphHeight = glyphHeight;
			this.LineHeight = glyphHeight + spacing.Y;
			this.Spacing = spacing;
			this.Scale = scale;
			this.FallbackGlyph = glyphs.First((BitmapFont.Glyph g) => g.Code == fallbackCode);
			this.MaxGlyphCode = glyphs.Max((BitmapFont.Glyph g) => g.Code);
			this.m_glyphsByCode = new BitmapFont.Glyph[(int)(this.MaxGlyphCode + '\u0001')];
			for (int i = 0; i < this.m_glyphsByCode.Length; i++)
			{
				this.m_glyphsByCode[i] = this.FallbackGlyph;
			}
			foreach (BitmapFont.Glyph glyph in glyphs)
			{
				this.m_glyphsByCode[(int)glyph.Code] = glyph;
			}
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x0003028C File Offset: 0x0002E48C
		private static IEnumerable<Rectangle> FindGlyphs(Image image)
		{
			BitmapFont.<FindGlyphs>d__50 <FindGlyphs>d__ = new BitmapFont.<FindGlyphs>d__50(-2);
			<FindGlyphs>d__.<>3__image = image;
			return <FindGlyphs>d__;
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0003029C File Offset: 0x0002E49C
		private static Rectangle CropGlyph(Image image, Rectangle rectangle)
		{
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			int num3 = int.MinValue;
			int num4 = int.MinValue;
			for (int i = rectangle.Left; i < rectangle.Left + rectangle.Width; i++)
			{
				for (int j = rectangle.Top; j < rectangle.Top + rectangle.Height; j++)
				{
					bool flag = image.GetPixel(i, j).A > 0;
					if (flag)
					{
						num = MathUtils.Min(num, i);
						num2 = MathUtils.Min(num2, j);
						num3 = MathUtils.Max(num3, i);
						num4 = MathUtils.Max(num4, j);
					}
				}
			}
			bool flag2 = num == int.MaxValue;
			Rectangle result;
			if (flag2)
			{
				result = new Rectangle(rectangle.Left, rectangle.Top, 0, 0);
			}
			else
			{
				result = new Rectangle(num, num2, num3 - num + 1, num4 - num2 + 1);
			}
			return result;
		}

		// Token: 0x040003D0 RID: 976
		private static BitmapFont m_debugFont;

		// Token: 0x040003D1 RID: 977
		internal BitmapFont.Glyph[] m_glyphsByCode;

		// Token: 0x040003D2 RID: 978
		internal Image m_image;

		// Token: 0x0200018F RID: 399
		public class Glyph
		{
			// Token: 0x06000D7D RID: 3453 RVA: 0x00041C48 File Offset: 0x0003FE48
			public Glyph(char code, Vector2 texCoord1, Vector2 texCoord2, Vector2 offset, float width)
			{
				this.Code = code;
				this.IsBlank = (texCoord1 == texCoord2);
				this.TexCoord1 = texCoord1;
				this.TexCoord2 = texCoord2;
				this.Offset = offset;
				this.Width = width;
			}

			// Token: 0x040006BC RID: 1724
			public readonly char Code;

			// Token: 0x040006BD RID: 1725
			public readonly bool IsBlank;

			// Token: 0x040006BE RID: 1726
			public readonly Vector2 TexCoord1;

			// Token: 0x040006BF RID: 1727
			public readonly Vector2 TexCoord2;

			// Token: 0x040006C0 RID: 1728
			public readonly Vector2 Offset;

			// Token: 0x040006C1 RID: 1729
			public readonly float Width;
		}
	}
}
