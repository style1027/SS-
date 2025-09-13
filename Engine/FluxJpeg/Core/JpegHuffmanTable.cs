using System;
using System.Linq;

namespace FluxJpeg.Core
{
	// Token: 0x02000067 RID: 103
	internal class JpegHuffmanTable
	{
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x000167F5 File Offset: 0x000149F5
		public short[] Lengths
		{
			get
			{
				return this.lengths;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x000167FD File Offset: 0x000149FD
		public short[] Values
		{
			get
			{
				return this.values;
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00016805 File Offset: 0x00014A05
		public JpegHuffmanTable(short[] lengths, short[] values) : this(JpegHuffmanTable.checkLengths(lengths), JpegHuffmanTable.checkValues(values, lengths), true)
		{
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001681D File Offset: 0x00014A1D
		private JpegHuffmanTable(short[] lengths, short[] values, bool copy)
		{
			this.lengths = (copy ? ((short[])lengths.Clone()) : lengths);
			this.values = (copy ? ((short[])values.Clone()) : values);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00016858 File Offset: 0x00014A58
		private static short[] checkLengths(short[] lengths)
		{
			bool flag = lengths == null || lengths.Length > 16;
			if (flag)
			{
				throw new ArgumentException("Length array is null or too long.");
			}
			bool flag2 = lengths.Any((short x) => x < 0);
			if (flag2)
			{
				throw new ArgumentException("Negative values cannot appear in the length array.");
			}
			for (int i = 0; i < lengths.Length; i++)
			{
				bool flag3 = (int)lengths[i] > (1 << i + 1) - 1;
				if (flag3)
				{
					throw new ArgumentException("Invalid number of codes for code length " + (i + 1).ToString());
				}
			}
			return lengths;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00016908 File Offset: 0x00014B08
		private static short[] checkValues(short[] values, short[] lengths)
		{
			bool flag = values == null || values.Length > 256;
			if (flag)
			{
				throw new ArgumentException("Values array is null or too long.");
			}
			bool flag2 = values.Any((short x) => x < 0);
			if (flag2)
			{
				throw new ArgumentException("Negative values cannot appear in the values array.");
			}
			bool flag3 = values.Length != lengths.Sum((short x) => (int)x);
			if (flag3)
			{
				throw new ArgumentException("Number of values does not match code length sum.");
			}
			return values;
		}

		// Token: 0x04000242 RID: 578
		private short[] lengths;

		// Token: 0x04000243 RID: 579
		private short[] values;

		// Token: 0x04000244 RID: 580
		public static JpegHuffmanTable StdACChrominance = new JpegHuffmanTable(new short[]
		{
			0,
			2,
			1,
			2,
			4,
			4,
			3,
			4,
			7,
			5,
			4,
			4,
			0,
			1,
			2,
			119
		}, new short[]
		{
			0,
			1,
			2,
			3,
			17,
			4,
			5,
			33,
			49,
			6,
			18,
			65,
			81,
			7,
			97,
			113,
			19,
			34,
			50,
			129,
			8,
			20,
			66,
			145,
			161,
			177,
			193,
			9,
			35,
			51,
			82,
			240,
			21,
			98,
			114,
			209,
			10,
			22,
			36,
			52,
			225,
			37,
			241,
			23,
			24,
			25,
			26,
			38,
			39,
			40,
			41,
			42,
			53,
			54,
			55,
			56,
			57,
			58,
			67,
			68,
			69,
			70,
			71,
			72,
			73,
			74,
			83,
			84,
			85,
			86,
			87,
			88,
			89,
			90,
			99,
			100,
			101,
			102,
			103,
			104,
			105,
			106,
			115,
			116,
			117,
			118,
			119,
			120,
			121,
			122,
			130,
			131,
			132,
			133,
			134,
			135,
			136,
			137,
			138,
			146,
			147,
			148,
			149,
			150,
			151,
			152,
			153,
			154,
			162,
			163,
			164,
			165,
			166,
			167,
			168,
			169,
			170,
			178,
			179,
			180,
			181,
			182,
			183,
			184,
			185,
			186,
			194,
			195,
			196,
			197,
			198,
			199,
			200,
			201,
			202,
			210,
			211,
			212,
			213,
			214,
			215,
			216,
			217,
			218,
			226,
			227,
			228,
			229,
			230,
			231,
			232,
			233,
			234,
			242,
			243,
			244,
			245,
			246,
			247,
			248,
			249,
			250
		}, false);

		// Token: 0x04000245 RID: 581
		public static JpegHuffmanTable StdACLuminance = new JpegHuffmanTable(new short[]
		{
			0,
			2,
			1,
			3,
			3,
			2,
			4,
			3,
			5,
			5,
			4,
			4,
			0,
			0,
			1,
			125
		}, new short[]
		{
			1,
			2,
			3,
			0,
			4,
			17,
			5,
			18,
			33,
			49,
			65,
			6,
			19,
			81,
			97,
			7,
			34,
			113,
			20,
			50,
			129,
			145,
			161,
			8,
			35,
			66,
			177,
			193,
			21,
			82,
			209,
			240,
			36,
			51,
			98,
			114,
			130,
			9,
			10,
			22,
			23,
			24,
			25,
			26,
			37,
			38,
			39,
			40,
			41,
			42,
			52,
			53,
			54,
			55,
			56,
			57,
			58,
			67,
			68,
			69,
			70,
			71,
			72,
			73,
			74,
			83,
			84,
			85,
			86,
			87,
			88,
			89,
			90,
			99,
			100,
			101,
			102,
			103,
			104,
			105,
			106,
			115,
			116,
			117,
			118,
			119,
			120,
			121,
			122,
			131,
			132,
			133,
			134,
			135,
			136,
			137,
			138,
			146,
			147,
			148,
			149,
			150,
			151,
			152,
			153,
			154,
			162,
			163,
			164,
			165,
			166,
			167,
			168,
			169,
			170,
			178,
			179,
			180,
			181,
			182,
			183,
			184,
			185,
			186,
			194,
			195,
			196,
			197,
			198,
			199,
			200,
			201,
			202,
			210,
			211,
			212,
			213,
			214,
			215,
			216,
			217,
			218,
			225,
			226,
			227,
			228,
			229,
			230,
			231,
			232,
			233,
			234,
			241,
			242,
			243,
			244,
			245,
			246,
			247,
			248,
			249,
			250
		}, false);

		// Token: 0x04000246 RID: 582
		public static JpegHuffmanTable StdDCChrominance = new JpegHuffmanTable(new short[]
		{
			0,
			3,
			1,
			1,
			1,
			1,
			1,
			1,
			1,
			1,
			1,
			0,
			0,
			0,
			0,
			0
		}, new short[]
		{
			0,
			1,
			2,
			3,
			4,
			5,
			6,
			7,
			8,
			9,
			10,
			11
		}, false);

		// Token: 0x04000247 RID: 583
		public static JpegHuffmanTable StdDCLuminance = new JpegHuffmanTable(new short[]
		{
			0,
			1,
			5,
			1,
			1,
			1,
			1,
			1,
			1,
			0,
			0,
			0,
			0,
			0,
			0,
			0
		}, new short[]
		{
			0,
			1,
			2,
			3,
			4,
			5,
			6,
			7,
			8,
			9,
			10,
			11
		}, false);
	}
}
