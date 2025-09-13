using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000081 RID: 129
	public sealed class ForceInt64BlockFormatter : IMessagePackFormatter<long>, IMessagePackFormatter
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x00016810 File Offset: 0x00014A10
		private ForceInt64BlockFormatter()
		{
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00016818 File Offset: 0x00014A18
		public void Serialize(ref MessagePackWriter writer, long value, MessagePackSerializerOptions options)
		{
			writer.WriteInt64(value);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00016821 File Offset: 0x00014A21
		public long Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadInt64();
		}

		// Token: 0x040001A2 RID: 418
		public static readonly ForceInt64BlockFormatter Instance = new ForceInt64BlockFormatter();
	}
}
