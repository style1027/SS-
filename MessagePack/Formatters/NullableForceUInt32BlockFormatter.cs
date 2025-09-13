using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000088 RID: 136
	public sealed class NullableForceUInt32BlockFormatter : IMessagePackFormatter<uint?>, IMessagePackFormatter
	{
		// Token: 0x060003BF RID: 959 RVA: 0x00016AC5 File Offset: 0x00014CC5
		private NullableForceUInt32BlockFormatter()
		{
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00016ACD File Offset: 0x00014CCD
		public void Serialize(ref MessagePackWriter writer, uint? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteUInt32(value.Value);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00016AEC File Offset: 0x00014CEC
		public uint? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new uint?(reader.ReadUInt32());
		}

		// Token: 0x040001A9 RID: 425
		public static readonly NullableForceUInt32BlockFormatter Instance = new NullableForceUInt32BlockFormatter();
	}
}
