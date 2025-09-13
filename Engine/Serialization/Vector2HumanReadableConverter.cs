using System;

namespace Engine.Serialization
{
	// Token: 0x020000F0 RID: 240
	[HumanReadableConverter(typeof(Vector2))]
	internal class Vector2HumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000954 RID: 2388 RVA: 0x0002E5B0 File Offset: 0x0002C7B0
		public string ConvertToString(object value)
		{
			Vector2 vector = (Vector2)value;
			return HumanReadableConverter.ValuesListToString<float>(',', new float[]
			{
				vector.X,
				vector.Y
			});
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0002E5E8 File Offset: 0x0002C7E8
		public object ConvertFromString(Type type, string data)
		{
			float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
			bool flag = array.Length == 2;
			if (flag)
			{
				return new Vector2(array[0], array[1]);
			}
			throw new Exception();
		}
	}
}
