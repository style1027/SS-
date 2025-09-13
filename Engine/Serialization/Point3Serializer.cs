using System;

namespace Engine.Serialization
{
	// Token: 0x020000DC RID: 220
	internal class Point3Serializer : ISerializer<Point3>
	{
		// Token: 0x06000916 RID: 2326 RVA: 0x0002D9E8 File Offset: 0x0002BBE8
		public void Serialize(InputArchive archive, ref Point3 value)
		{
			archive.Serialize("X", ref value.X);
			archive.Serialize("Y", ref value.Y);
			archive.Serialize("Z", ref value.Z);
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x0002DA21 File Offset: 0x0002BC21
		public void Serialize(OutputArchive archive, Point3 value)
		{
			archive.Serialize("X", value.X);
			archive.Serialize("Y", value.Y);
			archive.Serialize("Z", value.Z);
		}
	}
}
