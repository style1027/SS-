using System;
using System.Collections.Generic;

namespace Engine.Serialization
{
	// Token: 0x020000D1 RID: 209
	internal class KeyValuePairSerializer<K, V> : ISerializer<KeyValuePair<K, V>>
	{
		// Token: 0x060008E2 RID: 2274 RVA: 0x0002D0F8 File Offset: 0x0002B2F8
		public void Serialize(InputArchive archive, ref KeyValuePair<K, V> value)
		{
			K value2 = default(K);
			V value3 = default(V);
			archive.Serialize<K>("K", ref value2);
			archive.Serialize<V>("V", ref value3);
			value = new KeyValuePair<K, V>(value2, value3);
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0002D13F File Offset: 0x0002B33F
		public void Serialize(OutputArchive archive, KeyValuePair<K, V> value)
		{
			archive.Serialize<K>("K", value.Key);
			archive.Serialize<V>("V", value.Value);
		}
	}
}
