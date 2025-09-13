using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000119 RID: 281
	public sealed class VersionFormatter : IMessagePackFormatter<Version>, IMessagePackFormatter
	{
		// Token: 0x060005E5 RID: 1509 RVA: 0x0001C66D File Offset: 0x0001A86D
		private VersionFormatter()
		{
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001C675 File Offset: 0x0001A875
		public void Serialize(ref MessagePackWriter writer, Version value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.ToString());
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001C693 File Offset: 0x0001A893
		public Version Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new Version(reader.ReadString());
		}

		// Token: 0x04000202 RID: 514
		public static readonly IMessagePackFormatter<Version> Instance = new VersionFormatter();
	}
}
