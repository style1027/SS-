using System;

namespace Engine.Serialization
{
	// Token: 0x020000AC RID: 172
	internal class BooleanSerializer : ISerializer<bool>
	{
		// Token: 0x06000838 RID: 2104 RVA: 0x0002B60A File Offset: 0x0002980A
		public void Serialize(InputArchive archive, ref bool value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0002B616 File Offset: 0x00029816
		public void Serialize(OutputArchive archive, bool value)
		{
			archive.Serialize(null, value);
		}
	}
}
