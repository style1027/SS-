using System;
using System.Buffers;

namespace MessagePack.Formatters
{
	// Token: 0x020000CB RID: 203
	public sealed class ByteReadOnlySequenceFormatter : IMessagePackFormatter<ReadOnlySequence<byte>>, IMessagePackFormatter
	{
		// Token: 0x060004BA RID: 1210 RVA: 0x00019191 File Offset: 0x00017391
		private ByteReadOnlySequenceFormatter()
		{
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001919C File Offset: 0x0001739C
		public void Serialize(ref MessagePackWriter writer, ReadOnlySequence<byte> value, MessagePackSerializerOptions options)
		{
			writer.WriteBinHeader(checked((int)value.Length));
			foreach (ReadOnlyMemory<byte> readOnlyMemory in value)
			{
				writer.WriteRaw(readOnlyMemory.Span);
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000191E0 File Offset: 0x000173E0
		public ReadOnlySequence<byte> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			ReadOnlySequence<byte>? readOnlySequence = reader.ReadBytes();
			if (readOnlySequence != null)
			{
				ReadOnlySequence<byte> valueOrDefault = readOnlySequence.GetValueOrDefault();
				return new ReadOnlySequence<byte>(valueOrDefault.ToArray<byte>());
			}
			return default(ReadOnlySequence<byte>);
		}

		// Token: 0x040001DB RID: 475
		public static readonly ByteReadOnlySequenceFormatter Instance = new ByteReadOnlySequenceFormatter();
	}
}
