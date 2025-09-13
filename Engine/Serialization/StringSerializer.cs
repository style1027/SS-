using System;

namespace Engine.Serialization
{
	// Token: 0x020000E7 RID: 231
	internal class StringSerializer : ISerializer<string>
	{
		// Token: 0x06000937 RID: 2359 RVA: 0x0002DE24 File Offset: 0x0002C024
		public void Serialize(InputArchive archive, ref string value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0002DE30 File Offset: 0x0002C030
		public void Serialize(OutputArchive archive, string value)
		{
			archive.Serialize(null, value);
		}
	}
}
