using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x020003AD RID: 941
	public class WorldInfo
	{
		// Token: 0x0400158A RID: 5514
		public string DirectoryName = string.Empty;

		// Token: 0x0400158B RID: 5515
		public long Size;

		// Token: 0x0400158C RID: 5516
		public DateTime LastSaveTime;

		// Token: 0x0400158D RID: 5517
		public string SerializationVersion = string.Empty;

		// Token: 0x0400158E RID: 5518
		public WorldSettings WorldSettings = new WorldSettings();

		// Token: 0x0400158F RID: 5519
		public List<PlayerInfo> PlayerInfos = new List<PlayerInfo>();

		// Token: 0x04001590 RID: 5520
		public bool IsNetProject;
	}
}
