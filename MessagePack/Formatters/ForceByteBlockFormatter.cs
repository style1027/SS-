using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200008D RID: 141
	public sealed class ForceByteBlockFormatter : IMessagePackFormatter<byte>, IMessagePackFormatter
	{
		// Token: 0x060003D3 RID: 979 RVA: 0x00016D30 File Offset: 0x00014F30
		private ForceByteBlockFormatter()
		{
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00016D38 File Offset: 0x00014F38
		public void Serialize(ref MessagePackWriter writer, byte value, MessagePackSerializerOptions options)
		{
			writer.WriteUInt8(value);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00016D41 File Offset: 0x00014F41
		public byte Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadByte();
		}

		// Token: 0x040001AE RID: 430
		public static readonly ForceByteBlockFormatter Instance = new ForceByteBlockFormatter();
	}
}
