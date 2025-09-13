using System;

namespace Engine.Serialization
{
	// Token: 0x020000F5 RID: 245
	internal class Vector4Serializer : ISerializer<Vector4>
	{
		// Token: 0x06000963 RID: 2403 RVA: 0x0002E824 File Offset: 0x0002CA24
		public void Serialize(InputArchive archive, ref Vector4 value)
		{
			archive.Serialize("X", ref value.X);
			archive.Serialize("Y", ref value.Y);
			archive.Serialize("Z", ref value.Z);
			archive.Serialize("W", ref value.W);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0002E87C File Offset: 0x0002CA7C
		public void Serialize(OutputArchive archive, Vector4 value)
		{
			archive.Serialize("X", value.X);
			archive.Serialize("Y", value.Y);
			archive.Serialize("Z", value.Z);
			archive.Serialize("W", value.W);
		}
	}
}
