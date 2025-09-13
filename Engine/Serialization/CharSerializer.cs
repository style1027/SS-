using System;

namespace Engine.Serialization
{
	// Token: 0x020000B6 RID: 182
	internal class CharSerializer : ISerializer<char>
	{
		// Token: 0x06000856 RID: 2134 RVA: 0x0002BB5F File Offset: 0x00029D5F
		public void Serialize(InputArchive archive, ref char value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0002BB6B File Offset: 0x00029D6B
		public void Serialize(OutputArchive archive, char value)
		{
			archive.Serialize(null, value);
		}
	}
}
