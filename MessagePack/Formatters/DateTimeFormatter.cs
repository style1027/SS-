using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000B5 RID: 181
	public sealed class DateTimeFormatter : IMessagePackFormatter<DateTime>, IMessagePackFormatter
	{
		// Token: 0x06000473 RID: 1139 RVA: 0x00017B86 File Offset: 0x00015D86
		private DateTimeFormatter()
		{
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00017B8E File Offset: 0x00015D8E
		public void Serialize(ref MessagePackWriter writer, DateTime value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00017B97 File Offset: 0x00015D97
		public DateTime Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadDateTime();
		}

		// Token: 0x040001D6 RID: 470
		public static readonly DateTimeFormatter Instance = new DateTimeFormatter();
	}
}
