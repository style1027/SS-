using System;

namespace Hjg.Pngcs
{
	// Token: 0x0200002C RID: 44
	internal class PngjOutputException : PngjException
	{
		// Token: 0x060001F6 RID: 502 RVA: 0x0000CC77 File Offset: 0x0000AE77
		public PngjOutputException(string message, Exception cause) : base(message, cause)
		{
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000CC83 File Offset: 0x0000AE83
		public PngjOutputException(string message) : base(message)
		{
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000CC8E File Offset: 0x0000AE8E
		public PngjOutputException(Exception cause) : base(cause)
		{
		}

		// Token: 0x0400010E RID: 270
		private const long serialVersionUID = 1L;
	}
}
