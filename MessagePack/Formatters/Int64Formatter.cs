using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000098 RID: 152
	public sealed class Int64Formatter : IMessagePackFormatter<long>, IMessagePackFormatter
	{
		// Token: 0x060003FF RID: 1023 RVA: 0x0001712A File Offset: 0x0001532A
		private Int64Formatter()
		{
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00017132 File Offset: 0x00015332
		public void Serialize(ref MessagePackWriter writer, long value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0001713B File Offset: 0x0001533B
		public long Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadInt64();
		}

		// Token: 0x040001B9 RID: 441
		public static readonly Int64Formatter Instance = new Int64Formatter();
	}
}
