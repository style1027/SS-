using System;

namespace Engine.Serialization
{
	// Token: 0x020000AF RID: 175
	[HumanReadableConverter(typeof(BoundingRectangle))]
	internal class BoundingRectangleHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000841 RID: 2113 RVA: 0x0002B79C File Offset: 0x0002999C
		public string ConvertToString(object value)
		{
			BoundingRectangle boundingRectangle = (BoundingRectangle)value;
			return HumanReadableConverter.ValuesListToString<float>(',', new float[]
			{
				boundingRectangle.Min.X,
				boundingRectangle.Min.Y,
				boundingRectangle.Max.X,
				boundingRectangle.Max.Y
			});
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0002B7FC File Offset: 0x000299FC
		public object ConvertFromString(Type type, string data)
		{
			float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
			bool flag = array.Length == 4;
			if (flag)
			{
				return new BoundingRectangle(array[0], array[1], array[2], array[3]);
			}
			throw new Exception();
		}
	}
}
