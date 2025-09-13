using System;

namespace Engine.Serialization
{
	// Token: 0x020000CA RID: 202
	internal class Int16Serializer : ISerializer<short>
	{
		// Token: 0x060008CF RID: 2255 RVA: 0x0002CFEF File Offset: 0x0002B1EF
		public void Serialize(InputArchive archive, ref short value)
		{
			archive.Serialize(null, ref value);
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0002CFFB File Offset: 0x0002B1FB
		public void Serialize(OutputArchive archive, short value)
		{
			archive.Serialize(null, value);
		}
	}
}
