using System;

namespace MessagePack.Internal
{
	// Token: 0x02000061 RID: 97
	// (Invoke) Token: 0x0600031E RID: 798
	internal delegate void AnonymousSerializeFunc<T>(byte[][] stringByteKeysField, object[] customFormatters, ref MessagePackWriter writer, T value, MessagePackSerializerOptions options);
}
