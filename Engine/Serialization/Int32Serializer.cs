using System;

namespace Engine.Serialization
{
	// Token: 0x020000CC RID: 204
	internal class Int32Serializer : ISerializer<int>
	{
		// Token: 0x060008D5 RID: 2261 RVA: 0x0002D063 File Offset: 0x0002B263
		public void Serialize(InputArchive archive, ref int value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0002D06F File Offset: 0x0002B26F
		public void Serialize(OutputArchive archive, int value)
		{
			archive.Serialize(null, value);
		}
	}
}
