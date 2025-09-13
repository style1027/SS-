using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000AD RID: 173
	public sealed class ByteFormatter : IMessagePackFormatter<byte>, IMessagePackFormatter
	{
		// Token: 0x06000453 RID: 1107 RVA: 0x000178D2 File Offset: 0x00015AD2
		private ByteFormatter()
		{
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x000178DA File Offset: 0x00015ADA
		public void Serialize(ref MessagePackWriter writer, byte value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x000178E3 File Offset: 0x00015AE3
		public byte Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadByte();
		}

		// Token: 0x040001CE RID: 462
		public static readonly ByteFormatter Instance = new ByteFormatter();
	}
}
