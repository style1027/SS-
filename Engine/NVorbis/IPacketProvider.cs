using System;

namespace NVorbis
{
	// Token: 0x02000007 RID: 7
	internal interface IPacketProvider : IDisposable
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000051 RID: 81
		int StreamSerial { get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000052 RID: 82
		bool CanSeek { get; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000053 RID: 83
		long ContainerBits { get; }

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000054 RID: 84
		// (remove) Token: 0x06000055 RID: 85
		event EventHandler<ParameterChangeEventArgs> ParameterChange;

		// Token: 0x06000056 RID: 86
		int GetTotalPageCount();

		// Token: 0x06000057 RID: 87
		DataPacket GetNextPacket();

		// Token: 0x06000058 RID: 88
		DataPacket PeekNextPacket();

		// Token: 0x06000059 RID: 89
		DataPacket GetPacket(int packetIndex);

		// Token: 0x0600005A RID: 90
		long GetGranuleCount();

		// Token: 0x0600005B RID: 91
		DataPacket FindPacket(long granulePos, Func<DataPacket, DataPacket, int> packetGranuleCountCallback);

		// Token: 0x0600005C RID: 92
		void SeekToPacket(DataPacket packet, int preRoll);
	}
}
