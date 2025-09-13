using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200009B RID: 155
	public sealed class UInt16Formatter : IMessagePackFormatter<ushort>, IMessagePackFormatter
	{
		// Token: 0x0600040B RID: 1035 RVA: 0x00017242 File Offset: 0x00015442
		private UInt16Formatter()
		{
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0001724A File Offset: 0x0001544A
		public void Serialize(ref MessagePackWriter writer, ushort value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00017253 File Offset: 0x00015453
		public ushort Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return reader.ReadUInt16();
		}

		// Token: 0x040001BC RID: 444
		public static readonly UInt16Formatter Instance = new UInt16Formatter();
	}
}
