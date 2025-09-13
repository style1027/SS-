using System;
using System.Collections.Generic;

namespace Engine.Serialization
{
	// Token: 0x020000BB RID: 187
	internal class DictionarySerializer<K, V> : ISerializer<Dictionary<K, V>>
	{
		// Token: 0x06000866 RID: 2150 RVA: 0x0002BFB3 File Offset: 0x0002A1B3
		public void Serialize(InputArchive archive, ref Dictionary<K, V> value)
		{
			value = new Dictionary<K, V>();
			archive.SerializeDictionary<K, V>(null, value);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0002BFC7 File Offset: 0x0002A1C7
		public void Serialize(OutputArchive archive, Dictionary<K, V> value)
		{
			archive.SerializeDictionary<K, V>(null, value);
		}
	}
}
