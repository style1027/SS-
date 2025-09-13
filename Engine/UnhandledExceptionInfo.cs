using System;

namespace Engine
{
	// Token: 0x020000A0 RID: 160
	public class UnhandledExceptionInfo
	{
		// Token: 0x06000721 RID: 1825 RVA: 0x000270F0 File Offset: 0x000252F0
		internal UnhandledExceptionInfo(Exception e)
		{
			this.Exception = e;
		}

		// Token: 0x04000384 RID: 900
		public readonly Exception Exception;

		// Token: 0x04000385 RID: 901
		public bool IsHandled;
	}
}
