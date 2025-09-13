using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000B2 RID: 178
	public sealed class CharFormatter : IMessagePackFormatter<char>, IMessagePackFormatter
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x00017A6E File Offset: 0x00015C6E
		private CharFormatter()
		{
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00017A76 File Offset: 0x00015C76
		public void Serialize(ref MessagePackWriter writer, char value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00017A7F File Offset: 0x00015C7F
		public char Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadChar();
		}

		// Token: 0x040001D3 RID: 467
		public static readonly CharFormatter Instance = new CharFormatter();
	}
}
