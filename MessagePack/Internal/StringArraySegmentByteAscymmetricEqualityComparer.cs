using System;

namespace MessagePack.Internal
{
	// Token: 0x0200004D RID: 77
	internal class StringArraySegmentByteAscymmetricEqualityComparer : IAsymmetricEqualityComparer<byte[], ArraySegment<byte>>
	{
		// Token: 0x06000268 RID: 616 RVA: 0x0000EAF0 File Offset: 0x0000CCF0
		public bool Equals(byte[] x, byte[] y)
		{
			if (x.Length != y.Length)
			{
				return false;
			}
			checked
			{
				for (int i = 0; i < x.Length; i++)
				{
					if (x[i] != y[i])
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000EB20 File Offset: 0x0000CD20
		public bool Equals(byte[] x, ArraySegment<byte> y)
		{
			return x.AsSpan<byte>().SequenceEqual(y);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000EB33 File Offset: 0x0000CD33
		public int GetHashCode(byte[] key1)
		{
			return this.GetHashCode(new ArraySegment<byte>(key1, 0, key1.Length));
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000EB45 File Offset: 0x0000CD45
		public int GetHashCode(ArraySegment<byte> key2)
		{
			if (StringArraySegmentByteAscymmetricEqualityComparer.Is32Bit)
			{
				return (int)FarmHash.Hash32(key2);
			}
			return (int)FarmHash.Hash64(key2);
		}

		// Token: 0x04000148 RID: 328
		private static readonly bool Is32Bit = IntPtr.Size == 4;
	}
}
