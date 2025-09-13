using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200008B RID: 139
	public sealed class NullableForceUInt64BlockFormatter : IMessagePackFormatter<ulong?>, IMessagePackFormatter
	{
		// Token: 0x060003CB RID: 971 RVA: 0x00016C0D File Offset: 0x00014E0D
		private NullableForceUInt64BlockFormatter()
		{
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00016C15 File Offset: 0x00014E15
		public void Serialize(ref MessagePackWriter writer, ulong? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteUInt64(value.Value);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00016C34 File Offset: 0x00014E34
		public ulong? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new ulong?(reader.ReadUInt64());
		}

		// Token: 0x040001AC RID: 428
		public static readonly NullableForceUInt64BlockFormatter Instance = new NullableForceUInt64BlockFormatter();
	}
}
