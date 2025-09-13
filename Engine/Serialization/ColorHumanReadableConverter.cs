using System;

namespace Engine.Serialization
{
	// Token: 0x020000B7 RID: 183
	[HumanReadableConverter(typeof(Color))]
	internal class ColorHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000859 RID: 2137 RVA: 0x0002BB80 File Offset: 0x00029D80
		public string ConvertToString(object value)
		{
			Color color = (Color)value;
			bool flag = color.A != byte.MaxValue;
			string result;
			if (flag)
			{
				result = HumanReadableConverter.ValuesListToString<int>(',', new int[]
				{
					(int)color.R,
					(int)color.G,
					(int)color.B,
					(int)color.A
				});
			}
			else
			{
				result = HumanReadableConverter.ValuesListToString<int>(',', new int[]
				{
					(int)color.R,
					(int)color.G,
					(int)color.B
				});
			}
			return result;
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0002BC14 File Offset: 0x00029E14
		public object ConvertFromString(Type type, string data)
		{
			bool flag = data[0] == '#';
			object result;
			if (flag)
			{
				bool flag2 = data.Length == 7;
				if (flag2)
				{
					byte r = (byte)(16 * ColorHumanReadableConverter.HexToDecimal(data[1]) + ColorHumanReadableConverter.HexToDecimal(data[2]));
					byte g = (byte)(16 * ColorHumanReadableConverter.HexToDecimal(data[3]) + ColorHumanReadableConverter.HexToDecimal(data[4]));
					byte b = (byte)(16 * ColorHumanReadableConverter.HexToDecimal(data[5]) + ColorHumanReadableConverter.HexToDecimal(data[6]));
					result = new Color(r, g, b);
				}
				else
				{
					bool flag3 = data.Length == 9;
					if (!flag3)
					{
						throw new Exception();
					}
					byte r2 = (byte)(16 * ColorHumanReadableConverter.HexToDecimal(data[1]) + ColorHumanReadableConverter.HexToDecimal(data[2]));
					byte g2 = (byte)(16 * ColorHumanReadableConverter.HexToDecimal(data[3]) + ColorHumanReadableConverter.HexToDecimal(data[4]));
					byte b2 = (byte)(16 * ColorHumanReadableConverter.HexToDecimal(data[5]) + ColorHumanReadableConverter.HexToDecimal(data[6]));
					byte a = (byte)(16 * ColorHumanReadableConverter.HexToDecimal(data[7]) + ColorHumanReadableConverter.HexToDecimal(data[8]));
					result = new Color(r2, g2, b2, a);
				}
			}
			else
			{
				int[] array = HumanReadableConverter.ValuesListFromString<int>(',', data);
				bool flag4 = array.Length == 3;
				if (flag4)
				{
					result = new Color(array[0], array[1], array[2]);
				}
				else
				{
					bool flag5 = array.Length == 4;
					if (!flag5)
					{
						throw new Exception();
					}
					result = new Color(array[0], array[1], array[2], array[3]);
				}
			}
			return result;
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0002BDC0 File Offset: 0x00029FC0
		private static int HexToDecimal(char digit)
		{
			bool flag = digit >= '0' && digit <= '9';
			int result;
			if (flag)
			{
				result = (int)(digit - '0');
			}
			else
			{
				bool flag2 = digit >= 'A' && digit <= 'F';
				if (flag2)
				{
					result = (int)(digit - 'A' + '\n');
				}
				else
				{
					bool flag3 = digit >= 'a' && digit <= 'f';
					if (!flag3)
					{
						throw new Exception();
					}
					result = (int)(digit - 'a' + '\n');
				}
			}
			return result;
		}
	}
}
