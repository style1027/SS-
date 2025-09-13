using System;

namespace Engine.Serialization
{
	// Token: 0x020000D8 RID: 216
	internal class PlaneSerializer : ISerializer<Plane>
	{
		// Token: 0x0600090A RID: 2314 RVA: 0x0002D7B0 File Offset: 0x0002B9B0
		public void Serialize(InputArchive archive, ref Plane value)
		{
			archive.Serialize("X", ref value.Normal.X);
			archive.Serialize("Y", ref value.Normal.Y);
			archive.Serialize("Z", ref value.Normal.Z);
			archive.Serialize("D", ref value.D);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0002D818 File Offset: 0x0002BA18
		public void Serialize(OutputArchive archive, Plane value)
		{
			archive.Serialize("X", value.Normal.X);
			archive.Serialize("Y", value.Normal.Y);
			archive.Serialize("Z", value.Normal.Z);
			archive.Serialize("D", value.D);
		}
	}
}
