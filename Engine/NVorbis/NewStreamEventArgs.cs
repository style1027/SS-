using System;

namespace NVorbis
{
	// Token: 0x0200000A RID: 10
	internal class NewStreamEventArgs : EventArgs
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000073 RID: 115 RVA: 0x000042D5 File Offset: 0x000024D5
		// (set) Token: 0x06000074 RID: 116 RVA: 0x000042DD File Offset: 0x000024DD
		public IPacketProvider PacketProvider { get; private set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000075 RID: 117 RVA: 0x000042E6 File Offset: 0x000024E6
		// (set) Token: 0x06000076 RID: 118 RVA: 0x000042EE File Offset: 0x000024EE
		public bool IgnoreStream { get; set; }

		// Token: 0x06000077 RID: 119 RVA: 0x000042F8 File Offset: 0x000024F8
		public NewStreamEventArgs(IPacketProvider packetProvider)
		{
			bool flag = packetProvider == null;
			if (flag)
			{
				throw new ArgumentNullException("packetProvider");
			}
			this.PacketProvider = packetProvider;
		}
	}
}
