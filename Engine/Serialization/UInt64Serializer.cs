using System;

namespace Engine.Serialization
{
	// Token: 0x020000EF RID: 239
	internal class UInt64Serializer : ISerializer<ulong>
	{
		// Token: 0x06000951 RID: 2385 RVA: 0x0002E58F File Offset: 0x0002C78F
		public void Serialize(InputArchive archive, ref ulong value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0002E59B File Offset: 0x0002C79B
		public void Serialize(OutputArchive archive, ulong value)
		{
			archive.Serialize(null, value);
		}
	}
}
