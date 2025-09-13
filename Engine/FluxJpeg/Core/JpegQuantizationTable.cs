using System;

namespace FluxJpeg.Core
{
	// Token: 0x02000069 RID: 105
	internal class JpegQuantizationTable
	{
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00016A88 File Offset: 0x00014C88
		public int[] Table
		{
			get
			{
				return this.table;
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00016A90 File Offset: 0x00014C90
		public JpegQuantizationTable(int[] table) : this(JpegQuantizationTable.checkTable(table), true)
		{
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00016AA1 File Offset: 0x00014CA1
		private JpegQuantizationTable(int[] table, bool copy)
		{
			this.table = (copy ? ((int[])table.Clone()) : table);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00016AC4 File Offset: 0x00014CC4
		private static int[] checkTable(int[] table)
		{
			bool flag = table == null || table.Length != 64;
			if (flag)
			{
				throw new ArgumentException("Invalid JPEG quantization table");
			}
			return table;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00016AF8 File Offset: 0x00014CF8
		public JpegQuantizationTable getScaledInstance(float scaleFactor, bool forceBaseline)
		{
			int[] array = (int[])this.table.Clone();
			int num = forceBaseline ? 255 : 32767;
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (int)Math.Round((double)(scaleFactor * (float)array[i]));
				bool flag = array[i] < 1;
				if (flag)
				{
					array[i] = 1;
				}
				else
				{
					bool flag2 = array[i] > num;
					if (flag2)
					{
						array[i] = num;
					}
				}
			}
			return new JpegQuantizationTable(array, false);
		}

		// Token: 0x0400027E RID: 638
		private int[] table;

		// Token: 0x0400027F RID: 639
		public static JpegQuantizationTable K1Luminance = new JpegQuantizationTable(new int[]
		{
			16,
			11,
			10,
			16,
			24,
			40,
			51,
			61,
			12,
			12,
			14,
			19,
			26,
			58,
			60,
			55,
			14,
			13,
			16,
			24,
			40,
			57,
			69,
			56,
			14,
			17,
			22,
			29,
			51,
			87,
			80,
			62,
			18,
			22,
			37,
			56,
			68,
			109,
			103,
			77,
			24,
			35,
			55,
			64,
			81,
			104,
			113,
			92,
			49,
			64,
			78,
			87,
			103,
			121,
			120,
			101,
			72,
			92,
			95,
			98,
			112,
			100,
			103,
			99
		}, false);

		// Token: 0x04000280 RID: 640
		public static JpegQuantizationTable K1Div2Luminance = JpegQuantizationTable.K1Luminance.getScaledInstance(0.5f, true);

		// Token: 0x04000281 RID: 641
		public static JpegQuantizationTable K2Chrominance = new JpegQuantizationTable(new int[]
		{
			17,
			18,
			24,
			47,
			99,
			99,
			99,
			99,
			18,
			21,
			26,
			66,
			99,
			99,
			99,
			99,
			24,
			26,
			56,
			99,
			99,
			99,
			99,
			99,
			47,
			66,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99,
			99
		}, false);

		// Token: 0x04000282 RID: 642
		public static JpegQuantizationTable K2Div2Chrominance = JpegQuantizationTable.K2Chrominance.getScaledInstance(0.5f, true);
	}
}
