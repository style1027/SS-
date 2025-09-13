using System;

namespace MessagePack.Internal
{
	// Token: 0x02000062 RID: 98
	// (Invoke) Token: 0x06000322 RID: 802
	internal delegate T AnonymousDeserializeFunc<T>(object[] customFormatters, ref MessagePackReader reader, MessagePackSerializerOptions options);
}
