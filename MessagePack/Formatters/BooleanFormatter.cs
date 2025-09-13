using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000AA RID: 170
	public sealed class BooleanFormatter : IMessagePackFormatter<bool>, IMessagePackFormatter
	{
		// Token: 0x06000447 RID: 1095 RVA: 0x000177BA File Offset: 0x000159BA
		private BooleanFormatter()
		{
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x000177C2 File Offset: 0x000159C2
		public void Serialize(ref MessagePackWriter writer, bool value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x000177CB File Offset: 0x000159CB
		public bool Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadBoolean();
		}

		// Token: 0x040001CB RID: 459
		public static readonly BooleanFormatter Instance = new BooleanFormatter();
	}
}
