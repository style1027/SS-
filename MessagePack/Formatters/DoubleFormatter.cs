using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000A7 RID: 167
	public sealed class DoubleFormatter : IMessagePackFormatter<double>, IMessagePackFormatter
	{
		// Token: 0x0600043B RID: 1083 RVA: 0x000176A2 File Offset: 0x000158A2
		private DoubleFormatter()
		{
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x000176AA File Offset: 0x000158AA
		public void Serialize(ref MessagePackWriter writer, double value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000176B3 File Offset: 0x000158B3
		public double Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadDouble();
		}

		// Token: 0x040001C8 RID: 456
		public static readonly DoubleFormatter Instance = new DoubleFormatter();
	}
}
