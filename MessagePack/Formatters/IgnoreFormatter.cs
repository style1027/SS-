using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000106 RID: 262
	public sealed class IgnoreFormatter<T> : IMessagePackFormatter<T>, IMessagePackFormatter
	{
		// Token: 0x060005A3 RID: 1443 RVA: 0x0001B276 File Offset: 0x00019476
		public void Serialize(ref MessagePackWriter writer, T value, MessagePackSerializerOptions options)
		{
			writer.WriteNil();
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001B280 File Offset: 0x00019480
		public T Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			reader.Skip();
			return default(T);
		}
	}
}
