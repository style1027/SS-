using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000112 RID: 274
	public sealed class NullableStringFormatter : IMessagePackFormatter<string>, IMessagePackFormatter
	{
		// Token: 0x060005C9 RID: 1481 RVA: 0x0001C1F4 File Offset: 0x0001A3F4
		private NullableStringFormatter()
		{
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0001C1FC File Offset: 0x0001A3FC
		public void Serialize(ref MessagePackWriter writer, string value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0001C205 File Offset: 0x0001A405
		public string Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadString();
		}

		// Token: 0x040001FB RID: 507
		public static readonly NullableStringFormatter Instance = new NullableStringFormatter();
	}
}
