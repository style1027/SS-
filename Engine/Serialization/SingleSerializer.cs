using System;

namespace Engine.Serialization
{
	// Token: 0x020000E3 RID: 227
	internal class SingleSerializer : ISerializer<float>
	{
		// Token: 0x0600092B RID: 2347 RVA: 0x0002DD7B File Offset: 0x0002BF7B
		public void Serialize(InputArchive archive, ref float value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0002DD87 File Offset: 0x0002BF87
		public void Serialize(OutputArchive archive, float value)
		{
			archive.Serialize(null, value);
		}
	}
}
