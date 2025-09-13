using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000084 RID: 132
	public sealed class ForceUInt16BlockFormatter : IMessagePackFormatter<ushort>, IMessagePackFormatter
	{
		// Token: 0x060003AF RID: 943 RVA: 0x00016958 File Offset: 0x00014B58
		private ForceUInt16BlockFormatter()
		{
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00016960 File Offset: 0x00014B60
		public void Serialize(ref MessagePackWriter writer, ushort value, MessagePackSerializerOptions options)
		{
			writer.WriteUInt16(value);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00016969 File Offset: 0x00014B69
		public ushort Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadUInt16();
		}

		// Token: 0x040001A5 RID: 421
		public static readonly ForceUInt16BlockFormatter Instance = new ForceUInt16BlockFormatter();
	}
}
