using System;

namespace Game.NetWork
{
	// Token: 0x02000459 RID: 1113
	public class FrpError
	{
		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x060025F7 RID: 9719 RVA: 0x00143732 File Offset: 0x00141932
		// (set) Token: 0x060025F8 RID: 9720 RVA: 0x0014373A File Offset: 0x0014193A
		public FrpErrorType Type { get; set; }

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x060025F9 RID: 9721 RVA: 0x00143743 File Offset: 0x00141943
		// (set) Token: 0x060025FA RID: 9722 RVA: 0x0014374B File Offset: 0x0014194B
		public string Message { get; set; }

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x060025FB RID: 9723 RVA: 0x00143754 File Offset: 0x00141954
		// (set) Token: 0x060025FC RID: 9724 RVA: 0x0014375C File Offset: 0x0014195C
		public Exception Exception { get; set; }

		// Token: 0x060025FD RID: 9725 RVA: 0x00143765 File Offset: 0x00141965
		public FrpError(FrpErrorType type, string message, Exception exception = null)
		{
			this.Type = type;
			this.Message = message;
			this.Exception = exception;
		}
	}
}
