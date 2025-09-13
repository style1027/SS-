using System;

namespace Engine.Serialization
{
	// Token: 0x020000F2 RID: 242
	[HumanReadableConverter(typeof(Vector3))]
	internal class Vector3HumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x0600095A RID: 2394 RVA: 0x0002E684 File Offset: 0x0002C884
		public string ConvertToString(object value)
		{
			Vector3 vector = (Vector3)value;
			return HumanReadableConverter.ValuesListToString<float>(',', new float[]
			{
				vector.X,
				vector.Y,
				vector.Z
			});
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0002E6C8 File Offset: 0x0002C8C8
		public object ConvertFromString(Type type, string data)
		{
			float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
			bool flag = array.Length == 3;
			if (flag)
			{
				return new Vector3(array[0], array[1], array[2]);
			}
			throw new Exception();
		}
	}
}
