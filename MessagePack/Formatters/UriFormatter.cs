using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000118 RID: 280
	public sealed class UriFormatter : IMessagePackFormatter<Uri>, IMessagePackFormatter
	{
		// Token: 0x060005E1 RID: 1505 RVA: 0x0001C623 File Offset: 0x0001A823
		private UriFormatter()
		{
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001C62B File Offset: 0x0001A82B
		public void Serialize(ref MessagePackWriter writer, Uri value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.OriginalString);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001C649 File Offset: 0x0001A849
		public Uri Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new Uri(reader.ReadString(), UriKind.RelativeOrAbsolute);
		}

		// Token: 0x04000201 RID: 513
		public static readonly IMessagePackFormatter<Uri> Instance = new UriFormatter();
	}
}
