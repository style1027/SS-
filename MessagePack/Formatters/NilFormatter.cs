using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200010C RID: 268
	public class NilFormatter : IMessagePackFormatter<Nil>, IMessagePackFormatter
	{
		// Token: 0x060005B1 RID: 1457 RVA: 0x0001B884 File Offset: 0x00019A84
		private NilFormatter()
		{
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001B88C File Offset: 0x00019A8C
		public void Serialize(ref MessagePackWriter writer, Nil value, MessagePackSerializerOptions options)
		{
			writer.WriteNil();
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001B894 File Offset: 0x00019A94
		public Nil Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadNil();
		}

		// Token: 0x040001F5 RID: 501
		public static readonly IMessagePackFormatter<Nil> Instance = new NilFormatter();
	}
}
