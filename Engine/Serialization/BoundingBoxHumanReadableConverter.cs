using System;

namespace Engine.Serialization
{
	// Token: 0x020000AD RID: 173
	[HumanReadableConverter(typeof(BoundingBox))]
	internal class BoundingBoxHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x0600083B RID: 2107 RVA: 0x0002B62C File Offset: 0x0002982C
		public string ConvertToString(object value)
		{
			BoundingBox boundingBox = (BoundingBox)value;
			return HumanReadableConverter.ValuesListToString<float>(',', new float[]
			{
				boundingBox.Min.X,
				boundingBox.Min.Y,
				boundingBox.Min.Z,
				boundingBox.Max.X,
				boundingBox.Max.Y,
				boundingBox.Max.Z
			});
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0002B6AC File Offset: 0x000298AC
		public object ConvertFromString(Type type, string data)
		{
			float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
			bool flag = array.Length == 6;
			if (flag)
			{
				return new BoundingBox(array[0], array[1], array[2], array[3], array[4], array[5]);
			}
			throw new Exception();
		}
	}
}
