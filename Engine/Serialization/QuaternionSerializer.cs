using System;

namespace Engine.Serialization
{
	// Token: 0x020000DE RID: 222
	internal class QuaternionSerializer : ISerializer<Quaternion>
	{
		// Token: 0x0600091C RID: 2332 RVA: 0x0002DAFC File Offset: 0x0002BCFC
		public void Serialize(InputArchive archive, ref Quaternion value)
		{
			archive.Serialize("X", ref value.X);
			archive.Serialize("Y", ref value.Y);
			archive.Serialize("Z", ref value.Z);
			archive.Serialize("W", ref value.W);
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0002DB54 File Offset: 0x0002BD54
		public void Serialize(OutputArchive archive, Quaternion value)
		{
			archive.Serialize("X", value.X);
			archive.Serialize("Y", value.Y);
			archive.Serialize("Z", value.Z);
			archive.Serialize("W", value.W);
		}
	}
}
