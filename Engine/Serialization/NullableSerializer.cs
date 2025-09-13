using System;

namespace Engine.Serialization
{
	// Token: 0x020000D5 RID: 213
	internal class NullableSerializer<T> : ISerializer<T?> where T : struct
	{
		// Token: 0x060008EE RID: 2286 RVA: 0x0002D540 File Offset: 0x0002B740
		public void Serialize(InputArchive archive, ref T? value)
		{
			bool value2 = false;
			archive.Serialize("HasValue", ref value2);
			bool flag = value2;
			if (flag)
			{
				T value3 = default(T);
				archive.Serialize<T>("Value", ref value3);
				value = new T?(value3);
			}
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0002D588 File Offset: 0x0002B788
		public void Serialize(OutputArchive archive, T? value)
		{
			bool flag = value != null;
			if (flag)
			{
				archive.Serialize("HasValue", true);
				archive.Serialize<T>("Value", value.Value);
			}
			else
			{
				archive.Serialize("HasValue", false);
			}
		}
	}
}
