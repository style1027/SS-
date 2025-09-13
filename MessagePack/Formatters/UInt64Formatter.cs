using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000A1 RID: 161
	public sealed class UInt64Formatter : IMessagePackFormatter<ulong>, IMessagePackFormatter
	{
		// Token: 0x06000423 RID: 1059 RVA: 0x00017472 File Offset: 0x00015672
		private UInt64Formatter()
		{
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0001747A File Offset: 0x0001567A
		public void Serialize(ref MessagePackWriter writer, ulong value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00017483 File Offset: 0x00015683
		public ulong Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadUInt64();
		}

		// Token: 0x040001C2 RID: 450
		public static readonly UInt64Formatter Instance = new UInt64Formatter();
	}
}
