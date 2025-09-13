using System;

namespace Engine.Serialization
{
	// Token: 0x020000B1 RID: 177
	[HumanReadableConverter(typeof(Box))]
	internal class BoxHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000847 RID: 2119 RVA: 0x0002B8F4 File Offset: 0x00029AF4
		public string ConvertToString(object value)
		{
			Box box = (Box)value;
			return HumanReadableConverter.ValuesListToString<int>(',', new int[]
			{
				box.Left,
				box.Top,
				box.Near,
				box.Width,
				box.Height,
				box.Depth
			});
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0002B950 File Offset: 0x00029B50
		public object ConvertFromString(Type type, string data)
		{
			int[] array = HumanReadableConverter.ValuesListFromString<int>(',', data);
			bool flag = array.Length == 6;
			if (flag)
			{
				return new Box(array[0], array[1], array[2], array[3], array[4], array[5]);
			}
			throw new Exception();
		}
	}
}
