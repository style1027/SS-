using System;

namespace Game.Server
{
	// Token: 0x0200040E RID: 1038
	public abstract class ServerPlugin
	{
		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06002410 RID: 9232
		public abstract int Version { get; }

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06002411 RID: 9233
		public abstract string Name { get; }

		// Token: 0x06002412 RID: 9234
		public abstract void Initialize();

		// Token: 0x06002413 RID: 9235
		public abstract void Load();

		// Token: 0x06002414 RID: 9236
		public abstract void Save();
	}
}
