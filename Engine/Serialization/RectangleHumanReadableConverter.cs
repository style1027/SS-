using System;

namespace Engine.Serialization
{
	// Token: 0x020000DF RID: 223
	[HumanReadableConverter(typeof(Rectangle))]
	internal class RectangleHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x0600091F RID: 2335 RVA: 0x0002DBB4 File Offset: 0x0002BDB4
		public string ConvertToString(object value)
		{
			Rectangle rectangle = (Rectangle)value;
			return HumanReadableConverter.ValuesListToString<int>(',', new int[]
			{
				rectangle.Left,
				rectangle.Top,
				rectangle.Width,
				rectangle.Height
			});
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0002DC00 File Offset: 0x0002BE00
		public object ConvertFromString(Type type, string data)
		{
			int[] array = HumanReadableConverter.ValuesListFromString<int>(',', data);
			bool flag = array.Length == 4;
			if (flag)
			{
				return new Rectangle(array[0], array[1], array[2], array[3]);
			}
			throw new Exception();
		}
	}
}
