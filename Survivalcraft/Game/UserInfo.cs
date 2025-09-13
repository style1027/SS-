using System;

namespace Game
{
	// Token: 0x02000380 RID: 896
	public class UserInfo
	{
		// Token: 0x06001E05 RID: 7685 RVA: 0x00113BF7 File Offset: 0x00111DF7
		public UserInfo(string uniqueId, string displayName)
		{
			this.UniqueId = uniqueId;
			this.DisplayName = displayName;
		}

		// Token: 0x0400155E RID: 5470
		public readonly string UniqueId;

		// Token: 0x0400155F RID: 5471
		public readonly string DisplayName;
	}
}
