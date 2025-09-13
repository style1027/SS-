using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200009C RID: 156
	public sealed class NullableUInt16Formatter : IMessagePackFormatter<ushort?>, IMessagePackFormatter
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x00017267 File Offset: 0x00015467
		private NullableUInt16Formatter()
		{
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0001726F File Offset: 0x0001546F
		public void Serialize(ref MessagePackWriter writer, ushort? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00017290 File Offset: 0x00015490
		public ushort? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new ushort?(reader.ReadUInt16());
		}

		// Token: 0x040001BD RID: 445
		public static readonly NullableUInt16Formatter Instance = new NullableUInt16Formatter();
	}
}
