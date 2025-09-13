using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200008E RID: 142
	public sealed class NullableForceByteBlockFormatter : IMessagePackFormatter<byte?>, IMessagePackFormatter
	{
		// Token: 0x060003D7 RID: 983 RVA: 0x00016D55 File Offset: 0x00014F55
		private NullableForceByteBlockFormatter()
		{
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00016D5D File Offset: 0x00014F5D
		public void Serialize(ref MessagePackWriter writer, byte? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteUInt8(value.Value);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00016D7C File Offset: 0x00014F7C
		public byte? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new byte?(reader.ReadByte());
		}

		// Token: 0x040001AF RID: 431
		public static readonly NullableForceByteBlockFormatter Instance = new NullableForceByteBlockFormatter();
	}
}
