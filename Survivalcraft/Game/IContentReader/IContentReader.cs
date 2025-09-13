using System;

namespace Game.IContentReader
{
	// Token: 0x0200049D RID: 1181
	public abstract class IContentReader
	{
		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x0600297F RID: 10623
		public abstract string Type { get; }

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06002980 RID: 10624
		public abstract string[] DefaultSuffix { get; }

		// Token: 0x06002981 RID: 10625
		public abstract object Get(ContentInfo[] contents);
	}
}
