using System;

namespace LiteNetLib
{
	// Token: 0x02000011 RID: 17
	public static class NetConstants
	{
		// Token: 0x0400003E RID: 62
		public const int DefaultWindowSize = 64;

		// Token: 0x0400003F RID: 63
		public const int SocketBufferSize = 1048576;

		// Token: 0x04000040 RID: 64
		public const int SocketTTL = 255;

		// Token: 0x04000041 RID: 65
		public const int HeaderSize = 1;

		// Token: 0x04000042 RID: 66
		public const int ChanneledHeaderSize = 4;

		// Token: 0x04000043 RID: 67
		public const int FragmentHeaderSize = 6;

		// Token: 0x04000044 RID: 68
		public const int FragmentedHeaderTotalSize = 10;

		// Token: 0x04000045 RID: 69
		public const ushort MaxSequence = 32768;

		// Token: 0x04000046 RID: 70
		public const ushort HalfMaxSequence = 16384;

		// Token: 0x04000047 RID: 71
		internal const int ProtocolId = 11;

		// Token: 0x04000048 RID: 72
		internal const int MaxUdpHeaderSize = 68;

		// Token: 0x04000049 RID: 73
		internal static readonly int[] PossibleMtu = new int[]
		{
			508,
			1024,
			1164,
			1392,
			1404,
			1424,
			1432
		};

		// Token: 0x0400004A RID: 74
		internal static readonly int MaxPacketSize = NetConstants.PossibleMtu[NetConstants.PossibleMtu.Length - 1];

		// Token: 0x0400004B RID: 75
		public const byte MaxConnectionNumber = 4;

		// Token: 0x0400004C RID: 76
		public const int PacketPoolSize = 1000;
	}
}
