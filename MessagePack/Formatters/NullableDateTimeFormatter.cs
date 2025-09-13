using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000B6 RID: 182
	public sealed class NullableDateTimeFormatter : IMessagePackFormatter<DateTime?>, IMessagePackFormatter
	{
		// Token: 0x06000477 RID: 1143 RVA: 0x00017BAB File Offset: 0x00015DAB
		private NullableDateTimeFormatter()
		{
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00017BB3 File Offset: 0x00015DB3
		public void Serialize(ref MessagePackWriter writer, DateTime? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00017BD4 File Offset: 0x00015DD4
		public DateTime? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new DateTime?(reader.ReadDateTime());
		}

		// Token: 0x040001D7 RID: 471
		public static readonly NullableDateTimeFormatter Instance = new NullableDateTimeFormatter();
	}
}
