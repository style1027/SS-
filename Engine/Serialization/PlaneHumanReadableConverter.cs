using System;

namespace Engine.Serialization
{
	// Token: 0x020000D7 RID: 215
	[HumanReadableConverter(typeof(Plane))]
	internal class PlaneHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000907 RID: 2311 RVA: 0x0002D708 File Offset: 0x0002B908
		public string ConvertToString(object value)
		{
			Plane plane = (Plane)value;
			return HumanReadableConverter.ValuesListToString<float>(',', new float[]
			{
				plane.Normal.X,
				plane.Normal.Y,
				plane.Normal.Z,
				plane.D
			});
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0002D764 File Offset: 0x0002B964
		public object ConvertFromString(Type type, string data)
		{
			float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
			bool flag = array.Length == 4;
			if (flag)
			{
				return new Plane(array[0], array[1], array[2], array[3]);
			}
			throw new Exception();
		}
	}
}
