using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200007C RID: 124
	public sealed class NullableForceInt16BlockFormatter : IMessagePackFormatter<short?>, IMessagePackFormatter
	{
		// Token: 0x0600038F RID: 911 RVA: 0x000165A3 File Offset: 0x000147A3
		private NullableForceInt16BlockFormatter()
		{
		}

		// Token: 0x06000390 RID: 912 RVA: 0x000165AB File Offset: 0x000147AB
		public void Serialize(ref MessagePackWriter writer, short? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteInt16(value.Value);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x000165CC File Offset: 0x000147CC
		public short? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new short?(reader.ReadInt16());
		}

		// Token: 0x0400019D RID: 413
		public static readonly NullableForceInt16BlockFormatter Instance = new NullableForceInt16BlockFormatter();
	}
}
