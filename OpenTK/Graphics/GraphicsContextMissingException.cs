using System;
using System.Threading;

namespace OpenTK.Graphics
{
	// Token: 0x020001BC RID: 444
	public class GraphicsContextMissingException : GraphicsContextException
	{
		// Token: 0x06000C0A RID: 3082 RVA: 0x00027710 File Offset: 0x00025910
		public GraphicsContextMissingException() : base(string.Format("No context is current in the calling thread (ThreadId: {0}).", Thread.CurrentThread.ManagedThreadId))
		{
		}
	}
}
