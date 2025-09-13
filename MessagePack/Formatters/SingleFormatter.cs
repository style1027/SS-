using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000A4 RID: 164
	public sealed class SingleFormatter : IMessagePackFormatter<float>, IMessagePackFormatter
	{
		// Token: 0x0600042F RID: 1071 RVA: 0x0001758A File Offset: 0x0001578A
		private SingleFormatter()
		{
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00017592 File Offset: 0x00015792
		public void Serialize(ref MessagePackWriter writer, float value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001759B File Offset: 0x0001579B
		public float Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadSingle();
		}

		// Token: 0x040001C5 RID: 453
		public static readonly SingleFormatter Instance = new SingleFormatter();
	}
}
