using System;

namespace Engine.Serialization
{
	// Token: 0x020000F4 RID: 244
	[HumanReadableConverter(typeof(Vector4))]
	internal class Vector4HumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000960 RID: 2400 RVA: 0x0002E78C File Offset: 0x0002C98C
		public string ConvertToString(object value)
		{
			Vector4 vector = (Vector4)value;
			return HumanReadableConverter.ValuesListToString<float>(',', new float[]
			{
				vector.X,
				vector.Y,
				vector.Z,
				vector.W
			});
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0002E7D8 File Offset: 0x0002C9D8
		public object ConvertFromString(Type type, string data)
		{
			float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
			bool flag = array.Length == 4;
			if (flag)
			{
				return new Vector4(array[0], array[1], array[2], array[3]);
			}
			throw new Exception();
		}
	}
}
