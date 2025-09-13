using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000A8 RID: 168
	public sealed class NullableDoubleFormatter : IMessagePackFormatter<double?>, IMessagePackFormatter
	{
		// Token: 0x0600043F RID: 1087 RVA: 0x000176C7 File Offset: 0x000158C7
		private NullableDoubleFormatter()
		{
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x000176CF File Offset: 0x000158CF
		public void Serialize(ref MessagePackWriter writer, double? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000176F0 File Offset: 0x000158F0
		public double? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new double?(reader.ReadDouble());
		}

		// Token: 0x040001C9 RID: 457
		public static readonly NullableDoubleFormatter Instance = new NullableDoubleFormatter();
	}
}
