using System;

namespace Engine.Serialization
{
	// Token: 0x020000D9 RID: 217
	[HumanReadableConverter(typeof(Point2))]
	internal class Point2HumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x0600090D RID: 2317 RVA: 0x0002D888 File Offset: 0x0002BA88
		public string ConvertToString(object value)
		{
			Point2 point = (Point2)value;
			return HumanReadableConverter.ValuesListToString<int>(',', new int[]
			{
				point.X,
				point.Y
			});
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0002D8C0 File Offset: 0x0002BAC0
		public object ConvertFromString(Type type, string data)
		{
			int[] array = HumanReadableConverter.ValuesListFromString<int>(',', data);
			bool flag = array.Length == 2;
			if (flag)
			{
				return new Point2(array[0], array[1]);
			}
			throw new Exception();
		}
	}
}
