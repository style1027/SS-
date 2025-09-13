using System;

namespace Engine.Serialization
{
	// Token: 0x020000E1 RID: 225
	internal class SByteSerializer : ISerializer<sbyte>
	{
		// Token: 0x06000925 RID: 2341 RVA: 0x0002DD03 File Offset: 0x0002BF03
		public void Serialize(InputArchive archive, ref sbyte value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0002DD0F File Offset: 0x0002BF0F
		public void Serialize(OutputArchive archive, sbyte value)
		{
			archive.Serialize(null, value);
		}
	}
}
