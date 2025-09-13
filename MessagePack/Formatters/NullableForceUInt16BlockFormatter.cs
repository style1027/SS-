using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000085 RID: 133
	public sealed class NullableForceUInt16BlockFormatter : IMessagePackFormatter<ushort?>, IMessagePackFormatter
	{
		// Token: 0x060003B3 RID: 947 RVA: 0x0001697D File Offset: 0x00014B7D
		private NullableForceUInt16BlockFormatter()
		{
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00016985 File Offset: 0x00014B85
		public void Serialize(ref MessagePackWriter writer, ushort? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteUInt16(value.Value);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x000169A4 File Offset: 0x00014BA4
		public ushort? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new ushort?(reader.ReadUInt16());
		}

		// Token: 0x040001A6 RID: 422
		public static readonly NullableForceUInt16BlockFormatter Instance = new NullableForceUInt16BlockFormatter();
	}
}
