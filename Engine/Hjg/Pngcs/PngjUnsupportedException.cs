using System;

namespace Hjg.Pngcs
{
	// Token: 0x0200002D RID: 45
	internal class PngjUnsupportedException : Exception
	{
		// Token: 0x060001F9 RID: 505 RVA: 0x0000CC99 File Offset: 0x0000AE99
		public PngjUnsupportedException()
		{
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000CCA3 File Offset: 0x0000AEA3
		public PngjUnsupportedException(string message, Exception cause) : base(message, cause)
		{
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000CCAF File Offset: 0x0000AEAF
		public PngjUnsupportedException(string message) : base(message)
		{
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000CCBA File Offset: 0x0000AEBA
		public PngjUnsupportedException(Exception cause) : base(cause.Message, cause)
		{
		}

		// Token: 0x0400010F RID: 271
		private const long serialVersionUID = 1L;
	}
}
