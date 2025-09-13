using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000092 RID: 146
	public sealed class Int16Formatter : IMessagePackFormatter<short>, IMessagePackFormatter
	{
		// Token: 0x060003E7 RID: 999 RVA: 0x00016EFC File Offset: 0x000150FC
		private Int16Formatter()
		{
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00016F04 File Offset: 0x00015104
		public void Serialize(ref MessagePackWriter writer, short value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00016F0D File Offset: 0x0001510D
		public short Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadInt16();
		}

		// Token: 0x040001B3 RID: 435
		public static readonly Int16Formatter Instance = new Int16Formatter();
	}
}
