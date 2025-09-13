using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200010D RID: 269
	public class NullableNilFormatter : IMessagePackFormatter<Nil?>, IMessagePackFormatter
	{
		// Token: 0x060005B5 RID: 1461 RVA: 0x0001B8A8 File Offset: 0x00019AA8
		private NullableNilFormatter()
		{
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001B8B0 File Offset: 0x00019AB0
		public void Serialize(ref MessagePackWriter writer, Nil? value, MessagePackSerializerOptions options)
		{
			writer.WriteNil();
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001B8B8 File Offset: 0x00019AB8
		public Nil? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return new Nil?(reader.ReadNil());
		}

		// Token: 0x040001F6 RID: 502
		public static readonly IMessagePackFormatter<Nil?> Instance = new NullableNilFormatter();
	}
}
