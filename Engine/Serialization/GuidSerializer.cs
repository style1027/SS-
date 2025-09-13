using System;

namespace Engine.Serialization
{
	// Token: 0x020000C3 RID: 195
	internal class GuidSerializer : ISerializer<Guid>
	{
		// Token: 0x06000898 RID: 2200 RVA: 0x0002C710 File Offset: 0x0002A910
		public void Serialize(InputArchive archive, ref Guid value)
		{
			byte[] value2 = null;
			archive.Serialize(null, 16, ref value2);
			value = new Guid(value2);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0002C738 File Offset: 0x0002A938
		public void Serialize(OutputArchive archive, Guid value)
		{
			archive.Serialize(null, 16, value.ToByteArray());
		}
	}
}
