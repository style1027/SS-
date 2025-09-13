using System;
using System.Diagnostics;
using System.IO;
using FluxJpeg.Core.IO;

namespace FluxJpeg.Core.Encoder
{
	// Token: 0x0200007A RID: 122
	internal class JpegEncoder
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600046B RID: 1131 RVA: 0x000182D8 File Offset: 0x000164D8
		// (remove) Token: 0x0600046C RID: 1132 RVA: 0x00018310 File Offset: 0x00016510
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<JpegEncodeProgressChangedArgs> EncodeProgressChanged;

		// Token: 0x0600046D RID: 1133 RVA: 0x00018345 File Offset: 0x00016545
		public JpegEncoder(Image image, int quality, Stream outStream) : this(new DecodedJpeg(image), quality, outStream)
		{
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00018358 File Offset: 0x00016558
		public JpegEncoder(DecodedJpeg decodedJpeg, int quality, Stream outStream)
		{
			this._input = decodedJpeg;
			this._input.Image.ChangeColorSpace(ColorSpace.YCbCr);
			this._quality = quality;
			this._height = this._input.Image.Height;
			this._width = this._input.Image.Width;
			this._outStream = outStream;
			this._dct = new DCT(this._quality);
			this._huf = new HuffmanTable(null);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x000183E0 File Offset: 0x000165E0
		public void Encode()
		{
			this._progress = new JpegEncodeProgressChangedArgs();
			this.WriteHeaders();
			this.CompressTo(this._outStream);
			this.WriteMarker(new byte[]
			{
				byte.MaxValue,
				217
			});
			this._progress.EncodeProgress = 1.0;
			bool flag = this.EncodeProgressChanged != null;
			if (flag)
			{
				this.EncodeProgressChanged(this, this._progress);
			}
			this._outStream.Flush();
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001846C File Offset: 0x0001666C
		internal void WriteHeaders()
		{
			byte[] data = new byte[]
			{
				byte.MaxValue,
				216
			};
			this.WriteMarker(data);
			bool flag2 = !this._input.HasJFIF;
			if (flag2)
			{
				byte[] data2 = new byte[]
				{
					byte.MaxValue,
					224,
					0,
					16,
					74,
					70,
					73,
					70,
					0,
					1,
					0,
					0,
					0,
					1,
					0,
					1,
					0,
					0
				};
				this.WriteArray(data2);
			}
			FluxJpeg.Core.IO.BinaryWriter binaryWriter = new FluxJpeg.Core.IO.BinaryWriter(this._outStream);
			bool flag = false;
			foreach (JpegHeader metaHeader in this._input.MetaHeaders)
			{
				binaryWriter.Write(byte.MaxValue);
				binaryWriter.Write(metaHeader.Marker);
				bool flag3 = metaHeader.Marker == 224;
				if (flag3)
				{
					flag = true;
					byte[] bytes = BitConverter.GetBytes((short)this._input.Image.DensityX);
					byte[] bytes2 = BitConverter.GetBytes((short)this._input.Image.DensityY);
					Array.Reverse(bytes);
					Array.Reverse(bytes2);
					bytes.CopyTo(metaHeader.Data, 8);
					bytes2.CopyTo(metaHeader.Data, 10);
				}
				binaryWriter.Write((short)(metaHeader.Data.Length + 2));
				binaryWriter.Write(metaHeader.Data);
			}
			bool flag4 = !flag;
			if (flag4)
			{
				flag = true;
				binaryWriter.Write(byte.MaxValue);
				binaryWriter.Write(224);
				binaryWriter.Write(16);
				binaryWriter.Write(74);
				binaryWriter.Write(70);
				binaryWriter.Write(73);
				binaryWriter.Write(70);
				binaryWriter.Write(0);
				binaryWriter.Write(1);
				binaryWriter.Write(1);
				binaryWriter.Write(1);
				binaryWriter.Write((short)this._input.Image.DensityX);
				binaryWriter.Write((short)this._input.Image.DensityY);
				binaryWriter.Write(0);
				binaryWriter.Write(0);
			}
			byte[] array = new byte[134];
			array[0] = byte.MaxValue;
			array[1] = 219;
			array[2] = 0;
			array[3] = 132;
			int num = 4;
			for (int i = 0; i < 2; i++)
			{
				array[num++] = (byte)i;
				int[] array2 = this._dct.quantum[i];
				for (int j = 0; j < 64; j++)
				{
					array[num++] = (byte)array2[ZigZag.ZigZagMap[j]];
				}
			}
			this.WriteArray(array);
			byte[] array9 = new byte[]
			{
				byte.MaxValue,
				192,
				0,
				17,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0
			};
			array9[4] = (byte)this._input.Precision;
			array9[5] = (byte)(this._input.Image.Height >> 8 & 255);
			array9[6] = (byte)(this._input.Image.Height & 255);
			array9[7] = (byte)(this._input.Image.Width >> 8 & 255);
			array9[8] = (byte)(this._input.Image.Width & 255);
			array9[9] = (byte)this._input.Image.ComponentCount;
			byte[] array3 = array9;
			int num2 = 10;
			for (int k = 0; k < (int)array3[9]; k++)
			{
				array3[num2++] = (byte)JpegEncoder.CompID[k];
				array3[num2++] = (byte)((this._input.HsampFactor[k] << 4) + this._input.VsampFactor[k]);
				array3[num2++] = (byte)JpegEncoder.QtableNumber[k];
			}
			this.WriteArray(array3);
			num2 = 4;
			int num3 = 4;
			byte[] array4 = new byte[17];
			byte[] array10 = new byte[4];
			array10[0] = byte.MaxValue;
			array10[1] = 196;
			byte[] array5 = array10;
			for (int l = 0; l < 4; l++)
			{
				int num4 = 0;
				int num5;
				switch (l)
				{
				case 0:
					num5 = 0;
					break;
				case 1:
					num5 = 16;
					break;
				case 2:
					num5 = 1;
					break;
				default:
					num5 = 17;
					break;
				}
				byte b = (byte)num5;
				array4[num2++ - num3] = b;
				for (int m = 0; m < 16; m++)
				{
					int num6 = (int)this._huf.bitsList[l][m];
					array4[num2++ - num3] = (byte)num6;
					num4 += num6;
				}
				int num7 = num2;
				byte[] array6 = new byte[num4];
				for (int n = 0; n < num4; n++)
				{
					array6[num2++ - num7] = (byte)this._huf.val[l][n];
				}
				byte[] array7 = new byte[num2];
				Array.Copy(array5, 0, array7, 0, num3);
				Array.Copy(array4, 0, array7, num3, 17);
				Array.Copy(array6, 0, array7, num3 + 17, num4);
				array5 = array7;
				num3 = num2;
			}
			array5[2] = (byte)(num2 - 2 >> 8 & 255);
			array5[3] = (byte)(num2 - 2 & 255);
			this.WriteArray(array5);
			byte[] array11 = new byte[]
			{
				byte.MaxValue,
				218,
				0,
				12,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0
			};
			array11[4] = (byte)this._input.Image.ComponentCount;
			byte[] array8 = array11;
			num2 = 5;
			for (int i2 = 0; i2 < (int)array8[4]; i2++)
			{
				array8[num2++] = (byte)JpegEncoder.CompID[i2];
				array8[num2++] = (byte)((JpegEncoder.DCtableNumber[i2] << 4) + JpegEncoder.ACtableNumber[i2]);
			}
			array8[num2++] = 0;
			array8[num2++] = 63;
			array8[num2++] = 0;
			this.WriteArray(array8);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00018A70 File Offset: 0x00016C70
		internal void CompressTo(Stream outStream)
		{
			float[,] array2 = new float[8, 8];
			float[,] array3 = new float[8, 8];
			int[] array4 = new int[64];
			int[] array5 = new int[this._input.Image.ComponentCount];
			int num7 = (this._width % 8 != 0) ? ((int)(Math.Floor((double)this._width / 8.0) + 1.0) * 8) : this._width;
			int num8 = (this._height % 8 != 0) ? ((int)(Math.Floor((double)this._height / 8.0) + 1.0) * 8) : this._height;
			for (int i = 0; i < this._input.Image.ComponentCount; i++)
			{
				num7 = Math.Min(num7, this._input.BlockWidth[i]);
				num8 = Math.Min(num8, this._input.BlockHeight[i]);
			}
			for (int num9 = 0; num9 < num8; num9++)
			{
				this._progress.EncodeProgress = (double)num9 / (double)num8;
				bool flag = this.EncodeProgressChanged != null;
				if (flag)
				{
					this.EncodeProgressChanged(this, this._progress);
				}
				for (int num10 = 0; num10 < num7; num10++)
				{
					int num11 = num10 * 8;
					int num12 = num9 * 8;
					for (int j = 0; j < this._input.Image.ComponentCount; j++)
					{
						byte[,] array6 = this._input.Image.Raster[j];
						for (int num13 = 0; num13 < this._input.VsampFactor[j]; num13++)
						{
							for (int num14 = 0; num14 < this._input.HsampFactor[j]; num14++)
							{
								int num15 = num14 * 8;
								int num16 = num13 * 8;
								for (int num17 = 0; num17 < 8; num17++)
								{
									int num18 = num12 + num16 + num17;
									bool flag2 = num18 >= this._height;
									if (flag2)
									{
										break;
									}
									for (int num19 = 0; num19 < 8; num19++)
									{
										int num20 = num11 + num15 + num19;
										bool flag3 = num20 >= this._width;
										if (flag3)
										{
											break;
										}
										array2[num17, num19] = (float)array6[num20, num18];
									}
								}
								array3 = this._dct.FastFDCT(array2);
								array4 = this._dct.QuantizeBlock(array3, JpegEncoder.QtableNumber[j]);
								this._huf.HuffmanBlockEncoder(outStream, array4, array5[j], JpegEncoder.DCtableNumber[j], JpegEncoder.ACtableNumber[j]);
								array5[j] = array4[0];
							}
						}
					}
				}
			}
			this._huf.FlushBuffer(outStream);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00018D80 File Offset: 0x00016F80
		private void WriteMarker(byte[] data)
		{
			this._outStream.Write(data, 0, 2);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00018D94 File Offset: 0x00016F94
		private void WriteArray(byte[] data)
		{
			int count = ((int)(data[2] & byte.MaxValue) << 8) + (int)(data[3] & byte.MaxValue) + 2;
			this._outStream.Write(data, 0, count);
		}

		// Token: 0x0400029D RID: 669
		private JpegEncodeProgressChangedArgs _progress;

		// Token: 0x0400029E RID: 670
		private DecodedJpeg _input;

		// Token: 0x0400029F RID: 671
		private Stream _outStream;

		// Token: 0x040002A0 RID: 672
		private HuffmanTable _huf;

		// Token: 0x040002A1 RID: 673
		private DCT _dct;

		// Token: 0x040002A2 RID: 674
		private int _height;

		// Token: 0x040002A3 RID: 675
		private int _width;

		// Token: 0x040002A4 RID: 676
		private int _quality;

		// Token: 0x040002A5 RID: 677
		private const int Ss = 0;

		// Token: 0x040002A6 RID: 678
		private const int Se = 63;

		// Token: 0x040002A7 RID: 679
		private const int Ah = 0;

		// Token: 0x040002A8 RID: 680
		private const int Al = 0;

		// Token: 0x040002A9 RID: 681
		private static readonly int[] CompID = new int[]
		{
			1,
			2,
			3
		};

		// Token: 0x040002AA RID: 682
		private static readonly int[] QtableNumber = new int[]
		{
			0,
			1,
			1
		};

		// Token: 0x040002AB RID: 683
		private static readonly int[] DCtableNumber = new int[]
		{
			0,
			1,
			1
		};

		// Token: 0x040002AC RID: 684
		private static readonly int[] ACtableNumber = new int[]
		{
			0,
			1,
			1
		};
	}
}
