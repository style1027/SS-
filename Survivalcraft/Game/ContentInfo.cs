using System;
using System.IO;

namespace Game
{
	// Token: 0x020003B8 RID: 952
	public class ContentInfo
	{
		// Token: 0x06001F71 RID: 8049 RVA: 0x0011F7D4 File Offset: 0x0011D9D4
		public ContentInfo(string AbsolutePath_)
		{
			this.AbsolutePath = AbsolutePath_;
			int pos = AbsolutePath_.LastIndexOf('.');
			this.ContentPath = ((pos > -1) ? AbsolutePath_.Substring(0, pos) : AbsolutePath_);
			this.Filename = Path.GetFileName(this.AbsolutePath);
		}

		// Token: 0x06001F72 RID: 8050 RVA: 0x0011F81D File Offset: 0x0011DA1D
		public void SetContentStream(Stream stream)
		{
			if (stream is MemoryStream)
			{
				this.ContentStream = (stream as MemoryStream);
				this.ContentStream.Position = 0L;
				return;
			}
			throw new Exception("Can't set ContentStream width type " + stream.GetType().Name);
		}

		// Token: 0x06001F73 RID: 8051 RVA: 0x0011F85C File Offset: 0x0011DA5C
		public Stream Duplicate()
		{
			if (this.ContentStream == null || !this.ContentStream.CanRead || !this.ContentStream.CanWrite)
			{
				throw new Exception("ContentStream has been disposed");
			}
			MemoryStream memoryStream = new MemoryStream();
			this.ContentStream.CopyTo(memoryStream);
			this.ContentStream.Position = 0L;
			memoryStream.Position = 0L;
			return memoryStream;
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x0011F8BE File Offset: 0x0011DABE
		public void Dispose()
		{
			MemoryStream contentStream = this.ContentStream;
			if (contentStream == null)
			{
				return;
			}
			contentStream.Dispose();
		}

		// Token: 0x040015FB RID: 5627
		public MemoryStream ContentStream;

		// Token: 0x040015FC RID: 5628
		public string AbsolutePath;

		// Token: 0x040015FD RID: 5629
		public string ContentPath;

		// Token: 0x040015FE RID: 5630
		public string Filename;

		// Token: 0x040015FF RID: 5631
		public object Instance;
	}
}
