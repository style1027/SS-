using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x020002C1 RID: 705
	public class ExternalContentEntry
	{
		// Token: 0x040010A6 RID: 4262
		public ExternalContentType Type;

		// Token: 0x040010A7 RID: 4263
		public string Path;

		// Token: 0x040010A8 RID: 4264
		public long Size;

		// Token: 0x040010A9 RID: 4265
		public DateTime Time;

		// Token: 0x040010AA RID: 4266
		public List<ExternalContentEntry> ChildEntries = new List<ExternalContentEntry>();
	}
}
