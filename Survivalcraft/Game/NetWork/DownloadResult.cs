using System;

namespace Game.NetWork
{
	// Token: 0x02000463 RID: 1123
	public class DownloadResult
	{
		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x0600264F RID: 9807 RVA: 0x00144B86 File Offset: 0x00142D86
		// (set) Token: 0x06002650 RID: 9808 RVA: 0x00144B8E File Offset: 0x00142D8E
		public bool IsSuccess { get; private set; }

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06002651 RID: 9809 RVA: 0x00144B97 File Offset: 0x00142D97
		// (set) Token: 0x06002652 RID: 9810 RVA: 0x00144B9F File Offset: 0x00142D9F
		public string FilePath { get; private set; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06002653 RID: 9811 RVA: 0x00144BA8 File Offset: 0x00142DA8
		// (set) Token: 0x06002654 RID: 9812 RVA: 0x00144BB0 File Offset: 0x00142DB0
		public string ErrorMessage { get; private set; }

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06002655 RID: 9813 RVA: 0x00144BB9 File Offset: 0x00142DB9
		// (set) Token: 0x06002656 RID: 9814 RVA: 0x00144BC1 File Offset: 0x00142DC1
		public Exception Exception { get; private set; }

		// Token: 0x06002657 RID: 9815 RVA: 0x00144BCA File Offset: 0x00142DCA
		private DownloadResult(bool success, string filePath, string errorMessage, Exception exception)
		{
			this.IsSuccess = success;
			this.FilePath = filePath;
			this.ErrorMessage = errorMessage;
			this.Exception = exception;
		}

		// Token: 0x06002658 RID: 9816 RVA: 0x00144BEF File Offset: 0x00142DEF
		public static DownloadResult Success(string filePath)
		{
			return new DownloadResult(true, filePath, null, null);
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x00144BFA File Offset: 0x00142DFA
		public static DownloadResult Failure(string errorMessage, Exception exception = null)
		{
			return new DownloadResult(false, null, errorMessage, exception);
		}
	}
}
