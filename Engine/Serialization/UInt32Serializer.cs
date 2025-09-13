using System;

namespace Engine.Serialization
{
	// Token: 0x020000ED RID: 237
	internal class UInt32Serializer : ISerializer<uint>
	{
		// Token: 0x0600094B RID: 2379 RVA: 0x0002E51B File Offset: 0x0002C71B
		public void Serialize(InputArchive archive, ref uint value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0002E527 File Offset: 0x0002C727
		public void Serialize(OutputArchive archive, uint value)
		{
			archive.Serialize(null, value);
		}
	}
}
