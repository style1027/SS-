using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000099 RID: 153
	public sealed class NullableInt64Formatter : IMessagePackFormatter<long?>, IMessagePackFormatter
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x0001714F File Offset: 0x0001534F
		private NullableInt64Formatter()
		{
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00017157 File Offset: 0x00015357
		public void Serialize(ref MessagePackWriter writer, long? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00017178 File Offset: 0x00015378
		public long? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new long?(reader.ReadInt64());
		}

		// Token: 0x040001BA RID: 442
		public static readonly NullableInt64Formatter Instance = new NullableInt64Formatter();
	}
}
