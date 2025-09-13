using System;
using System.Collections.Generic;

namespace Engine.Serialization
{
	// Token: 0x020000A8 RID: 168
	internal class ArraySerializer<T> : ISerializer<Array>
	{
		// Token: 0x06000806 RID: 2054 RVA: 0x0002AE70 File Offset: 0x00029070
		public void Serialize(InputArchive archive, ref Array value)
		{
			List<T> list = new List<T>();
			archive.SerializeCollection<T>(null, list);
			value = list.ToArray();
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0002AE95 File Offset: 0x00029095
		public void Serialize(OutputArchive archive, Array value)
		{
			archive.SerializeCollection<T>(null, "e", (T[])value);
		}
	}
}
