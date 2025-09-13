using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000059 RID: 89
	internal abstract class PngChunkTextVar : PngChunkMultiple
	{
		// Token: 0x060003B4 RID: 948 RVA: 0x00013B01 File Offset: 0x00011D01
		protected internal PngChunkTextVar(string id, ImageInfo info) : base(id, info)
		{
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00013B10 File Offset: 0x00011D10
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.NONE;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00013B24 File Offset: 0x00011D24
		public string GetKey()
		{
			return this.key;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00013B3C File Offset: 0x00011D3C
		public string GetVal()
		{
			return this.val;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00013B54 File Offset: 0x00011D54
		public void SetKeyVal(string key, string val)
		{
			this.key = key;
			this.val = val;
		}

		// Token: 0x040001E7 RID: 487
		protected internal string key;

		// Token: 0x040001E8 RID: 488
		protected internal string val;

		// Token: 0x040001E9 RID: 489
		public const string KEY_Title = "Title";

		// Token: 0x040001EA RID: 490
		public const string KEY_Author = "Author";

		// Token: 0x040001EB RID: 491
		public const string KEY_Description = "Description";

		// Token: 0x040001EC RID: 492
		public const string KEY_Copyright = "Copyright";

		// Token: 0x040001ED RID: 493
		public const string KEY_Creation_Time = "Creation Time";

		// Token: 0x040001EE RID: 494
		public const string KEY_Software = "Software";

		// Token: 0x040001EF RID: 495
		public const string KEY_Disclaimer = "Disclaimer";

		// Token: 0x040001F0 RID: 496
		public const string KEY_Warning = "Warning";

		// Token: 0x040001F1 RID: 497
		public const string KEY_Source = "Source";

		// Token: 0x040001F2 RID: 498
		public const string KEY_Comment = "Comment";

		// Token: 0x0200016D RID: 365
		public class PngTxtInfo
		{
			// Token: 0x0400067B RID: 1659
			public string title;

			// Token: 0x0400067C RID: 1660
			public string author;

			// Token: 0x0400067D RID: 1661
			public string description;

			// Token: 0x0400067E RID: 1662
			public string creation_time;

			// Token: 0x0400067F RID: 1663
			public string software;

			// Token: 0x04000680 RID: 1664
			public string disclaimer;

			// Token: 0x04000681 RID: 1665
			public string warning;

			// Token: 0x04000682 RID: 1666
			public string source;

			// Token: 0x04000683 RID: 1667
			public string comment;
		}
	}
}
