using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200008F RID: 143
	public sealed class ForceSByteBlockFormatter : IMessagePackFormatter<sbyte>, IMessagePackFormatter
	{
		// Token: 0x060003DB RID: 987 RVA: 0x00016DB2 File Offset: 0x00014FB2
		private ForceSByteBlockFormatter()
		{
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00016DBA File Offset: 0x00014FBA
		public void Serialize(ref MessagePackWriter writer, sbyte value, MessagePackSerializerOptions options)
		{
			writer.WriteInt8(value);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00016DC3 File Offset: 0x00014FC3
		public sbyte Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadSByte();
		}

		// Token: 0x040001B0 RID: 432
		public static readonly ForceSByteBlockFormatter Instance = new ForceSByteBlockFormatter();
	}
}
