using System;

namespace Engine.Serialization
{
	// Token: 0x020000DA RID: 218
	internal class Point2Serializer : ISerializer<Point2>
	{
		// Token: 0x06000910 RID: 2320 RVA: 0x0002D905 File Offset: 0x0002BB05
		public void Serialize(InputArchive archive, ref Point2 value)
		{
			archive.Serialize("X", ref value.X);
			archive.Serialize("Y", ref value.Y);
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0002D92C File Offset: 0x0002BB2C
		public void Serialize(OutputArchive archive, Point2 value)
		{
			archive.Serialize("X", value.X);
			archive.Serialize("Y", value.Y);
		}
	}
}
