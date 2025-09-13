using System;

namespace Engine.Serialization
{
	// Token: 0x020000B2 RID: 178
	internal class BoxSerializer : ISerializer<Box>
	{
		// Token: 0x0600084A RID: 2122 RVA: 0x0002B9A4 File Offset: 0x00029BA4
		public void Serialize(InputArchive archive, ref Box value)
		{
			archive.Serialize("Left", ref value.Left);
			archive.Serialize("Top", ref value.Top);
			archive.Serialize("Near", ref value.Near);
			archive.Serialize("Width", ref value.Width);
			archive.Serialize("Height", ref value.Height);
			archive.Serialize("Depth", ref value.Depth);
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0002BA20 File Offset: 0x00029C20
		public void Serialize(OutputArchive archive, Box value)
		{
			archive.Serialize("Left", value.Left);
			archive.Serialize("Top", value.Top);
			archive.Serialize("Near", value.Near);
			archive.Serialize("Width", value.Width);
			archive.Serialize("Height", value.Height);
			archive.Serialize("Depth", value.Depth);
		}
	}
}
