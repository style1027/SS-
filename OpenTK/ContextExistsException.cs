using System;

namespace OpenTK
{
	// Token: 0x0200005C RID: 92
	public class ContextExistsException : ApplicationException
	{
		// Token: 0x06000691 RID: 1681 RVA: 0x0001795C File Offset: 0x00015B5C
		public ContextExistsException(string message)
		{
			this.msg = message;
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x0001796C File Offset: 0x00015B6C
		public override string Message
		{
			get
			{
				return this.msg;
			}
		}

		// Token: 0x040001C3 RID: 451
		private string msg;
	}
}
