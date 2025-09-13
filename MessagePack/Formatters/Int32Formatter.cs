using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000095 RID: 149
	public sealed class Int32Formatter : IMessagePackFormatter<int>, IMessagePackFormatter
	{
		// Token: 0x060003F3 RID: 1011 RVA: 0x00017012 File Offset: 0x00015212
		private Int32Formatter()
		{
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0001701A File Offset: 0x0001521A
		public void Serialize(ref MessagePackWriter writer, int value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00017023 File Offset: 0x00015223
		public int Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadInt32();
		}

		// Token: 0x040001B6 RID: 438
		public static readonly Int32Formatter Instance = new Int32Formatter();
	}
}
