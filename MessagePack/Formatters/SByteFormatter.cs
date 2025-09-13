using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000AF RID: 175
	public sealed class SByteFormatter : IMessagePackFormatter<sbyte>, IMessagePackFormatter
	{
		// Token: 0x0600045B RID: 1115 RVA: 0x00017956 File Offset: 0x00015B56
		private SByteFormatter()
		{
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001795E File Offset: 0x00015B5E
		public void Serialize(ref MessagePackWriter writer, sbyte value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00017967 File Offset: 0x00015B67
		public sbyte Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadSByte();
		}

		// Token: 0x040001D0 RID: 464
		public static readonly SByteFormatter Instance = new SByteFormatter();
	}
}
