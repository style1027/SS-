using System;

namespace Hjg.Pngcs
{
	// Token: 0x0200002B RID: 43
	internal class PngjInputException : PngjException
	{
		// Token: 0x060001F3 RID: 499 RVA: 0x0000CC55 File Offset: 0x0000AE55
		public PngjInputException(string message, Exception cause) : base(message, cause)
		{
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000CC61 File Offset: 0x0000AE61
		public PngjInputException(string message) : base(message)
		{
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000CC6C File Offset: 0x0000AE6C
		public PngjInputException(Exception cause) : base(cause)
		{
		}

		// Token: 0x0400010D RID: 269
		private const long serialVersionUID = 1L;
	}
}
