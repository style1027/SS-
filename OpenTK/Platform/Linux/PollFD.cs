using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B8C RID: 2956
	internal struct PollFD
	{
		// Token: 0x0400B8E7 RID: 47335
		public int fd;

		// Token: 0x0400B8E8 RID: 47336
		public PollFlags events;

		// Token: 0x0400B8E9 RID: 47337
		public PollFlags revents;
	}
}
