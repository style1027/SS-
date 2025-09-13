using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000B3 RID: 179
	public sealed class NullableCharFormatter : IMessagePackFormatter<char?>, IMessagePackFormatter
	{
		// Token: 0x0600046B RID: 1131 RVA: 0x00017A93 File Offset: 0x00015C93
		private NullableCharFormatter()
		{
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00017A9B File Offset: 0x00015C9B
		public void Serialize(ref MessagePackWriter writer, char? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00017ABC File Offset: 0x00015CBC
		public char? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new char?(reader.ReadChar());
		}

		// Token: 0x040001D4 RID: 468
		public static readonly NullableCharFormatter Instance = new NullableCharFormatter();
	}
}
