using System;

namespace Game
{
	// Token: 0x020003B6 RID: 950
	public class ZipArchiveEntry
	{
		// Token: 0x06001F57 RID: 8023 RVA: 0x0011D94C File Offset: 0x0011BB4C
		public override string ToString()
		{
			return this.FilenameInZip;
		}

		// Token: 0x040015E8 RID: 5608
		public ZipArchive.Compression Method;

		// Token: 0x040015E9 RID: 5609
		public string FilenameInZip;

		// Token: 0x040015EA RID: 5610
		public uint FileSize;

		// Token: 0x040015EB RID: 5611
		public uint CompressedSize;

		// Token: 0x040015EC RID: 5612
		public uint HeaderOffset;

		// Token: 0x040015ED RID: 5613
		public uint FileOffset;

		// Token: 0x040015EE RID: 5614
		public uint HeaderSize;

		// Token: 0x040015EF RID: 5615
		public uint Crc32;

		// Token: 0x040015F0 RID: 5616
		public bool IsFilenameUtf8;

		// Token: 0x040015F1 RID: 5617
		public DateTime ModifyTime;

		// Token: 0x040015F2 RID: 5618
		public string Comment;

		// Token: 0x040015F3 RID: 5619
		public bool EncodeUTF8;
	}
}
