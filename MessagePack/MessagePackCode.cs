using System;

namespace MessagePack
{
	/// <summary>
	/// The core type codes as defined by msgpack.
	/// </summary>
	/// <seealso href="https://github.com/msgpack/msgpack/blob/master/spec.md#overview" />
	// Token: 0x0200001B RID: 27
	public static class MessagePackCode
	{
		// Token: 0x060000FF RID: 255 RVA: 0x000071A0 File Offset: 0x000053A0
		static MessagePackCode()
		{
			checked
			{
				for (int i = 0; i <= 127; i++)
				{
					MessagePackCode.TypeLookupTable[i] = MessagePackType.Integer;
					MessagePackCode.FormatNameTable[i] = "positive fixint";
				}
				for (int j = 128; j <= 143; j++)
				{
					MessagePackCode.TypeLookupTable[j] = MessagePackType.Map;
					MessagePackCode.FormatNameTable[j] = "fixmap";
				}
				for (int k = 144; k <= 159; k++)
				{
					MessagePackCode.TypeLookupTable[k] = MessagePackType.Array;
					MessagePackCode.FormatNameTable[k] = "fixarray";
				}
				for (int l = 160; l <= 191; l++)
				{
					MessagePackCode.TypeLookupTable[l] = MessagePackType.String;
					MessagePackCode.FormatNameTable[l] = "fixstr";
				}
				MessagePackCode.TypeLookupTable[192] = MessagePackType.Nil;
				MessagePackCode.TypeLookupTable[193] = MessagePackType.Unknown;
				MessagePackCode.TypeLookupTable[194] = MessagePackType.Boolean;
				MessagePackCode.TypeLookupTable[195] = MessagePackType.Boolean;
				MessagePackCode.TypeLookupTable[196] = MessagePackType.Binary;
				MessagePackCode.TypeLookupTable[197] = MessagePackType.Binary;
				MessagePackCode.TypeLookupTable[198] = MessagePackType.Binary;
				MessagePackCode.TypeLookupTable[199] = MessagePackType.Extension;
				MessagePackCode.TypeLookupTable[200] = MessagePackType.Extension;
				MessagePackCode.TypeLookupTable[201] = MessagePackType.Extension;
				MessagePackCode.TypeLookupTable[202] = MessagePackType.Float;
				MessagePackCode.TypeLookupTable[203] = MessagePackType.Float;
				MessagePackCode.TypeLookupTable[204] = MessagePackType.Integer;
				MessagePackCode.TypeLookupTable[205] = MessagePackType.Integer;
				MessagePackCode.TypeLookupTable[206] = MessagePackType.Integer;
				MessagePackCode.TypeLookupTable[207] = MessagePackType.Integer;
				MessagePackCode.TypeLookupTable[208] = MessagePackType.Integer;
				MessagePackCode.TypeLookupTable[209] = MessagePackType.Integer;
				MessagePackCode.TypeLookupTable[210] = MessagePackType.Integer;
				MessagePackCode.TypeLookupTable[211] = MessagePackType.Integer;
				MessagePackCode.TypeLookupTable[212] = MessagePackType.Extension;
				MessagePackCode.TypeLookupTable[213] = MessagePackType.Extension;
				MessagePackCode.TypeLookupTable[214] = MessagePackType.Extension;
				MessagePackCode.TypeLookupTable[215] = MessagePackType.Extension;
				MessagePackCode.TypeLookupTable[216] = MessagePackType.Extension;
				MessagePackCode.TypeLookupTable[217] = MessagePackType.String;
				MessagePackCode.TypeLookupTable[218] = MessagePackType.String;
				MessagePackCode.TypeLookupTable[219] = MessagePackType.String;
				MessagePackCode.TypeLookupTable[220] = MessagePackType.Array;
				MessagePackCode.TypeLookupTable[221] = MessagePackType.Array;
				MessagePackCode.TypeLookupTable[222] = MessagePackType.Map;
				MessagePackCode.TypeLookupTable[223] = MessagePackType.Map;
				MessagePackCode.FormatNameTable[192] = "nil";
				MessagePackCode.FormatNameTable[193] = "(never used)";
				MessagePackCode.FormatNameTable[194] = "false";
				MessagePackCode.FormatNameTable[195] = "true";
				MessagePackCode.FormatNameTable[196] = "bin 8";
				MessagePackCode.FormatNameTable[197] = "bin 16";
				MessagePackCode.FormatNameTable[198] = "bin 32";
				MessagePackCode.FormatNameTable[199] = "ext 8";
				MessagePackCode.FormatNameTable[200] = "ext 16";
				MessagePackCode.FormatNameTable[201] = "ext 32";
				MessagePackCode.FormatNameTable[202] = "float 32";
				MessagePackCode.FormatNameTable[203] = "float 64";
				MessagePackCode.FormatNameTable[204] = "uint 8";
				MessagePackCode.FormatNameTable[205] = "uint 16";
				MessagePackCode.FormatNameTable[206] = "uint 32";
				MessagePackCode.FormatNameTable[207] = "uint 64";
				MessagePackCode.FormatNameTable[208] = "int 8";
				MessagePackCode.FormatNameTable[209] = "int 16";
				MessagePackCode.FormatNameTable[210] = "int 32";
				MessagePackCode.FormatNameTable[211] = "int 64";
				MessagePackCode.FormatNameTable[212] = "fixext 1";
				MessagePackCode.FormatNameTable[213] = "fixext 2";
				MessagePackCode.FormatNameTable[214] = "fixext 4";
				MessagePackCode.FormatNameTable[215] = "fixext 8";
				MessagePackCode.FormatNameTable[216] = "fixext 16";
				MessagePackCode.FormatNameTable[217] = "str 8";
				MessagePackCode.FormatNameTable[218] = "str 16";
				MessagePackCode.FormatNameTable[219] = "str 32";
				MessagePackCode.FormatNameTable[220] = "array 16";
				MessagePackCode.FormatNameTable[221] = "array 32";
				MessagePackCode.FormatNameTable[222] = "map 16";
				MessagePackCode.FormatNameTable[223] = "map 32";
				for (int m = 224; m <= 255; m++)
				{
					MessagePackCode.TypeLookupTable[m] = MessagePackType.Integer;
					MessagePackCode.FormatNameTable[m] = "negative fixint";
				}
			}
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000761A File Offset: 0x0000581A
		public static MessagePackType ToMessagePackType(byte code)
		{
			return MessagePackCode.TypeLookupTable[(int)code];
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007623 File Offset: 0x00005823
		public static string ToFormatName(byte code)
		{
			return MessagePackCode.FormatNameTable[(int)code];
		}

		/// <summary>
		/// Checks whether a given messagepack code represents an integer that might include a sign (i.e. might be a negative number).
		/// </summary>
		/// <param name="code">The messagepack code.</param>
		/// <returns>A boolean value.</returns>
		// Token: 0x06000102 RID: 258 RVA: 0x0000762C File Offset: 0x0000582C
		internal static bool IsSignedInteger(byte code)
		{
			return code - 208 <= 3 || (code >= 224 && code <= byte.MaxValue);
		}

		// Token: 0x0400006B RID: 107
		public const byte MinFixInt = 0;

		// Token: 0x0400006C RID: 108
		public const byte MaxFixInt = 127;

		// Token: 0x0400006D RID: 109
		public const byte MinFixMap = 128;

		// Token: 0x0400006E RID: 110
		public const byte MaxFixMap = 143;

		// Token: 0x0400006F RID: 111
		public const byte MinFixArray = 144;

		// Token: 0x04000070 RID: 112
		public const byte MaxFixArray = 159;

		// Token: 0x04000071 RID: 113
		public const byte MinFixStr = 160;

		// Token: 0x04000072 RID: 114
		public const byte MaxFixStr = 191;

		// Token: 0x04000073 RID: 115
		public const byte Nil = 192;

		// Token: 0x04000074 RID: 116
		public const byte NeverUsed = 193;

		// Token: 0x04000075 RID: 117
		public const byte False = 194;

		// Token: 0x04000076 RID: 118
		public const byte True = 195;

		// Token: 0x04000077 RID: 119
		public const byte Bin8 = 196;

		// Token: 0x04000078 RID: 120
		public const byte Bin16 = 197;

		// Token: 0x04000079 RID: 121
		public const byte Bin32 = 198;

		// Token: 0x0400007A RID: 122
		public const byte Ext8 = 199;

		// Token: 0x0400007B RID: 123
		public const byte Ext16 = 200;

		// Token: 0x0400007C RID: 124
		public const byte Ext32 = 201;

		// Token: 0x0400007D RID: 125
		public const byte Float32 = 202;

		// Token: 0x0400007E RID: 126
		public const byte Float64 = 203;

		// Token: 0x0400007F RID: 127
		public const byte UInt8 = 204;

		// Token: 0x04000080 RID: 128
		public const byte UInt16 = 205;

		// Token: 0x04000081 RID: 129
		public const byte UInt32 = 206;

		// Token: 0x04000082 RID: 130
		public const byte UInt64 = 207;

		// Token: 0x04000083 RID: 131
		public const byte Int8 = 208;

		// Token: 0x04000084 RID: 132
		public const byte Int16 = 209;

		// Token: 0x04000085 RID: 133
		public const byte Int32 = 210;

		// Token: 0x04000086 RID: 134
		public const byte Int64 = 211;

		// Token: 0x04000087 RID: 135
		public const byte FixExt1 = 212;

		// Token: 0x04000088 RID: 136
		public const byte FixExt2 = 213;

		// Token: 0x04000089 RID: 137
		public const byte FixExt4 = 214;

		// Token: 0x0400008A RID: 138
		public const byte FixExt8 = 215;

		// Token: 0x0400008B RID: 139
		public const byte FixExt16 = 216;

		// Token: 0x0400008C RID: 140
		public const byte Str8 = 217;

		// Token: 0x0400008D RID: 141
		public const byte Str16 = 218;

		// Token: 0x0400008E RID: 142
		public const byte Str32 = 219;

		// Token: 0x0400008F RID: 143
		public const byte Array16 = 220;

		// Token: 0x04000090 RID: 144
		public const byte Array32 = 221;

		// Token: 0x04000091 RID: 145
		public const byte Map16 = 222;

		// Token: 0x04000092 RID: 146
		public const byte Map32 = 223;

		// Token: 0x04000093 RID: 147
		public const byte MinNegativeFixInt = 224;

		// Token: 0x04000094 RID: 148
		public const byte MaxNegativeFixInt = 255;

		// Token: 0x04000095 RID: 149
		private static readonly MessagePackType[] TypeLookupTable = new MessagePackType[256];

		// Token: 0x04000096 RID: 150
		private static readonly string[] FormatNameTable = new string[256];
	}
}
