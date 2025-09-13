using System;

namespace Engine.Serialization
{
	// Token: 0x020000EB RID: 235
	internal class UInt16Serializer : ISerializer<ushort>
	{
		// Token: 0x06000945 RID: 2373 RVA: 0x0002E4A7 File Offset: 0x0002C6A7
		public void Serialize(InputArchive archive, ref ushort value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002E4B3 File Offset: 0x0002C6B3
		public void Serialize(OutputArchive archive, ushort value)
		{
			archive.Serialize(null, value);
		}
	}
}
