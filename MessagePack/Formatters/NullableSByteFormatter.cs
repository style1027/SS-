using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000B0 RID: 176
	public sealed class NullableSByteFormatter : IMessagePackFormatter<sbyte?>, IMessagePackFormatter
	{
		// Token: 0x0600045F RID: 1119 RVA: 0x0001797B File Offset: 0x00015B7B
		private NullableSByteFormatter()
		{
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00017983 File Offset: 0x00015B83
		public void Serialize(ref MessagePackWriter writer, sbyte? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x000179A4 File Offset: 0x00015BA4
		public sbyte? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new sbyte?(reader.ReadSByte());
		}

		// Token: 0x040001D1 RID: 465
		public static readonly NullableSByteFormatter Instance = new NullableSByteFormatter();
	}
}
