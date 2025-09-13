using System;
using System.Collections.Generic;

namespace Engine.Serialization
{
	// Token: 0x020000C4 RID: 196
	internal class HashSetSerializer<T> : ISerializer<HashSet<T>>
	{
		// Token: 0x0600089B RID: 2203 RVA: 0x0002C755 File Offset: 0x0002A955
		public void Serialize(InputArchive archive, ref HashSet<T> value)
		{
			value = new HashSet<T>();
			archive.SerializeCollection<T>(null, value);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0002C769 File Offset: 0x0002A969
		public void Serialize(OutputArchive archive, HashSet<T> value)
		{
			archive.SerializeCollection<T>(null, "e", value);
		}
	}
}
