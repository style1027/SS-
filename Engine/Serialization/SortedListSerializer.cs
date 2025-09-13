using System;
using System.Collections.Generic;

namespace Engine.Serialization
{
	// Token: 0x020000E5 RID: 229
	internal class SortedListSerializer<K, V> : ISerializer<SortedList<K, V>>
	{
		// Token: 0x06000931 RID: 2353 RVA: 0x0002DDC5 File Offset: 0x0002BFC5
		public void Serialize(InputArchive archive, ref SortedList<K, V> value)
		{
			value = new SortedList<K, V>();
			archive.SerializeDictionary<K, V>(null, value);
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0002DDD9 File Offset: 0x0002BFD9
		public void Serialize(OutputArchive archive, SortedList<K, V> value)
		{
			archive.SerializeDictionary<K, V>(null, value);
		}
	}
}
