using System;

namespace OpenTK
{
	// Token: 0x02000AF7 RID: 2807
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
	internal class RewrittenAttribute : Attribute
	{
		// Token: 0x06005918 RID: 22808 RVA: 0x000F2338 File Offset: 0x000F0538
		public RewrittenAttribute(bool rewritten)
		{
			this.Rewritten = rewritten;
		}

		// Token: 0x0400B486 RID: 46214
		internal bool Rewritten;
	}
}
