using System;
using System.Collections.Generic;

namespace Engine.Serialization
{
	// Token: 0x020000E4 RID: 228
	internal class SortedDictionarySerializer<K, V> : ISerializer<SortedDictionary<K, V>>
	{
		// Token: 0x0600092E RID: 2350 RVA: 0x0002DD9C File Offset: 0x0002BF9C
		public void Serialize(InputArchive archive, ref SortedDictionary<K, V> value)
		{
			value = new SortedDictionary<K, V>();
			archive.SerializeDictionary<K, V>(null, value);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0002DDB0 File Offset: 0x0002BFB0
		public void Serialize(OutputArchive archive, SortedDictionary<K, V> value)
		{
			archive.SerializeDictionary<K, V>(null, value);
		}
	}
}
