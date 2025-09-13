using System;
using System.Collections.Generic;

namespace Engine.Serialization
{
	// Token: 0x020000D2 RID: 210
	internal class ListSerializer<T> : ISerializer<List<T>>
	{
		// Token: 0x060008E5 RID: 2277 RVA: 0x0002D171 File Offset: 0x0002B371
		public void Serialize(InputArchive archive, ref List<T> value)
		{
			value = new List<T>();
			archive.SerializeCollection<T>(null, value);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0002D185 File Offset: 0x0002B385
		public void Serialize(OutputArchive archive, List<T> value)
		{
			archive.SerializeCollection<T>(null, "e", value);
		}
	}
}
