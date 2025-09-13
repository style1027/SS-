using System;

namespace MessagePack.Internal
{
	// Token: 0x0200004C RID: 76
	internal interface IAsymmetricEqualityComparer<TKey1, TKey2>
	{
		// Token: 0x06000264 RID: 612
		int GetHashCode(TKey1 key1);

		// Token: 0x06000265 RID: 613
		int GetHashCode(TKey2 key2);

		// Token: 0x06000266 RID: 614
		bool Equals(TKey1 x, TKey1 y);

		// Token: 0x06000267 RID: 615
		bool Equals(TKey1 x, TKey2 y);
	}
}
