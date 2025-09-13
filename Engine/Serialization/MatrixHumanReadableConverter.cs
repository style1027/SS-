using System;

namespace Engine.Serialization
{
	// Token: 0x020000D3 RID: 211
	[HumanReadableConverter(typeof(Matrix))]
	internal class MatrixHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x060008E8 RID: 2280 RVA: 0x0002D1A0 File Offset: 0x0002B3A0
		public string ConvertToString(object value)
		{
			Matrix matrix = (Matrix)value;
			return HumanReadableConverter.ValuesListToString<float>(',', new float[]
			{
				matrix.M11,
				matrix.M12,
				matrix.M13,
				matrix.M14,
				matrix.M21,
				matrix.M22,
				matrix.M23,
				matrix.M24,
				matrix.M31,
				matrix.M32,
				matrix.M33,
				matrix.M34,
				matrix.M41,
				matrix.M42,
				matrix.M43,
				matrix.M44
			});
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0002D260 File Offset: 0x0002B460
		public object ConvertFromString(Type type, string data)
		{
			float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
			bool flag = array.Length == 16;
			if (flag)
			{
				return new Matrix(array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9], array[10], array[11], array[12], array[13], array[14], array[15]);
			}
			throw new Exception();
		}
	}
}
