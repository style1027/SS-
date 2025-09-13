using System;

namespace Hjg.Pngcs
{
	// Token: 0x0200002A RID: 42
	internal class PngjExceptionInternal : Exception
	{
		// Token: 0x060001EF RID: 495 RVA: 0x0000CC23 File Offset: 0x0000AE23
		public PngjExceptionInternal()
		{
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000CC2D File Offset: 0x0000AE2D
		public PngjExceptionInternal(string message, Exception cause) : base(message, cause)
		{
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000CC39 File Offset: 0x0000AE39
		public PngjExceptionInternal(string message) : base(message)
		{
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000CC44 File Offset: 0x0000AE44
		public PngjExceptionInternal(Exception cause) : base(cause.Message, cause)
		{
		}

		// Token: 0x0400010C RID: 268
		private const long serialVersionUID = 1L;
	}
}
