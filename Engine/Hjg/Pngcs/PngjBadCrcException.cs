using System;

namespace Hjg.Pngcs
{
	// Token: 0x02000028 RID: 40
	internal class PngjBadCrcException : PngjException
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x0000CBD9 File Offset: 0x0000ADD9
		public PngjBadCrcException(string message, Exception cause) : base(message, cause)
		{
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000CBE5 File Offset: 0x0000ADE5
		public PngjBadCrcException(string message) : base(message)
		{
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000CBF0 File Offset: 0x0000ADF0
		public PngjBadCrcException(Exception cause) : base(cause)
		{
		}

		// Token: 0x0400010A RID: 266
		private const long serialVersionUID = 1L;
	}
}
