using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000116 RID: 278
	public sealed class DateTimeOffsetFormatter : IMessagePackFormatter<DateTimeOffset>, IMessagePackFormatter
	{
		// Token: 0x060005D9 RID: 1497 RVA: 0x0001C4BC File Offset: 0x0001A6BC
		private DateTimeOffsetFormatter()
		{
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001C4C4 File Offset: 0x0001A6C4
		public void Serialize(ref MessagePackWriter writer, DateTimeOffset value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(new DateTime(value.Ticks, DateTimeKind.Utc));
			writer.Write(checked((short)value.Offset.TotalMinutes));
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001C504 File Offset: 0x0001A704
		public DateTimeOffset Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.ReadArrayHeader() != 2)
			{
				throw new MessagePackSerializationException("Invalid DateTimeOffset format.");
			}
			DateTime dateTime = reader.ReadDateTime();
			short num = reader.ReadInt16();
			return new DateTimeOffset(dateTime.Ticks, TimeSpan.FromMinutes((double)num));
		}

		// Token: 0x040001FF RID: 511
		public static readonly IMessagePackFormatter<DateTimeOffset> Instance = new DateTimeOffsetFormatter();
	}
}
