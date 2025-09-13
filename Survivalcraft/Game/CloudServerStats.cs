using System;

namespace Game
{
	// Token: 0x0200016D RID: 365
	public class CloudServerStats
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x0002F211 File Offset: 0x0002D411
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x0002F219 File Offset: 0x0002D419
		public int CachedServerCount { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x0002F222 File Offset: 0x0002D422
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x0002F22A File Offset: 0x0002D42A
		public bool IsLoaded { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x0002F233 File Offset: 0x0002D433
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x0002F23B File Offset: 0x0002D43B
		public bool IsInitialized { get; set; }

		// Token: 0x060007DC RID: 2012 RVA: 0x0002F244 File Offset: 0x0002D444
		public override string ToString()
		{
			return string.Format("云端服务器统计: 缓存 {0} 个, 已加载: {1}, 已初始化: {2}", this.CachedServerCount, this.IsLoaded, this.IsInitialized);
		}
	}
}
