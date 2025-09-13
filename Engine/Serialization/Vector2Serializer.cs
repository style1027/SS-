using System;

namespace Engine.Serialization
{
	// Token: 0x020000F1 RID: 241
	internal class Vector2Serializer : ISerializer<Vector2>
	{
		// Token: 0x06000957 RID: 2391 RVA: 0x0002E62D File Offset: 0x0002C82D
		public void Serialize(InputArchive archive, ref Vector2 value)
		{
			archive.Serialize("X", ref value.X);
			archive.Serialize("Y", ref value.Y);
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0002E654 File Offset: 0x0002C854
		public void Serialize(OutputArchive archive, Vector2 value)
		{
			archive.Serialize("X", value.X);
			archive.Serialize("Y", value.Y);
		}
	}
}
