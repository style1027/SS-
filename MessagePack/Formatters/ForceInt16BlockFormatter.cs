using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200007B RID: 123
	public sealed class ForceInt16BlockFormatter : IMessagePackFormatter<short>, IMessagePackFormatter
	{
		// Token: 0x0600038B RID: 907 RVA: 0x0001657E File Offset: 0x0001477E
		private ForceInt16BlockFormatter()
		{
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00016586 File Offset: 0x00014786
		public void Serialize(ref MessagePackWriter writer, short value, MessagePackSerializerOptions options)
		{
			writer.WriteInt16(value);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0001658F File Offset: 0x0001478F
		public short Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadInt16();
		}

		// Token: 0x0400019C RID: 412
		public static readonly ForceInt16BlockFormatter Instance = new ForceInt16BlockFormatter();
	}
}
