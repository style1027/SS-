using System;

namespace Engine.Serialization
{
	// Token: 0x020000DB RID: 219
	[HumanReadableConverter(typeof(Point3))]
	internal class Point3HumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000913 RID: 2323 RVA: 0x0002D95C File Offset: 0x0002BB5C
		public string ConvertToString(object value)
		{
			Point3 point = (Point3)value;
			return HumanReadableConverter.ValuesListToString<int>(',', new int[]
			{
				point.X,
				point.Y,
				point.Z
			});
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0002D9A0 File Offset: 0x0002BBA0
		public object ConvertFromString(Type type, string data)
		{
			int[] array = HumanReadableConverter.ValuesListFromString<int>(',', data);
			bool flag = array.Length == 3;
			if (flag)
			{
				return new Point3(array[0], array[1], array[2]);
			}
			throw new Exception();
		}
	}
}
