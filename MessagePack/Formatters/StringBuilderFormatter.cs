using System;
using System.Text;

namespace MessagePack.Formatters
{
	// Token: 0x0200011B RID: 283
	public sealed class StringBuilderFormatter : IMessagePackFormatter<StringBuilder>, IMessagePackFormatter
	{
		// Token: 0x060005EC RID: 1516 RVA: 0x0001C774 File Offset: 0x0001A974
		private StringBuilderFormatter()
		{
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001C77C File Offset: 0x0001A97C
		public void Serialize(ref MessagePackWriter writer, StringBuilder value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.ToString());
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001C794 File Offset: 0x0001A994
		public StringBuilder Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new StringBuilder(reader.ReadString());
		}

		// Token: 0x04000203 RID: 515
		public static readonly IMessagePackFormatter<StringBuilder> Instance = new StringBuilderFormatter();
	}
}
