using System;
using System.Collections.Generic;
using System.IO;

namespace Engine.Media
{
	// Token: 0x020000FD RID: 253
	public class Image
	{
		// Token: 0x060009CC RID: 2508 RVA: 0x00031858 File Offset: 0x0002FA58
		public Image(Image image)
		{
			bool flag = image == null;
			if (flag)
			{
				throw new ArgumentNullException("image");
			}
			this.Width = image.Width;
			this.Height = image.Height;
			this.Pixels = (Color[])image.Pixels.Clone();
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x000318B0 File Offset: 0x0002FAB0
		public Image(int width, int height)
		{
			bool flag = width < 0;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("width");
			}
			bool flag2 = height < 0;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("height");
			}
			this.Width = width;
			this.Height = height;
			this.Pixels = new Color[width * height];
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0003190C File Offset: 0x0002FB0C
		public Color GetPixel(int x, int y)
		{
			bool flag = x < 0 || x >= this.Width;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("x");
			}
			bool flag2 = y < 0 || y >= this.Height;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("y");
			}
			return this.Pixels[x + y * this.Width];
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0003197C File Offset: 0x0002FB7C
		public void SetPixel(int x, int y, Color color)
		{
			bool flag = x < 0 || x >= this.Width;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("x");
			}
			bool flag2 = y < 0 || y >= this.Height;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("y");
			}
			this.Pixels[x + y * this.Width] = color;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x000319E8 File Offset: 0x0002FBE8
		public static void PremultiplyAlpha(Image image)
		{
			for (int i = 0; i < image.Pixels.Length; i++)
			{
				image.Pixels[i] = Color.PremultiplyAlpha(image.Pixels[i]);
			}
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00031A2C File Offset: 0x0002FC2C
		public static IEnumerable<Image> GenerateMipmaps(Image image, int maxLevelsCount = 2147483647)
		{
			Image.<GenerateMipmaps>d__8 <GenerateMipmaps>d__ = new Image.<GenerateMipmaps>d__8(-2);
			<GenerateMipmaps>d__.<>3__image = image;
			<GenerateMipmaps>d__.<>3__maxLevelsCount = maxLevelsCount;
			return <GenerateMipmaps>d__;
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00031A44 File Offset: 0x0002FC44
		public static ImageFileFormat DetermineFileFormat(string extension)
		{
			bool flag = extension.Equals(".bmp", StringComparison.OrdinalIgnoreCase);
			ImageFileFormat result;
			if (flag)
			{
				result = ImageFileFormat.Bmp;
			}
			else
			{
				bool flag2 = extension.Equals(".png", StringComparison.OrdinalIgnoreCase);
				if (flag2)
				{
					result = ImageFileFormat.Png;
				}
				else
				{
					bool flag3 = extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase);
					if (!flag3)
					{
						throw new InvalidOperationException("Unsupported image file format.");
					}
					result = ImageFileFormat.Jpg;
				}
			}
			return result;
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00031AB0 File Offset: 0x0002FCB0
		public static ImageFileFormat DetermineFileFormat(Stream stream)
		{
			bool flag = Bmp.IsBmpStream(stream);
			ImageFileFormat result;
			if (flag)
			{
				result = ImageFileFormat.Bmp;
			}
			else
			{
				bool flag2 = Png.IsPngStream(stream);
				if (flag2)
				{
					result = ImageFileFormat.Png;
				}
				else
				{
					bool flag3 = Jpg.IsJpgStream(stream);
					if (!flag3)
					{
						throw new InvalidOperationException("Unsupported image file format.");
					}
					result = ImageFileFormat.Jpg;
				}
			}
			return result;
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00031AF8 File Offset: 0x0002FCF8
		public static Image Load(Stream stream, ImageFileFormat format)
		{
			Image result;
			switch (format)
			{
			case ImageFileFormat.Bmp:
				result = Bmp.Load(stream);
				break;
			case ImageFileFormat.Png:
				result = Png.Load(stream);
				break;
			case ImageFileFormat.Jpg:
				result = Jpg.Load(stream);
				break;
			default:
				throw new InvalidOperationException("Unsupported image file format.");
			}
			return result;
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00031B48 File Offset: 0x0002FD48
		public static Image Load(string fileName, ImageFileFormat format)
		{
			Image result;
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
			{
				result = Image.Load(stream, format);
			}
			return result;
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00031B88 File Offset: 0x0002FD88
		public static Image Load(Stream stream)
		{
			PeekStream peekStream = new PeekStream(stream, 64);
			ImageFileFormat format = Image.DetermineFileFormat(peekStream.GetInitialBytesStream());
			return Image.Load(peekStream, format);
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00031BB8 File Offset: 0x0002FDB8
		public static Image Load(string fileName)
		{
			Image result;
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
			{
				result = Image.Load(stream);
			}
			return result;
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00031BF4 File Offset: 0x0002FDF4
		public static void Save(Image image, Stream stream, ImageFileFormat format, bool saveAlpha)
		{
			switch (format)
			{
			case ImageFileFormat.Bmp:
				Bmp.Save(image, stream, (!saveAlpha) ? Bmp.Format.RGB8 : Bmp.Format.RGBA8);
				break;
			case ImageFileFormat.Png:
				Png.Save(image, stream, (!saveAlpha) ? Png.Format.RGB8 : Png.Format.RGBA8);
				break;
			case ImageFileFormat.Jpg:
				Jpg.Save(image, stream, 95);
				break;
			default:
				throw new InvalidOperationException("Unsupported image file format.");
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00031C54 File Offset: 0x0002FE54
		public static void Save(Image image, string fileName, ImageFileFormat format, bool saveAlpha)
		{
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Create))
			{
				Image.Save(image, stream, format, saveAlpha);
			}
		}

		// Token: 0x040003DA RID: 986
		public readonly int Width;

		// Token: 0x040003DB RID: 987
		public readonly int Height;

		// Token: 0x040003DC RID: 988
		public readonly Color[] Pixels;
	}
}
