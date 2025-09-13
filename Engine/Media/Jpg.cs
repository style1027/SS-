using System;
using System.IO;
using FluxJpeg.Core;
using FluxJpeg.Core.Decoder;
using FluxJpeg.Core.Encoder;

namespace Engine.Media
{
	// Token: 0x020000FF RID: 255
	public static class Jpg
	{
		// Token: 0x060009DA RID: 2522 RVA: 0x00031C94 File Offset: 0x0002FE94
		public static bool IsJpgStream(Stream stream)
		{
			bool flag = stream == null;
			if (flag)
			{
				throw new ArgumentNullException("stream");
			}
			long position = stream.Position;
			int num = stream.ReadByte();
			int num2 = stream.ReadByte();
			int num3 = stream.ReadByte();
			stream.Position = position;
			bool flag2 = num == 255 && num2 == 216;
			return flag2 && num3 == 255;
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00031D0C File Offset: 0x0002FF0C
		public static Image Load(Stream stream)
		{
			bool flag = stream == null;
			if (flag)
			{
				throw new ArgumentNullException("stream");
			}
			DecodedJpeg decodedJpeg = new JpegDecoder(stream).Decode();
			int width = decodedJpeg.Image.Width;
			int height = decodedJpeg.Image.Height;
			byte[][,] raster = decodedJpeg.Image.Raster;
			Image image = new Image(width, height);
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					image.Pixels[j + i * width] = new Color(raster[0][j, i], raster[1][j, i], raster[2][j, i]);
				}
			}
			return image;
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00031DE0 File Offset: 0x0002FFE0
		public static void Save(Image image, Stream stream, int quality)
		{
			bool flag = image == null;
			if (flag)
			{
				throw new ArgumentNullException("image");
			}
			bool flag2 = stream == null;
			if (flag2)
			{
				throw new ArgumentNullException("stream");
			}
			bool flag3 = quality < 0 || quality > 100;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("quality");
			}
			int width = image.Width;
			int height = image.Height;
			Color[] pixels = image.Pixels;
			byte[][,] array = new byte[][,]
			{
				new byte[width, height],
				new byte[width, height],
				new byte[width, height]
			};
			byte[,] array2 = array[0];
			byte[,] array3 = array[1];
			byte[,] array4 = array[2];
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					Color color = pixels[j + i * width];
					array2[j, i] = color.R;
					array3[j, i] = color.G;
					array4[j, i] = color.B;
				}
			}
			new JpegEncoder(new Image(new ColorModel
			{
				colorspace = ColorSpace.RGB,
				Opaque = true
			}, array), quality, stream).Encode();
		}
	}
}
