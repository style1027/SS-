using System;

namespace Engine.Serialization
{
	// Token: 0x020000B0 RID: 176
	[HumanReadableConverter(typeof(BoundingSphere))]
	internal class BoundingSphereHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000844 RID: 2116 RVA: 0x0002B848 File Offset: 0x00029A48
		public string ConvertToString(object value)
		{
			BoundingSphere boundingSphere = (BoundingSphere)value;
			return HumanReadableConverter.ValuesListToString<float>(',', new float[]
			{
				boundingSphere.Center.X,
				boundingSphere.Center.Y,
				boundingSphere.Center.Z,
				boundingSphere.Radius
			});
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0002B8A4 File Offset: 0x00029AA4
		public object ConvertFromString(Type type, string data)
		{
			float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
			bool flag = array.Length == 4;
			if (flag)
			{
				return new BoundingSphere(new Vector3(array[0], array[1], array[2]), array[3]);
			}
			throw new Exception();
		}
	}
}
