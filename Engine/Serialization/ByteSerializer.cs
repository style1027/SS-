using System;

namespace Engine.Serialization
{
	// Token: 0x020000B4 RID: 180
	internal class ByteSerializer : ISerializer<byte>
	{
		// Token: 0x06000850 RID: 2128 RVA: 0x0002BAF7 File Offset: 0x00029CF7
		public void Serialize(InputArchive archive, ref byte value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x0002BB03 File Offset: 0x00029D03
		public void Serialize(OutputArchive archive, byte value)
		{
			archive.Serialize(null, value);
		}
	}
}
