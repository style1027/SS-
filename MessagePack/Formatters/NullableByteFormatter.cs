using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000AE RID: 174
	public sealed class NullableByteFormatter : IMessagePackFormatter<byte?>, IMessagePackFormatter
	{
		// Token: 0x06000457 RID: 1111 RVA: 0x000178F7 File Offset: 0x00015AF7
		private NullableByteFormatter()
		{
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x000178FF File Offset: 0x00015AFF
		public void Serialize(ref MessagePackWriter writer, byte? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00017920 File Offset: 0x00015B20
		public byte? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new byte?(reader.ReadByte());
		}

		// Token: 0x040001CF RID: 463
		public static readonly NullableByteFormatter Instance = new NullableByteFormatter();
	}
}
