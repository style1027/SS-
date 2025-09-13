using System;

namespace Engine.Serialization
{
	// Token: 0x020000BD RID: 189
	internal class DoubleSerializer : ISerializer<double>
	{
		// Token: 0x0600086C RID: 2156 RVA: 0x0002C033 File Offset: 0x0002A233
		public void Serialize(InputArchive archive, ref double value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0002C03F File Offset: 0x0002A23F
		public void Serialize(OutputArchive archive, double value)
		{
			archive.Serialize(null, value);
		}
	}
}
