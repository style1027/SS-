using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200007E RID: 126
	public sealed class ForceInt32BlockFormatter : IMessagePackFormatter<int>, IMessagePackFormatter
	{
		// Token: 0x06000397 RID: 919 RVA: 0x000166C8 File Offset: 0x000148C8
		private ForceInt32BlockFormatter()
		{
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000166D0 File Offset: 0x000148D0
		public void Serialize(ref MessagePackWriter writer, int value, MessagePackSerializerOptions options)
		{
			writer.WriteInt32(value);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x000166D9 File Offset: 0x000148D9
		public int Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadInt32();
		}

		// Token: 0x0400019F RID: 415
		public static readonly ForceInt32BlockFormatter Instance = new ForceInt32BlockFormatter();
	}
}
