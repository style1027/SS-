using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000082 RID: 130
	public sealed class NullableForceInt64BlockFormatter : IMessagePackFormatter<long?>, IMessagePackFormatter
	{
		// Token: 0x060003A7 RID: 935 RVA: 0x00016835 File Offset: 0x00014A35
		private NullableForceInt64BlockFormatter()
		{
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0001683D File Offset: 0x00014A3D
		public void Serialize(ref MessagePackWriter writer, long? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteInt64(value.Value);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0001685C File Offset: 0x00014A5C
		public long? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new long?(reader.ReadInt64());
		}

		// Token: 0x040001A3 RID: 419
		public static readonly NullableForceInt64BlockFormatter Instance = new NullableForceInt64BlockFormatter();
	}
}
