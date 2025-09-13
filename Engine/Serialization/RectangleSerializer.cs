using System;

namespace Engine.Serialization
{
	// Token: 0x020000E0 RID: 224
	internal class RectangleSerializer : ISerializer<Rectangle>
	{
		// Token: 0x06000922 RID: 2338 RVA: 0x0002DC4C File Offset: 0x0002BE4C
		public void Serialize(InputArchive archive, ref Rectangle value)
		{
			archive.Serialize("Left", ref value.Left);
			archive.Serialize("Top", ref value.Top);
			archive.Serialize("Width", ref value.Width);
			archive.Serialize("Height", ref value.Height);
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0002DCA4 File Offset: 0x0002BEA4
		public void Serialize(OutputArchive archive, Rectangle value)
		{
			archive.Serialize("Left", value.Left);
			archive.Serialize("Top", value.Top);
			archive.Serialize("Width", value.Width);
			archive.Serialize("Height", value.Height);
		}
	}
}
