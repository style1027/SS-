using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200009E RID: 158
	public sealed class UInt32Formatter : IMessagePackFormatter<uint>, IMessagePackFormatter
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x0001735A File Offset: 0x0001555A
		private UInt32Formatter()
		{
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00017362 File Offset: 0x00015562
		public void Serialize(ref MessagePackWriter writer, uint value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0001736B File Offset: 0x0001556B
		public uint Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadUInt32();
		}

		// Token: 0x040001BF RID: 447
		public static readonly UInt32Formatter Instance = new UInt32Formatter();
	}
}
