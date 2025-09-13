using System;

namespace Hjg.Pngcs
{
	// Token: 0x02000029 RID: 41
	internal class PngjException : Exception
	{
		// Token: 0x060001EC RID: 492 RVA: 0x0000CBFB File Offset: 0x0000ADFB
		public PngjException(string message, Exception cause) : base(message, cause)
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000CC07 File Offset: 0x0000AE07
		public PngjException(string message) : base(message)
		{
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000CC12 File Offset: 0x0000AE12
		public PngjException(Exception cause) : base(cause.Message, cause)
		{
		}

		// Token: 0x0400010B RID: 267
		private const long serialVersionUID = 1L;
	}
}
