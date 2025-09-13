using System;
using System.IO;
using Hjg.Pngcs;
using Hjg.Pngcs.Chunks;

namespace Engine.Media
{
	// Token: 0x02000108 RID: 264
	public static class Png
	{
		// Token: 0x060009FA RID: 2554 RVA: 0x00032550 File Offset: 0x00030750
		public static bool IsPngStream(Stream stream)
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
			int num4 = stream.ReadByte();
			int num5 = stream.ReadByte();
			int num6 = stream.ReadByte();
			int num7 = stream.ReadByte();
			int num8 = stream.ReadByte();
			stream.Position = position;
			bool flag2 = num == 137 && num2 == 80 && num3 == 78 && num4 == 71 && num5 == 13 && num6 == 10 && num7 == 26;
			return flag2 && num8 == 10;
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00032608 File Offset: 0x00030808
		public static Png.PngInfo GetInfo(Stream stream)
		{
			bool flag = stream == null;
			if (flag)
			{
				throw new ArgumentNullException("stream");
			}
			PngReader pngReader = new PngReader(stream);
			pngReader.ShouldCloseStream = false;
			pngReader.End();
			Png.PngInfo result = default(Png.PngInfo);
			result.Width = pngReader.ImgInfo.Cols;
			result.Height = pngReader.ImgInfo.Rows;
			bool flag2 = pngReader.ImgInfo.BitDepth == 8 && pngReader.ImgInfo.Channels == 4;
			if (flag2)
			{
				result.Format = Png.Format.RGBA8;
			}
			else
			{
				bool flag3 = pngReader.ImgInfo.BitDepth == 8 && pngReader.ImgInfo.Channels == 3;
				if (flag3)
				{
					result.Format = Png.Format.RGB8;
				}
				else
				{
					bool flag4 = pngReader.ImgInfo.BitDepth == 8 && pngReader.ImgInfo.Channels == 2 && pngReader.ImgInfo.Greyscale;
					if (flag4)
					{
						result.Format = Png.Format.LA8;
					}
					else
					{
						bool flag5 = pngReader.ImgInfo.BitDepth == 8 && pngReader.ImgInfo.Channels == 1 && pngReader.ImgInfo.Greyscale;
						if (flag5)
						{
							result.Format = Png.Format.L8;
						}
						else
						{
							bool flag6 = pngReader.ImgInfo.BitDepth != 8 || pngReader.ImgInfo.Channels != 1 || !pngReader.ImgInfo.Indexed;
							if (flag6)
							{
								throw new InvalidOperationException("Unsupported PNG pixel format.");
							}
							result.Format = Png.Format.Indexed;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x000327A0 File Offset: 0x000309A0
		public static Image Load(Stream stream)
		{
			bool flag = stream == null;
			if (flag)
			{
				throw new ArgumentNullException("stream");
			}
			PngReader pngReader = new PngReader(stream);
			pngReader.ShouldCloseStream = false;
			pngReader.ChunkLoadBehaviour = ChunkLoadBehaviour.LOAD_CHUNK_NEVER;
			pngReader.MaxTotalBytesRead = long.MaxValue;
			ImageLines imageLines = pngReader.ReadRowsByte();
			pngReader.End();
			bool flag2 = imageLines.ImgInfo.BitDepth == 8 && imageLines.ImgInfo.Channels == 4;
			Image result;
			if (flag2)
			{
				Image image = new Image(pngReader.ImgInfo.Cols, pngReader.ImgInfo.Rows);
				int i = 0;
				int num = 0;
				while (i < image.Height)
				{
					byte[] array = imageLines.ScanlinesB[i];
					int j = 0;
					int num2 = 0;
					while (j < image.Width)
					{
						byte r = array[num2++];
						byte g = array[num2++];
						byte b = array[num2++];
						byte a = array[num2++];
						image.Pixels[num++] = new Color(r, g, b, a);
						j++;
					}
					i++;
				}
				result = image;
			}
			else
			{
				bool flag3 = imageLines.ImgInfo.BitDepth == 8 && imageLines.ImgInfo.Channels == 3;
				if (flag3)
				{
					Image image2 = new Image(pngReader.ImgInfo.Cols, pngReader.ImgInfo.Rows);
					int k = 0;
					int num3 = 0;
					while (k < image2.Height)
					{
						byte[] array2 = imageLines.ScanlinesB[k];
						int l = 0;
						int num4 = 0;
						while (l < image2.Width)
						{
							byte r2 = array2[num4++];
							byte g2 = array2[num4++];
							byte b2 = array2[num4++];
							image2.Pixels[num3++] = new Color(r2, g2, b2);
							l++;
						}
						k++;
					}
					result = image2;
				}
				else
				{
					bool flag4 = imageLines.ImgInfo.BitDepth == 8 && imageLines.ImgInfo.Channels == 2 && imageLines.ImgInfo.Greyscale;
					if (flag4)
					{
						Image image3 = new Image(pngReader.ImgInfo.Cols, pngReader.ImgInfo.Rows);
						int m = 0;
						int num5 = 0;
						while (m < image3.Height)
						{
							byte[] array3 = imageLines.ScanlinesB[m];
							int n = 0;
							int num6 = 0;
							while (n < image3.Width)
							{
								byte b3 = array3[num6++];
								byte a2 = array3[num6++];
								image3.Pixels[num5++] = new Color(b3, b3, b3, a2);
								n++;
							}
							m++;
						}
						result = image3;
					}
					else
					{
						bool flag5 = imageLines.ImgInfo.BitDepth == 8 && imageLines.ImgInfo.Channels == 1 && imageLines.ImgInfo.Greyscale;
						if (flag5)
						{
							Image image4 = new Image(pngReader.ImgInfo.Cols, pngReader.ImgInfo.Rows);
							int num7 = 0;
							int num8 = 0;
							while (num7 < image4.Height)
							{
								byte[] array4 = imageLines.ScanlinesB[num7];
								int num9 = 0;
								int num10 = 0;
								while (num9 < image4.Width)
								{
									byte b4 = array4[num10++];
									image4.Pixels[num8++] = new Color(b4, b4, b4);
									num9++;
								}
								num7++;
							}
							result = image4;
						}
						else
						{
							bool flag6 = imageLines.ImgInfo.BitDepth == 8 && imageLines.ImgInfo.Channels == 1 && imageLines.ImgInfo.Indexed;
							if (!flag6)
							{
								throw new InvalidOperationException("Unsupported PNG pixel format.");
							}
							PngChunkPLTE pngChunkPLTE = (PngChunkPLTE)pngReader.GetChunksList().GetById1("PLTE");
							bool flag7 = pngChunkPLTE == null;
							if (flag7)
							{
								throw new InvalidOperationException("PLTE chunk not found in indexed PNG.");
							}
							Image image5 = new Image(pngReader.ImgInfo.Cols, pngReader.ImgInfo.Rows);
							int num11 = 0;
							int num12 = 0;
							while (num11 < image5.Height)
							{
								byte[] array5 = imageLines.ScanlinesB[num11];
								int num13 = 0;
								int num14 = 0;
								while (num13 < image5.Width)
								{
									byte n2 = array5[num14++];
									int entry = pngChunkPLTE.GetEntry((int)n2);
									image5.Pixels[num12++] = new Color(entry >> 16 & 255, entry >> 8 & 255, entry & 255);
									num13++;
								}
								num11++;
							}
							result = image5;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00032CAC File Offset: 0x00030EAC
		public static void Save(Image image, Stream stream, Png.Format format)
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
			switch (format)
			{
			case Png.Format.RGBA8:
			{
				ImageInfo imgInfo3 = new ImageInfo(image.Width, image.Height, 8, true, false, false);
				PngWriter pngWriter3 = new PngWriter(stream, imgInfo3);
				pngWriter3.ShouldCloseStream = false;
				byte[] array3 = new byte[4 * image.Width];
				int i = 0;
				int num5 = 0;
				while (i < image.Height)
				{
					int j = 0;
					int num6 = 0;
					while (j < image.Width)
					{
						Color color3 = image.Pixels[num5++];
						array3[num6++] = color3.R;
						array3[num6++] = color3.G;
						array3[num6++] = color3.B;
						array3[num6++] = color3.A;
						j++;
					}
					pngWriter3.WriteRowByte(array3, i);
					i++;
				}
				pngWriter3.End();
				break;
			}
			case Png.Format.RGB8:
			{
				ImageInfo imgInfo4 = new ImageInfo(image.Width, image.Height, 8, false, false, false);
				PngWriter pngWriter4 = new PngWriter(stream, imgInfo4);
				pngWriter4.ShouldCloseStream = false;
				byte[] array4 = new byte[3 * image.Width];
				int k = 0;
				int num7 = 0;
				while (k < image.Height)
				{
					int l = 0;
					int num8 = 0;
					while (l < image.Width)
					{
						Color color4 = image.Pixels[num7++];
						array4[num8++] = color4.R;
						array4[num8++] = color4.G;
						array4[num8++] = color4.B;
						l++;
					}
					pngWriter4.WriteRowByte(array4, k);
					k++;
				}
				pngWriter4.End();
				break;
			}
			case Png.Format.L8:
			{
				ImageInfo imgInfo5 = new ImageInfo(image.Width, image.Height, 8, false, true, false);
				PngWriter pngWriter5 = new PngWriter(stream, imgInfo5);
				pngWriter5.ShouldCloseStream = false;
				byte[] array5 = new byte[image.Width];
				int m = 0;
				int num9 = 0;
				while (m < image.Height)
				{
					int n = 0;
					int num10 = 0;
					while (n < image.Width)
					{
						Color color5 = image.Pixels[num9++];
						array5[num10++] = (color5.R + color5.G + color5.B) / 3;
						n++;
					}
					pngWriter5.WriteRowByte(array5, m);
					m++;
				}
				pngWriter5.End();
				break;
			}
			case Png.Format.LA8:
			{
				ImageInfo imgInfo6 = new ImageInfo(image.Width, image.Height, 8, true, true, false);
				PngWriter pngWriter6 = new PngWriter(stream, imgInfo6);
				pngWriter6.ShouldCloseStream = false;
				byte[] array6 = new byte[2 * image.Width];
				int num11 = 0;
				int num12 = 0;
				while (num11 < image.Height)
				{
					int num13 = 0;
					int num14 = 0;
					while (num13 < image.Width)
					{
						Color color6 = image.Pixels[num12++];
						array6[num14++] = (color6.R + color6.G + color6.B) / 3;
						array6[num14++] = color6.A;
						num13++;
					}
					pngWriter6.WriteRowByte(array6, num11);
					num11++;
				}
				pngWriter6.End();
				break;
			}
			default:
				throw new InvalidOperationException("Unsupported PNG pixel format.");
			}
		}

		// Token: 0x020001AB RID: 427
		public enum Format
		{
			// Token: 0x04000743 RID: 1859
			RGBA8,
			// Token: 0x04000744 RID: 1860
			RGB8,
			// Token: 0x04000745 RID: 1861
			L8,
			// Token: 0x04000746 RID: 1862
			LA8,
			// Token: 0x04000747 RID: 1863
			Indexed
		}

		// Token: 0x020001AC RID: 428
		public struct PngInfo
		{
			// Token: 0x04000748 RID: 1864
			public int Width;

			// Token: 0x04000749 RID: 1865
			public int Height;

			// Token: 0x0400074A RID: 1866
			public Png.Format Format;
		}
	}
}
