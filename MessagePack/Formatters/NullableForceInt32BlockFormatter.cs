using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200007F RID: 127
	public sealed class NullableForceInt32BlockFormatter : IMessagePackFormatter<int?>, IMessagePackFormatter
	{
		// Token: 0x0600039B RID: 923 RVA: 0x000166ED File Offset: 0x000148ED
		private NullableForceInt32BlockFormatter()
		{
		}

		// Token: 0x0600039C RID: 924 RVA: 0x000166F5 File Offset: 0x000148F5
		public void Serialize(ref MessagePackWriter writer, int? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteInt32(value.Value);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00016714 File Offset: 0x00014914
		public int? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new int?(reader.ReadInt32());
		}

		// Token: 0x040001A0 RID: 416
		public static readonly NullableForceInt32BlockFormatter Instance = new NullableForceInt32BlockFormatter();
	}
}
