using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000115 RID: 277
	public sealed class TimeSpanFormatter : IMessagePackFormatter<TimeSpan>, IMessagePackFormatter
	{
		// Token: 0x060005D5 RID: 1493 RVA: 0x0001C48C File Offset: 0x0001A68C
		private TimeSpanFormatter()
		{
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0001C494 File Offset: 0x0001A694
		public void Serialize(ref MessagePackWriter writer, TimeSpan value, MessagePackSerializerOptions options)
		{
			writer.Write(value.Ticks);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0001C4A3 File Offset: 0x0001A6A3
		public TimeSpan Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return new TimeSpan(reader.ReadInt64());
		}

		// Token: 0x040001FE RID: 510
		public static readonly IMessagePackFormatter<TimeSpan> Instance = new TimeSpanFormatter();
	}
}
