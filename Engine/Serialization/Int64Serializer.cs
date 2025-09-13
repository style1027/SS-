using System;

namespace Engine.Serialization
{
	// Token: 0x020000CE RID: 206
	internal class Int64Serializer : ISerializer<long>
	{
		// Token: 0x060008DB RID: 2267 RVA: 0x0002D0D7 File Offset: 0x0002B2D7
		public void Serialize(InputArchive archive, ref long value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0002D0E3 File Offset: 0x0002B2E3
		public void Serialize(OutputArchive archive, long value)
		{
			archive.Serialize(null, value);
		}
	}
}
