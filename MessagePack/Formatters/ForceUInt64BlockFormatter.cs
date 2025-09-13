using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200008A RID: 138
	public sealed class ForceUInt64BlockFormatter : IMessagePackFormatter<ulong>, IMessagePackFormatter
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x00016BE8 File Offset: 0x00014DE8
		private ForceUInt64BlockFormatter()
		{
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00016BF0 File Offset: 0x00014DF0
		public void Serialize(ref MessagePackWriter writer, ulong value, MessagePackSerializerOptions options)
		{
			writer.WriteUInt64(value);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00016BF9 File Offset: 0x00014DF9
		public ulong Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadUInt64();
		}

		// Token: 0x040001AB RID: 427
		public static readonly ForceUInt64BlockFormatter Instance = new ForceUInt64BlockFormatter();
	}
}
