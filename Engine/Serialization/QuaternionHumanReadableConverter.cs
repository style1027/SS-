using System;

namespace Engine.Serialization
{
	// Token: 0x020000DD RID: 221
	[HumanReadableConverter(typeof(Quaternion))]
	internal class QuaternionHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000919 RID: 2329 RVA: 0x0002DA64 File Offset: 0x0002BC64
		public string ConvertToString(object value)
		{
			Quaternion quaternion = (Quaternion)value;
			return HumanReadableConverter.ValuesListToString<float>(',', new float[]
			{
				quaternion.X,
				quaternion.Y,
				quaternion.Z,
				quaternion.W
			});
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0002DAB0 File Offset: 0x0002BCB0
		public object ConvertFromString(Type type, string data)
		{
			float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
			bool flag = array.Length == 4;
			if (flag)
			{
				return new Quaternion(array[0], array[1], array[2], array[3]);
			}
			throw new Exception();
		}
	}
}
