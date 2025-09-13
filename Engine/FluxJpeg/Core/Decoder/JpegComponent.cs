using System;
using System.Collections.Generic;
using FluxJpeg.Core.IO;

namespace FluxJpeg.Core.Decoder
{
	// Token: 0x0200007C RID: 124
	internal class JpegComponent
	{
		// Token: 0x170000B6 RID: 182
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00018E28 File Offset: 0x00017028
		public int[] QuantizationTable
		{
			set
			{
				this.quantizationTable = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00018E32 File Offset: 0x00017032
		public int BlockCount
		{
			get
			{
				return this.scanData.Count;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x00018E3F File Offset: 0x0001703F
		private int factorUpV
		{
			get
			{
				return this.parent.MaxV / (int)this.factorV;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00018E53 File Offset: 0x00017053
		private int factorUpH
		{
			get
			{
				return this.parent.MaxH / (int)this.factorH;
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00018E68 File Offset: 0x00017068
		public JpegComponent(JpegScan parentScan, byte id, byte factorHorizontal, byte factorVertical, byte quantizationID, byte colorMode)
		{
			this.parent = parentScan;
			bool flag = colorMode == JPEGFrame.JPEG_COLOR_YCbCr;
			if (flag)
			{
				bool flag2 = id == 1;
				if (flag2)
				{
					this.ACTable = new HuffmanTable(JpegHuffmanTable.StdACLuminance);
					this.DCTable = new HuffmanTable(JpegHuffmanTable.StdDCLuminance);
				}
				else
				{
					this.ACTable = new HuffmanTable(JpegHuffmanTable.StdACChrominance);
					this.DCTable = new HuffmanTable(JpegHuffmanTable.StdACLuminance);
				}
			}
			this.component_id = id;
			this.factorH = factorHorizontal;
			this.factorV = factorVertical;
			this.quant_id = quantizationID;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00018F20 File Offset: 0x00017120
		public void padMCU(int index, int length)
		{
			this.scanMCUs = new float[(int)this.factorH, (int)this.factorV][];
			for (int i = 0; i < length; i++)
			{
				bool flag = this.scanData.Count >= index + length;
				if (!flag)
				{
					for (int j = 0; j < (int)this.factorH; j++)
					{
						for (int k = 0; k < (int)this.factorV; k++)
						{
							this.scanMCUs[j, k] = (float[])this.scanData[index - 1][j, k].Clone();
						}
					}
					this.scanData.Add(this.scanMCUs);
				}
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00018FE9 File Offset: 0x000171E9
		public void resetInterval()
		{
			this.previousDC = 0f;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00018FF8 File Offset: 0x000171F8
		public void quantizeData()
		{
			for (int i = 0; i < this.scanData.Count; i++)
			{
				for (int j = 0; j < (int)this.factorV; j++)
				{
					for (int k = 0; k < (int)this.factorH; k++)
					{
						float[] array = this.scanData[i][k, j];
						for (int l = 0; l < this.quantizationTable.Length; l++)
						{
							array[l] *= (float)this.quantizationTable[l];
						}
					}
				}
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x000190A5 File Offset: 0x000172A5
		public void setDCTable(JpegHuffmanTable table)
		{
			this.DCTable = new HuffmanTable(table);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x000190B4 File Offset: 0x000172B4
		public void setACTable(JpegHuffmanTable table)
		{
			this.ACTable = new HuffmanTable(table);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x000190C4 File Offset: 0x000172C4
		public void idctData()
		{
			float[] array = new float[64];
			for (int i = 0; i < this.scanData.Count; i++)
			{
				for (int j = 0; j < (int)this.factorV; j++)
				{
					for (int k = 0; k < (int)this.factorH; k++)
					{
						ZigZag.UnZigZag(this.scanData[i][k, j], array);
						this.scanDecoded.Add(this._dct.FastIDCT(array));
					}
				}
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001915C File Offset: 0x0001735C
		public void scaleByFactors(BlockUpsamplingMode mode)
		{
			int factorUpV = this.factorUpV;
			int factorUpH = this.factorUpH;
			bool flag = factorUpV == 1 && factorUpH == 1;
			if (!flag)
			{
				for (int i = 0; i < this.scanDecoded.Count; i++)
				{
					byte[,] array = this.scanDecoded[i];
					int length = array.GetLength(0);
					int length2 = array.GetLength(1);
					int num = length * factorUpV;
					int num2 = length2 * factorUpH;
					byte[,] array2 = new byte[num, num2];
					if (mode != BlockUpsamplingMode.BoxFilter)
					{
						if (mode != BlockUpsamplingMode.Interpolate)
						{
							throw new ArgumentException("Upsampling mode not supported.");
						}
						for (int j = 0; j < num2; j++)
						{
							for (int k = 0; k < num; k++)
							{
								int num3 = 0;
								for (int l = 0; l < factorUpH; l++)
								{
									int num4 = (j + l) / factorUpH;
									bool flag2 = num4 >= length2;
									if (flag2)
									{
										num4 = length2 - 1;
									}
									for (int m = 0; m < factorUpV; m++)
									{
										int num5 = (k + m) / factorUpV;
										bool flag3 = num5 >= length;
										if (flag3)
										{
											num5 = length - 1;
										}
										num3 += (int)array[num5, num4];
									}
								}
								array2[k, j] = (byte)(num3 / (factorUpH * factorUpV));
							}
						}
					}
					else
					{
						for (int n = 0; n < num2; n++)
						{
							int num6 = n / factorUpH;
							for (int num7 = 0; num7 < num; num7++)
							{
								int num8 = num7 / factorUpV;
								array2[num7, n] = array[num8, num6];
							}
						}
					}
					this.scanDecoded[i] = array2;
				}
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0001934C File Offset: 0x0001754C
		public void writeBlock(byte[][,] raster, byte[,] data, int compIndex, int x, int y)
		{
			int length = raster[0].GetLength(0);
			int length2 = raster[0].GetLength(1);
			byte[,] array = raster[compIndex];
			int num = data.GetLength(0);
			bool flag = y + num > length2;
			if (flag)
			{
				num = length2 - y;
			}
			int num2 = data.GetLength(1);
			bool flag2 = x + num2 > length;
			if (flag2)
			{
				num2 = length - x;
			}
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num2; j++)
				{
					array[x + j, y + i] = data[i, j];
				}
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x000193F8 File Offset: 0x000175F8
		public void writeDataScaled(byte[][,] raster, int componentIndex, BlockUpsamplingMode mode)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int length = raster[0].GetLength(0);
			while (num5 < this.scanDecoded.Count)
			{
				int num6 = 0;
				int num7 = 0;
				bool flag = num >= length;
				if (flag)
				{
					num = 0;
					num2 += num4;
				}
				for (int i = 0; i < (int)this.factorV; i++)
				{
					num6 = 0;
					for (int j = 0; j < (int)this.factorH; j++)
					{
						byte[,] array = this.scanDecoded[num5++];
						this.writeBlockScaled(raster, array, componentIndex, num, num2, mode);
						num6 += array.GetLength(1) * this.factorUpH;
						num += array.GetLength(1) * this.factorUpH;
						num7 = array.GetLength(0) * this.factorUpV;
					}
					num2 += num7;
					num -= num6;
					num3 += num7;
				}
				num2 -= num3;
				num4 = num3;
				num3 = 0;
				num += num6;
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00019510 File Offset: 0x00017710
		private void writeBlockScaled(byte[][,] raster, byte[,] blockdata, int compIndex, int x, int y, BlockUpsamplingMode mode)
		{
			int length = raster[0].GetLength(0);
			int length2 = raster[0].GetLength(1);
			int factorUpV = this.factorUpV;
			int factorUpH = this.factorUpH;
			int length3 = blockdata.GetLength(0);
			int length4 = blockdata.GetLength(1);
			int num = length3 * factorUpV;
			int num2 = length4 * factorUpH;
			byte[,] array = raster[compIndex];
			int num3 = num;
			bool flag = y + num3 > length2;
			if (flag)
			{
				num3 = length2 - y;
			}
			int num4 = num2;
			bool flag2 = x + num4 > length;
			if (flag2)
			{
				num4 = length - x;
			}
			bool flag3 = mode == BlockUpsamplingMode.BoxFilter;
			if (flag3)
			{
				bool flag4 = factorUpV == 1 && factorUpH == 1;
				if (flag4)
				{
					for (int i = 0; i < num4; i++)
					{
						for (int j = 0; j < num3; j++)
						{
							array[i + x, y + j] = blockdata[j, i];
						}
					}
				}
				else
				{
					bool flag5 = factorUpH == 2 && factorUpV == 2 && num4 == num2 && num3 == num;
					if (flag5)
					{
						for (int k = 0; k < length4; k++)
						{
							int num5 = k * 2 + x;
							for (int l = 0; l < length3; l++)
							{
								byte b = blockdata[l, k];
								int num6 = l * 2 + y;
								array[num5, num6] = b;
								array[num5, num6 + 1] = b;
								array[num5 + 1, num6] = b;
								array[num5 + 1, num6 + 1] = b;
							}
						}
					}
					else
					{
						for (int m = 0; m < num4; m++)
						{
							int num7 = m / factorUpH;
							for (int n = 0; n < num3; n++)
							{
								int num8 = n / factorUpV;
								array[m + x, y + n] = blockdata[num8, num7];
							}
						}
					}
				}
				return;
			}
			throw new ArgumentException("Upsampling mode not supported.");
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00019724 File Offset: 0x00017924
		public void DecodeBaseline(JPEGBinaryReader stream, float[] dest)
		{
			float num = this.decode_dc_coefficient(stream);
			this.decode_ac_coefficients(stream, dest);
			dest[0] = num;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00019748 File Offset: 0x00017948
		public void DecodeDCFirst(JPEGBinaryReader stream, float[] dest)
		{
			int num = this.DCTable.Decode(stream);
			num = HuffmanTable.Extend(stream.ReadBits(num), num);
			num = (int)this.previousDC + num;
			this.previousDC = (float)num;
			dest[0] = (float)(num << this.successiveLow);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00019794 File Offset: 0x00017994
		public void DecodeACFirst(JPEGBinaryReader stream, float[] zz)
		{
			bool flag = stream.eob_run > 0;
			if (flag)
			{
				stream.eob_run--;
			}
			else
			{
				int num = this.spectralStart;
				int num3;
				for (;;)
				{
					bool flag2 = num > this.spectralEnd;
					if (flag2)
					{
						break;
					}
					int num2 = this.ACTable.Decode(stream);
					num3 = num2 >> 4;
					num2 &= 15;
					bool flag3 = num2 != 0;
					if (flag3)
					{
						num += num3;
						num3 = stream.ReadBits(num2);
						num2 = HuffmanTable.Extend(num3, num2);
						zz[num] = (float)(num2 << this.successiveLow);
					}
					else
					{
						bool flag4 = num3 != 15;
						if (flag4)
						{
							goto Block_4;
						}
						num += 15;
					}
					num++;
				}
				return;
				Block_4:
				stream.eob_run = 1 << num3;
				bool flag5 = num3 != 0;
				if (flag5)
				{
					stream.eob_run += stream.ReadBits(num3);
				}
				stream.eob_run--;
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00019888 File Offset: 0x00017A88
		public void DecodeDCRefine(JPEGBinaryReader stream, float[] dest)
		{
			bool flag = stream.ReadBits(1) == 1;
			if (flag)
			{
				dest[0] = (float)((int)dest[0] | 1 << this.successiveLow);
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x000198BC File Offset: 0x00017ABC
		public void DecodeACRefine(JPEGBinaryReader stream, float[] dest)
		{
			int num = 1 << this.successiveLow;
			int num2 = -1 << this.successiveLow;
			int i = this.spectralStart;
			bool flag = stream.eob_run == 0;
			if (flag)
			{
				while (i <= this.spectralEnd)
				{
					int num3 = this.ACTable.Decode(stream);
					int num4 = num3 >> 4;
					num3 &= 15;
					bool flag2 = num3 != 0;
					if (flag2)
					{
						bool flag3 = num3 != 1;
						if (flag3)
						{
							throw new Exception("Decode Error");
						}
						num3 = ((stream.ReadBits(1) != 1) ? num2 : num);
					}
					else
					{
						bool flag4 = num4 != 15;
						if (flag4)
						{
							stream.eob_run = 1 << num4;
							bool flag5 = num4 > 0;
							if (flag5)
							{
								stream.eob_run += stream.ReadBits(num4);
							}
							break;
						}
					}
					do
					{
						bool flag6 = dest[i] != 0f;
						if (flag6)
						{
							bool flag7 = stream.ReadBits(1) == 1 && ((int)dest[i] & num) == 0;
							if (flag7)
							{
								bool flag8 = dest[i] >= 0f;
								if (flag8)
								{
									dest[i] += (float)num;
								}
								else
								{
									dest[i] += (float)num2;
								}
							}
						}
						else
						{
							bool flag9 = --num4 < 0;
							if (flag9)
							{
								break;
							}
						}
						i++;
					}
					while (i <= this.spectralEnd);
					IL_165:
					bool flag10 = num3 != 0 && i < 64;
					if (flag10)
					{
						dest[i] = (float)num3;
					}
					i++;
					continue;
					goto IL_165;
				}
			}
			bool flag11 = stream.eob_run <= 0;
			if (!flag11)
			{
				while (i <= this.spectralEnd)
				{
					bool flag12 = dest[i] != 0f && stream.ReadBits(1) == 1 && ((int)dest[i] & num) == 0;
					if (flag12)
					{
						bool flag13 = dest[i] >= 0f;
						if (flag13)
						{
							dest[i] += (float)num;
						}
						else
						{
							dest[i] += (float)num2;
						}
					}
					i++;
				}
				stream.eob_run--;
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00019B00 File Offset: 0x00017D00
		public void SetBlock(int idx)
		{
			bool flag = this.scanData.Count < idx;
			if (flag)
			{
				throw new Exception("Invalid block ID.");
			}
			bool flag2 = this.scanData.Count == idx;
			if (flag2)
			{
				this.scanMCUs = new float[(int)this.factorH, (int)this.factorV][];
				for (int i = 0; i < (int)this.factorH; i++)
				{
					for (int j = 0; j < (int)this.factorV; j++)
					{
						this.scanMCUs[i, j] = new float[64];
					}
				}
				this.scanData.Add(this.scanMCUs);
			}
			else
			{
				this.scanMCUs = this.scanData[idx];
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00019BC5 File Offset: 0x00017DC5
		public void DecodeMCU(JPEGBinaryReader jpegReader, int i, int j)
		{
			this.Decode(jpegReader, this.scanMCUs[i, j]);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00019BE4 File Offset: 0x00017DE4
		public float decode_dc_coefficient(JPEGBinaryReader JPEGStream)
		{
			int num = this.DCTable.Decode(JPEGStream);
			float num2 = (float)JPEGStream.ReadBits(num);
			num2 = (float)HuffmanTable.Extend((int)num2, num);
			return this.previousDC += num2;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00019C28 File Offset: 0x00017E28
		internal void decode_ac_coefficients(JPEGBinaryReader JPEGStream, float[] zz)
		{
			for (int num = 1; num < 64; num++)
			{
				int num2 = this.ACTable.Decode(JPEGStream);
				int num3 = num2 >> 4;
				num2 &= 15;
				bool flag = num2 != 0;
				if (flag)
				{
					num += num3;
					num3 = JPEGStream.ReadBits(num2);
					num2 = HuffmanTable.Extend(num3, num2);
					zz[num] = (float)num2;
				}
				else
				{
					bool flag2 = num3 != 15;
					if (flag2)
					{
						break;
					}
					num += 15;
				}
			}
		}

		// Token: 0x040002B1 RID: 689
		public byte factorH;

		// Token: 0x040002B2 RID: 690
		public byte factorV;

		// Token: 0x040002B3 RID: 691
		public byte component_id;

		// Token: 0x040002B4 RID: 692
		public byte quant_id;

		// Token: 0x040002B5 RID: 693
		public int width;

		// Token: 0x040002B6 RID: 694
		public int height;

		// Token: 0x040002B7 RID: 695
		public HuffmanTable ACTable;

		// Token: 0x040002B8 RID: 696
		public HuffmanTable DCTable;

		// Token: 0x040002B9 RID: 697
		private int[] quantizationTable;

		// Token: 0x040002BA RID: 698
		public float previousDC;

		// Token: 0x040002BB RID: 699
		private JpegScan parent;

		// Token: 0x040002BC RID: 700
		private float[,][] scanMCUs;

		// Token: 0x040002BD RID: 701
		private List<float[,][]> scanData = new List<float[,][]>();

		// Token: 0x040002BE RID: 702
		private List<byte[,]> scanDecoded = new List<byte[,]>();

		// Token: 0x040002BF RID: 703
		public int spectralStart;

		// Token: 0x040002C0 RID: 704
		public int spectralEnd;

		// Token: 0x040002C1 RID: 705
		public int successiveLow;

		// Token: 0x040002C2 RID: 706
		private DCT _dct = new DCT();

		// Token: 0x040002C3 RID: 707
		public JpegComponent.DecodeFunction Decode;

		// Token: 0x02000171 RID: 369
		// (Invoke) Token: 0x06000D22 RID: 3362
		internal delegate void DecodeFunction(JPEGBinaryReader jpegReader, float[] zigzagMCU);
	}
}
