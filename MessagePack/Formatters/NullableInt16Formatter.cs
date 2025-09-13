using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000093 RID: 147
	public sealed class NullableInt16Formatter : IMessagePackFormatter<short?>, IMessagePackFormatter
	{
		// Token: 0x060003EB RID: 1003 RVA: 0x00016F21 File Offset: 0x00015121
		private NullableInt16Formatter()
		{
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00016F29 File Offset: 0x00015129
		public void Serialize(ref MessagePackWriter writer, short? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00016F48 File Offset: 0x00015148
		public short? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new short?(reader.ReadInt16());
		}

		// Token: 0x040001B4 RID: 436
		public static readonly NullableInt16Formatter Instance = new NullableInt16Formatter();
	}
}
