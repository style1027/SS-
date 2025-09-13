using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000087 RID: 135
	public sealed class ForceUInt32BlockFormatter : IMessagePackFormatter<uint>, IMessagePackFormatter
	{
		// Token: 0x060003BB RID: 955 RVA: 0x00016AA0 File Offset: 0x00014CA0
		private ForceUInt32BlockFormatter()
		{
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00016AA8 File Offset: 0x00014CA8
		public void Serialize(ref MessagePackWriter writer, uint value, MessagePackSerializerOptions options)
		{
			writer.WriteUInt32(value);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00016AB1 File Offset: 0x00014CB1
		public uint Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadUInt32();
		}

		// Token: 0x040001A8 RID: 424
		public static readonly ForceUInt32BlockFormatter Instance = new ForceUInt32BlockFormatter();
	}
}
