using System;

namespace Engine.Serialization
{
	// Token: 0x020000F3 RID: 243
	internal class Vector3Serializer : ISerializer<Vector3>
	{
		// Token: 0x0600095D RID: 2397 RVA: 0x0002E710 File Offset: 0x0002C910
		public void Serialize(InputArchive archive, ref Vector3 value)
		{
			archive.Serialize("X", ref value.X);
			archive.Serialize("Y", ref value.Y);
			archive.Serialize("Z", ref value.Z);
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0002E749 File Offset: 0x0002C949
		public void Serialize(OutputArchive archive, Vector3 value)
		{
			archive.Serialize("X", value.X);
			archive.Serialize("Y", value.Y);
			archive.Serialize("Z", value.Z);
		}
	}
}
