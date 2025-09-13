using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000A5 RID: 165
	public sealed class NullableSingleFormatter : IMessagePackFormatter<float?>, IMessagePackFormatter
	{
		// Token: 0x06000433 RID: 1075 RVA: 0x000175AF File Offset: 0x000157AF
		private NullableSingleFormatter()
		{
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x000175B7 File Offset: 0x000157B7
		public void Serialize(ref MessagePackWriter writer, float? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x000175D8 File Offset: 0x000157D8
		public float? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new float?(reader.ReadSingle());
		}

		// Token: 0x040001C6 RID: 454
		public static readonly NullableSingleFormatter Instance = new NullableSingleFormatter();
	}
}
