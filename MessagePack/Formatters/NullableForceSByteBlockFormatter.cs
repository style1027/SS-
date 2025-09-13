using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000090 RID: 144
	public sealed class NullableForceSByteBlockFormatter : IMessagePackFormatter<sbyte?>, IMessagePackFormatter
	{
		// Token: 0x060003DF RID: 991 RVA: 0x00016DD7 File Offset: 0x00014FD7
		private NullableForceSByteBlockFormatter()
		{
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00016DDF File Offset: 0x00014FDF
		public void Serialize(ref MessagePackWriter writer, sbyte? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteInt8(value.Value);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00016E00 File Offset: 0x00015000
		public sbyte? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new sbyte?(reader.ReadSByte());
		}

		// Token: 0x040001B1 RID: 433
		public static readonly NullableForceSByteBlockFormatter Instance = new NullableForceSByteBlockFormatter();
	}
}
