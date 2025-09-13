using System;

namespace NVorbis
{
	// Token: 0x0200000B RID: 11
	internal class ParameterChangeEventArgs : EventArgs
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00004329 File Offset: 0x00002529
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00004331 File Offset: 0x00002531
		public DataPacket FirstPacket { get; private set; }

		// Token: 0x0600007A RID: 122 RVA: 0x0000433A File Offset: 0x0000253A
		public ParameterChangeEventArgs(DataPacket firstPacket)
		{
			this.FirstPacket = firstPacket;
		}
	}
}
