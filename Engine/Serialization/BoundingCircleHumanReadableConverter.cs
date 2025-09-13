using System;

namespace Engine.Serialization
{
	// Token: 0x020000AE RID: 174
	[HumanReadableConverter(typeof(BoundingCircle))]
	internal class BoundingCircleHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x0600083E RID: 2110 RVA: 0x0002B700 File Offset: 0x00029900
		public string ConvertToString(object value)
		{
			BoundingCircle boundingCircle = (BoundingCircle)value;
			return HumanReadableConverter.ValuesListToString<float>(',', new float[]
			{
				boundingCircle.Center.X,
				boundingCircle.Center.Y,
				boundingCircle.Radius
			});
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0002B74C File Offset: 0x0002994C
		public object ConvertFromString(Type type, string data)
		{
			float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
			bool flag = array.Length == 3;
			if (flag)
			{
				return new BoundingCircle(new Vector2(array[0], array[1]), array[2]);
			}
			throw new Exception();
		}
	}
}
