using System;
using System.IO;

namespace Hjg.Pngcs.Zlib
{
	// Token: 0x02000039 RID: 57
	internal class ZlibStreamFactory
	{
		// Token: 0x060002A2 RID: 674 RVA: 0x00010248 File Offset: 0x0000E448
		public static AZlibInputStream createZlibInputStream(Stream st, bool leaveOpen)
		{
			return new ZlibInputStreamMs(st, leaveOpen);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00010264 File Offset: 0x0000E464
		public static AZlibInputStream createZlibInputStream(Stream st)
		{
			return ZlibStreamFactory.createZlibInputStream(st, false);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00010280 File Offset: 0x0000E480
		public static AZlibOutputStream createZlibOutputStream(Stream st, int compressLevel, EDeflateCompressStrategy strat, bool leaveOpen)
		{
			return new ZlibOutputStreamMs(st, compressLevel, strat, leaveOpen);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0001029C File Offset: 0x0000E49C
		public static AZlibOutputStream createZlibOutputStream(Stream st)
		{
			return ZlibStreamFactory.createZlibOutputStream(st, false);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x000102B8 File Offset: 0x0000E4B8
		public static AZlibOutputStream createZlibOutputStream(Stream st, bool leaveOpen)
		{
			return ZlibStreamFactory.createZlibOutputStream(st, 6, EDeflateCompressStrategy.Default, leaveOpen);
		}
	}
}
