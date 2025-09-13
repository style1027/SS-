using System;
using System.Collections.Generic;
using System.IO;
using FluxJpeg.Core.IO;

namespace FluxJpeg.Core
{
	// Token: 0x02000063 RID: 99
	internal class HuffmanTable
	{
		// Token: 0x060003FF RID: 1023 RVA: 0x00015650 File Offset: 0x00013850
		internal HuffmanTable(JpegHuffmanTable table)
		{
			bool flag = table != null;
			if (flag)
			{
				this.huffval = table.Values;
				this.bits = table.Lengths;
				this.GenerateSizeTable();
				this.GenerateCodeTable();
				this.GenerateDecoderTables();
			}
			else
			{
				this.bitsList = new List<short[]>();
				this.bitsList.Add(JpegHuffmanTable.StdDCLuminance.Lengths);
				this.bitsList.Add(JpegHuffmanTable.StdACLuminance.Lengths);
				this.bitsList.Add(JpegHuffmanTable.StdDCChrominance.Lengths);
				this.bitsList.Add(JpegHuffmanTable.StdACChrominance.Lengths);
				this.val = new List<short[]>();
				this.val.Add(JpegHuffmanTable.StdDCLuminance.Values);
				this.val.Add(JpegHuffmanTable.StdACLuminance.Values);
				this.val.Add(JpegHuffmanTable.StdDCChrominance.Values);
				this.val.Add(JpegHuffmanTable.StdACChrominance.Values);
				this.initHuf();
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x000157CC File Offset: 0x000139CC
		private void GenerateSizeTable()
		{
			short num = 0;
			short num2 = 0;
			while ((int)num2 < this.bits.Length)
			{
				for (short num3 = 0; num3 < this.bits[(int)num2]; num3 += 1)
				{
					this.huffsize[(int)num] = num2 + 1;
					num += 1;
				}
				num2 += 1;
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00015824 File Offset: 0x00013A24
		private void GenerateCodeTable()
		{
			short num = 0;
			short num2 = this.huffsize[0];
			short num3 = 0;
			short num4 = 0;
			while ((int)num4 < this.huffsize.Length)
			{
				while (this.huffsize[(int)num] == num2)
				{
					this.huffcode[(int)num] = num3;
					num3 += 1;
					num += 1;
				}
				num3 = (short)(num3 << 1);
				num2 += 1;
				num4 += 1;
			}
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00015890 File Offset: 0x00013A90
		private void GenerateDecoderTables()
		{
			short num = 0;
			for (int i = 0; i < 16; i++)
			{
				bool flag = this.bits[i] != 0;
				if (flag)
				{
					this.valptr[i] = num;
				}
				for (int j = 0; j < (int)this.bits[i]; j++)
				{
					bool flag2 = this.huffcode[j + (int)num] < this.mincode[i] || this.mincode[i] == -1;
					if (flag2)
					{
						this.mincode[i] = this.huffcode[j + (int)num];
					}
					bool flag3 = this.huffcode[j + (int)num] > this.maxcode[i];
					if (flag3)
					{
						this.maxcode[i] = this.huffcode[j + (int)num];
					}
				}
				bool flag4 = this.mincode[i] != -1;
				if (flag4)
				{
					this.valptr[i] = this.valptr[i] - this.mincode[i];
				}
				num += this.bits[i];
			}
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0001599C File Offset: 0x00013B9C
		public static int Extend(int diff, int t)
		{
			int num = 1 << t - 1;
			bool flag = diff < num;
			if (flag)
			{
				num = (-1 << t) + 1;
				diff += num;
			}
			return diff;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x000159D0 File Offset: 0x00013BD0
		public int Decode(JPEGBinaryReader JPEGStream)
		{
			int num = 0;
			short num2;
			for (num2 = (short)JPEGStream.ReadBits(1); num2 > this.maxcode[num]; num2 |= (short)JPEGStream.ReadBits(1))
			{
				num++;
				num2 = (short)(num2 << 1);
			}
			int num3 = (int)this.huffval[(int)(num2 + this.valptr[num])];
			bool flag = num3 < 0;
			if (flag)
			{
				num3 = 256 + num3;
			}
			return num3;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00015A40 File Offset: 0x00013C40
		internal void HuffmanBlockEncoder(Stream outStream, int[] zigzag, int prec, int DCcode, int ACcode)
		{
			this.NumOfDCTables = 2;
			this.NumOfACTables = 2;
			int num2;
			int num = num2 = zigzag[0] - prec;
			bool flag = num2 < 0;
			if (flag)
			{
				num2 = -num2;
				num--;
			}
			int num3 = 0;
			while (num2 != 0)
			{
				num3++;
				num2 >>= 1;
			}
			this.bufferIt(outStream, this.DC_matrix[DCcode][num3, 0], this.DC_matrix[DCcode][num3, 1]);
			bool flag2 = num3 != 0;
			if (flag2)
			{
				this.bufferIt(outStream, num, num3);
			}
			int num4 = 0;
			for (int i = 1; i < 64; i++)
			{
				bool flag3 = (num2 = zigzag[ZigZag.ZigZagMap[i]]) == 0;
				if (flag3)
				{
					num4++;
				}
				else
				{
					while (num4 > 15)
					{
						this.bufferIt(outStream, this.AC_matrix[ACcode][240, 0], this.AC_matrix[ACcode][240, 1]);
						num4 -= 16;
					}
					num = num2;
					bool flag4 = num2 < 0;
					if (flag4)
					{
						num2 = -num2;
						num--;
					}
					num3 = 1;
					while ((num2 >>= 1) != 0)
					{
						num3++;
					}
					int num5 = (num4 << 4) + num3;
					this.bufferIt(outStream, this.AC_matrix[ACcode][num5, 0], this.AC_matrix[ACcode][num5, 1]);
					this.bufferIt(outStream, num, num3);
					num4 = 0;
				}
			}
			bool flag5 = num4 > 0;
			if (flag5)
			{
				this.bufferIt(outStream, this.AC_matrix[ACcode][0, 0], this.AC_matrix[ACcode][0, 1]);
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00015BF0 File Offset: 0x00013DF0
		private void bufferIt(Stream outStream, int code, int size)
		{
			int num2 = this.bufferPutBits;
			int num3 = code & (1 << size) - 1;
			num2 += size;
			num3 <<= 24 - num2;
			num3 |= this.bufferPutBuffer;
			while (num2 >= 8)
			{
				int num4 = num3 >> 16 & 255;
				outStream.WriteByte((byte)num4);
				bool flag = num4 == 255;
				if (flag)
				{
					outStream.WriteByte(0);
				}
				num3 <<= 8;
				num2 -= 8;
			}
			this.bufferPutBuffer = num3;
			this.bufferPutBits = num2;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00015C7C File Offset: 0x00013E7C
		public void FlushBuffer(Stream outStream)
		{
			int num = this.bufferPutBuffer;
			int num2;
			for (num2 = this.bufferPutBits; num2 >= 8; num2 -= 8)
			{
				int num3 = num >> 16 & 255;
				outStream.WriteByte((byte)num3);
				bool flag = num3 == 255;
				if (flag)
				{
					outStream.WriteByte(0);
				}
				num <<= 8;
			}
			bool flag2 = num2 > 0;
			if (flag2)
			{
				int num4 = num >> 16 & 255;
				outStream.WriteByte((byte)num4);
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00015D00 File Offset: 0x00013F00
		public void initHuf()
		{
			this.DC_matrix0 = new int[12, 2];
			this.DC_matrix1 = new int[12, 2];
			this.AC_matrix0 = new int[255, 2];
			this.AC_matrix1 = new int[255, 2];
			this.DC_matrix = new int[2][,];
			this.AC_matrix = new int[2][,];
			int[] array = new int[257];
			int[] array2 = new int[257];
			short[] lengths = JpegHuffmanTable.StdDCChrominance.Lengths;
			short[] lengths2 = JpegHuffmanTable.StdACChrominance.Lengths;
			short[] lengths3 = JpegHuffmanTable.StdDCLuminance.Lengths;
			short[] lengths4 = JpegHuffmanTable.StdACLuminance.Lengths;
			short[] values = JpegHuffmanTable.StdDCChrominance.Values;
			short[] values2 = JpegHuffmanTable.StdACChrominance.Values;
			short[] values3 = JpegHuffmanTable.StdDCLuminance.Values;
			short[] values4 = JpegHuffmanTable.StdACLuminance.Values;
			int num = 0;
			for (int i = 0; i < 16; i++)
			{
				for (int j = 1; j <= (int)lengths[i]; j++)
				{
					array[num++] = i + 1;
				}
			}
			array[num] = 0;
			int num2 = num;
			int num3 = 0;
			int num4 = array[0];
			num = 0;
			while (array[num] != 0)
			{
				while (array[num] == num4)
				{
					array2[num++] = num3;
					num3++;
				}
				num3 <<= 1;
				num4++;
			}
			for (num = 0; num < num2; num++)
			{
				this.DC_matrix1[(int)values[num], 0] = array2[num];
				this.DC_matrix1[(int)values[num], 1] = array[num];
			}
			num = 0;
			for (int k = 0; k < 16; k++)
			{
				for (int l = 1; l <= (int)lengths2[k]; l++)
				{
					array[num++] = k + 1;
				}
			}
			array[num] = 0;
			num2 = num;
			num3 = 0;
			num4 = array[0];
			num = 0;
			while (array[num] != 0)
			{
				while (array[num] == num4)
				{
					array2[num++] = num3;
					num3++;
				}
				num3 <<= 1;
				num4++;
			}
			for (num = 0; num < num2; num++)
			{
				this.AC_matrix1[(int)values2[num], 0] = array2[num];
				this.AC_matrix1[(int)values2[num], 1] = array[num];
			}
			num = 0;
			for (int m = 0; m < 16; m++)
			{
				for (int n = 1; n <= (int)lengths3[m]; n++)
				{
					array[num++] = m + 1;
				}
			}
			array[num] = 0;
			num2 = num;
			num3 = 0;
			num4 = array[0];
			num = 0;
			while (array[num] != 0)
			{
				while (array[num] == num4)
				{
					array2[num++] = num3;
					num3++;
				}
				num3 <<= 1;
				num4++;
			}
			for (num = 0; num < num2; num++)
			{
				this.DC_matrix0[(int)values3[num], 0] = array2[num];
				this.DC_matrix0[(int)values3[num], 1] = array[num];
			}
			num = 0;
			for (int i2 = 0; i2 < 16; i2++)
			{
				for (int j2 = 1; j2 <= (int)lengths4[i2]; j2++)
				{
					array[num++] = i2 + 1;
				}
			}
			array[num] = 0;
			num2 = num;
			num3 = 0;
			num4 = array[0];
			num = 0;
			while (array[num] != 0)
			{
				while (array[num] == num4)
				{
					array2[num++] = num3;
					num3++;
				}
				num3 <<= 1;
				num4++;
			}
			for (int k2 = 0; k2 < num2; k2++)
			{
				this.AC_matrix0[(int)values4[k2], 0] = array2[k2];
				this.AC_matrix0[(int)values4[k2], 1] = array[k2];
			}
			this.DC_matrix[0] = this.DC_matrix0;
			this.DC_matrix[1] = this.DC_matrix1;
			this.AC_matrix[0] = this.AC_matrix0;
			this.AC_matrix[1] = this.AC_matrix1;
		}

		// Token: 0x04000220 RID: 544
		public static int HUFFMAN_MAX_TABLES = 4;

		// Token: 0x04000221 RID: 545
		private short[] huffcode = new short[256];

		// Token: 0x04000222 RID: 546
		private short[] huffsize = new short[256];

		// Token: 0x04000223 RID: 547
		private short[] valptr = new short[16];

		// Token: 0x04000224 RID: 548
		private short[] mincode = new short[]
		{
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1
		};

		// Token: 0x04000225 RID: 549
		private short[] maxcode = new short[]
		{
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1,
			-1
		};

		// Token: 0x04000226 RID: 550
		private short[] huffval;

		// Token: 0x04000227 RID: 551
		private short[] bits;

		// Token: 0x04000228 RID: 552
		private int bufferPutBits;

		// Token: 0x04000229 RID: 553
		private int bufferPutBuffer;

		// Token: 0x0400022A RID: 554
		internal int[,] DC_matrix0;

		// Token: 0x0400022B RID: 555
		internal int[,] AC_matrix0;

		// Token: 0x0400022C RID: 556
		internal int[,] DC_matrix1;

		// Token: 0x0400022D RID: 557
		internal int[,] AC_matrix1;

		// Token: 0x0400022E RID: 558
		internal int[][,] DC_matrix;

		// Token: 0x0400022F RID: 559
		internal int[][,] AC_matrix;

		// Token: 0x04000230 RID: 560
		internal int NumOfDCTables;

		// Token: 0x04000231 RID: 561
		internal int NumOfACTables;

		// Token: 0x04000232 RID: 562
		public List<short[]> bitsList;

		// Token: 0x04000233 RID: 563
		public List<short[]> val;

		// Token: 0x04000234 RID: 564
		public static byte JPEG_DC_TABLE = 0;

		// Token: 0x04000235 RID: 565
		public static byte JPEG_AC_TABLE = 1;
	}
}
