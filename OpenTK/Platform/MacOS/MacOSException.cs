using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000078 RID: 120
	internal class MacOSException : Exception
	{
		// Token: 0x0600077F RID: 1919 RVA: 0x00018D0C File Offset: 0x00016F0C
		public MacOSException()
		{
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00018D14 File Offset: 0x00016F14
		public MacOSException(OSStatus errorCode)
		{
			string str = "Error Code ";
			int num = (int)errorCode;
			base..ctor(str + num.ToString() + ": " + errorCode.ToString());
			this.errorCode = errorCode;
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00018D54 File Offset: 0x00016F54
		public MacOSException(OSStatus errorCode, string message) : base(message)
		{
			this.errorCode = errorCode;
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00018D64 File Offset: 0x00016F64
		internal MacOSException(int errorCode, string message) : base(message)
		{
			this.errorCode = (OSStatus)errorCode;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x00018D74 File Offset: 0x00016F74
		public OSStatus ErrorCode
		{
			get
			{
				return this.errorCode;
			}
		}

		// Token: 0x04000267 RID: 615
		private OSStatus errorCode;
	}
}
