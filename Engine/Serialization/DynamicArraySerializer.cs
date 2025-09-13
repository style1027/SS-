using System;

namespace Engine.Serialization
{
	// Token: 0x020000BE RID: 190
	internal class DynamicArraySerializer<T> : ISerializer<DynamicArray<T>>
	{
		// Token: 0x0600086F RID: 2159 RVA: 0x0002C054 File Offset: 0x0002A254
		public void Serialize(InputArchive archive, ref DynamicArray<T> value)
		{
			value = new DynamicArray<T>();
			archive.SerializeCollection<T>(null, value);
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0002C068 File Offset: 0x0002A268
		public void Serialize(OutputArchive archive, DynamicArray<T> value)
		{
			archive.SerializeCollection<T>(null, "e", value);
		}
	}
}
